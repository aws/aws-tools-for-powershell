/*******************************************************************************
 *  Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
 *  Licensed under the Apache License, Version 2.0 (the "License"). You may not use
 *  this file except in compliance with the License. A copy of the License is located at
 *
 *  http://aws.amazon.com/apache2.0
 *
 *  or in the "license" file accompanying this file.
 *  This file is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR
 *  CONDITIONS OF ANY KIND, either express or implied. See the License for the
 *  specific language governing permissions and limitations under the License.
 * *****************************************************************************
 *
 *  AWS Tools for Windows (TM) PowerShell (TM)
 *
 */

using System;
using System.Management.Automation;
using System.Management.Automation.Provider;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace Amazon.PowerShell.Cmdlets.S3
{
    public sealed partial class S3Provider
    {
        // ---- Drive lifecycle -------------------------------------------------

        // Contributes the credential/region parameters to New-PSDrive when -PSProvider is AWS.S3
        // (Mount-S3PSDrive forwards these).
        protected override object NewDriveDynamicParameters() => new S3DriveParameters();

        // Called by New-PSDrive. Resolves region/credentials and builds the drive's AmazonS3Client.
        protected override PSDriveInfo NewDrive(PSDriveInfo drive)
        {
            if (drive == null)
            {
                WriteError(new ErrorRecord(
                    new ArgumentNullException(nameof(drive)),
                    "NullDrive", ErrorCategory.InvalidArgument, null));
                return null;
            }

            // NOTE: an account-root mount intentionally keeps an EMPTY Root. A previous attempt gave it a
            // "/" root to satisfy the engine's bare `Get-ChildItem S3: -Recurse` path check, but "/" makes
            // the engine treat the drive's paths as filesystem-absolute and route new-object writes
            // (Set-Content to a not-yet-existing key) to the C: FileSystem provider instead of AWS.S3,
            // silently failing every create. The bare `S3: -Recurse` form is a minor limitation
            // (`S3:\ -Recurse` works); a broken write path is not an acceptable trade, so Root stays empty.

            var dp = DynamicParameters as S3DriveParameters;
            AWSCredentials creds = null;
            string sourceProfileName = null;

            try
            {
                var region = ResolveRegion(dp);
                creds = ResolveCredentials(dp, out sourceProfileName,
                    out var sourceProfileLocation);   // may be null -> SDK default chain

                // As in the S3 cmdlets, mounting never starts the interactive sign-in flow. An SSO
                // session that has expired surfaces from the SDK when the mount's first call needs
                // credentials, and the catch below adds the cmdlet that signs in again.
                if (creds is SSOAWSCredentials ssoCredentials)
                    ssoCredentials.Options.SupportsGettingNewToken = false;

                var client = creds != null
                    ? new AmazonS3Client(creds, region)
                    : new AmazonS3Client(region);

                // Use this local instance and mount client for ValidateRoot below: this.PSDriveInfo
                // is not assigned until the engine wires the returned drive back to the provider.
                // Thread profile provenance through for explicit -ProfileName and profile-backed
                // session-default mounts so either form can re-resolve after external key rotation.
                var s3drive = new S3DriveInfo(drive, creds, region, client, dp?.StorageClass,
                    CredentialIdentityForDrive(dp, creds, sourceProfileName, sourceProfileLocation),
                    profileName: sourceProfileName, profileLocation: sourceProfileLocation);

                // Fail fast on an unreachable root, so a typo errors at mount instead of first listing.
                if (!ValidateRoot(s3drive, client, drive.Root))
                {
                    WriteError(new ErrorRecord(
                        new ItemNotFoundException(
                            $"The S3 drive root '{drive.Root}' was not found or is not reachable."),
                        "InvalidDriveRoot", ErrorCategory.ObjectNotFound, drive));
                    return null;
                }

                return s3drive;
            }
            catch (Exception ex)
            {
                // For an expired SSO or Login sign-in, say which cmdlet signs in again. An expired SSO
                // session keeps the error the mount raised from its own token check before the SDK took
                // over reporting it, so that scripts matching on that error still work.
                var remediation = Amazon.PowerShell.Common.SettingsStore.GetCredentialRemediation(creds, sourceProfileName, ex);
                var errorRecord = remediation != null && remediation.IsSso
                    ? new ErrorRecord(
                        new UnauthorizedAccessException(Amazon.PowerShell.Common.SettingsStore.SsoTokenExpiredMessage, ex),
                        "NewDriveFailed", ErrorCategory.OpenError, drive)
                    : new ErrorRecord(ex, "NewDriveFailed", ErrorCategory.OpenError, drive);
                if (remediation != null && !remediation.IsSso)
                    errorRecord.ErrorDetails = new System.Management.Automation.ErrorDetails($"{ex.Message} {remediation.Hint}");
                WriteError(errorRecord);
                return null;
            }
        }

        // Mount-time reachability check (true = mount, false = reject). Runs against the local drive +
        // mount client because NewDrive has not assigned this.PSDriveInfo yet. AccessDenied always passes: the
        // resource exists but we can't inspect it, so the real error surfaces on the actual operation.
        private bool ValidateRoot(S3DriveInfo drive, IAmazonS3 mountClient, string root)
        {
            ParsePath(root, out var bucket, out var keyPrefix);

            // Account root: validate credentials with a single ListBuckets.
            if (string.IsNullOrEmpty(bucket))
            {
                try
                {
                    RunSync(ct => mountClient.ListBucketsAsync(new ListBucketsRequest(), ct));
                    return true;
                }
                catch (AmazonS3Exception ex) when (IsAccessDenied(ex))
                {
                    return true;   // valid creds, just lacking s3:ListAllMyBuckets
                }
                // Any other exception (expired/invalid creds) propagates to NewDrive's catch.
            }

            // Bucket root: resolve its region so the probe below uses a region-correct client.
            string regionName;
            try
            {
                regionName = ResolveBucketRegion(mountClient, bucket);
            }
            catch (AmazonS3Exception ex) when (IsNotFound(ex))
            {
                return false;   // no such bucket
            }
            catch (AmazonS3Exception ex) when (IsAccessDenied(ex))
            {
                regionName = drive.MountRegionName;   // can't read location; fall back to mount region
            }

            drive.CacheBucketRegion(bucket, regionName);
            var client = drive.ClientForRegion(regionName);

            try
            {
                if (string.IsNullOrEmpty(keyPrefix))
                {
                    // Bucket-only: an empty bucket is still a valid mount.
                    RunSync(ct => client.ListObjectsV2Async(
                        new ListObjectsV2Request { BucketName = bucket, MaxKeys = 1 }, ct));
                    return true;
                }

                // Prefix root: reject a nonexistent prefix (a directory-marker object counts as a child).
                var listPrefix = EnsureTrailingSlash(keyPrefix);
                var resp = RunSync(ct => client.ListObjectsV2Async(new ListObjectsV2Request
                {
                    BucketName = bucket,
                    Prefix = listPrefix,
                    Delimiter = "/",
                    MaxKeys = 1
                }, ct));
                return (resp.S3Objects?.Count ?? 0) > 0 || (resp.CommonPrefixes?.Count ?? 0) > 0;
            }
            catch (AmazonS3Exception ex) when (IsNotFound(ex)) { return false; }
            catch (AmazonS3Exception ex) when (IsAccessDenied(ex)) { return true; }
            // Other S3 errors propagate to NewDrive's catch.
        }

        protected override PSDriveInfo RemoveDrive(PSDriveInfo drive)
        {
            (drive as S3DriveInfo)?.DisposeAllClients();
            return drive;
        }

    }
}
