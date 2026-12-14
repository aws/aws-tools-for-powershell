/*******************************************************************************
 *  Copyright 2012-2018 Amazon.com, Inc. or its affiliates. All Rights Reserved.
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
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management.Automation;
using System.Net;
using System.Text;
using System.Management.Automation.Host;

using Amazon.Runtime;
using Amazon.Util;
using Amazon.Runtime.CredentialManagement;

namespace Amazon.PowerShell.Common
{
    #region Credentials arguments

    public enum CredentialsSource
    {
        Strings, Profile, CredentialsObject, Session, Environment, Container, InstanceProfile, Unknown
    }

    internal interface IAWSCredentialsArguments
    {
        string ProfileName { get; }
        string ProfileLocation { get; }

        string AccessKey { get; }
        string SecretKey { get; }
        string SessionToken { get; }
        AWSCredentials Credential { get; }

        PSCredential NetworkCredential { get; }

        CredentialProfileOptions GetCredentialProfileOptions();
    }

    internal interface IAWSCredentialsArgumentsFull : IAWSCredentialsArguments
    {
        string ExternalID { get; }
        string MfaSerial { get; }
        string RoleArn { get; }
        string SourceProfile { get; }
    }

    /// <summary>
    /// Wrapper around a set of AWSCredentials (various leaf types) carrying credential data,
    /// logical name and source info. $StoredAWSCredentials points to an instance of this and
    /// the ToString() override allows us to display more useful info (the set name) than
    /// what AWSCredentials on its own can at present.
    /// </summary>
    public class AWSPSCredentials
    {
        internal AWSCredentials Credentials { get; private set; }
        internal string Name { get; private set; }
        internal CredentialsSource Source { get; private set; }
        internal string ProfileLocation { get; private set; }
        internal string CredentialsFilePath { get; private set; }
        internal DateTime? CredentialsFileLastWriteTimeUtc { get; private set; }

        public override string ToString()
        {
            if (!string.IsNullOrEmpty(this.Name))
                return this.Name;
            else
                return Credentials != null ? Credentials.ToString() : base.ToString();
        }

        /// <summary>
        /// Returns the non-secret profile provenance carried by these credentials. Session consumers
        /// use this to preserve profile identity across shared-credentials-file key rotation without
        /// exposing the wrapped credentials.
        /// </summary>
        public bool TryGetSourceProfile(out string profileName, out string profileLocation)
        {
            if (Source == CredentialsSource.Profile && !string.IsNullOrEmpty(Name))
            {
                profileName = Name;
                profileLocation = ProfileLocation;
                return true;
            }

            profileName = null;
            profileLocation = null;
            return false;
        }

        internal AWSPSCredentials(AWSCredentials credentials, string name, CredentialsSource source)
            : this(credentials, name, source, null, null)
        {
        }

        internal AWSPSCredentials(AWSCredentials credentials, string name, CredentialsSource source, string profileLocation, string credentialsFilePath)
        {
            this.Credentials = credentials;
            this.Name = name;
            this.Source = source;
            this.ProfileLocation = profileLocation;
            this.CredentialsFilePath = credentialsFilePath;
            this.CredentialsFileLastWriteTimeUtc = SafeGetLastWriteTimeUtc(credentialsFilePath);
        }

        /// <summary>
        /// Returns true if the cached credentials originated from a shared-credentials file whose
        /// modification time has changed since they were resolved. Limited to static credential
        /// snapshots (BasicAWSCredentials, SessionAWSCredentials) since other types (SSO, assume-role,
        /// container, instance-profile, federated, credential_process) self-refresh in the .NET SDK.
        /// </summary>
        internal bool ShouldRefreshFromFile()
        {
            if (string.IsNullOrEmpty(CredentialsFilePath) || CredentialsFileLastWriteTimeUtc == null)
                return false;

            var credentialsType = Credentials?.GetType();
            if (credentialsType != typeof(BasicAWSCredentials) && credentialsType != typeof(SessionAWSCredentials))
                return false;

            var current = SafeGetLastWriteTimeUtc(CredentialsFilePath);
            return current != null && current != CredentialsFileLastWriteTimeUtc;
        }

        /// <summary>
        /// Replaces the cached AWSCredentials with a freshly resolved instance and updates the file
        /// mtime snapshot. Mutates in place so references already handed out (including the
        /// $StoredAWSCredentials session variable) observe the new values.
        /// </summary>
        internal void RefreshFromProfile(AWSCredentials newCredentials)
        {
            this.Credentials = newCredentials;
            this.CredentialsFileLastWriteTimeUtc = SafeGetLastWriteTimeUtc(CredentialsFilePath);
        }

        private static DateTime? SafeGetLastWriteTimeUtc(string path)
        {
            if (string.IsNullOrEmpty(path))
                return null;
            try
            {
                if (!File.Exists(path))
                    return null;
                return File.GetLastWriteTimeUtc(path);
            }
            catch
            {
                return null;
            }
        }

        private AWSPSCredentials() { }
    }

    /// <summary>
    /// Performs a search amongst a chain of credential parameters and provider methods to
    /// arrive at at set of AWS credentials.
    /// </summary>
    internal static class ICredentialsArgumentsMethods
    {
        /// <summary>
        /// Fills a missing login profile region in memory from PowerShell region resolution, which the SDK cannot see.
        /// SAML profiles also read Region, as their STS region, so profiles with a SAML endpoint are not filled.
        /// </summary>
        internal static AWSCredentials GetProfileCredentials(CredentialProfile profile,
            ICredentialProfileSource profileSource, IAWSRegionArguments regionArguments, SessionState sessionState)
        {
            if (profile.Region == null
                && !string.IsNullOrEmpty(profile.Options?.LoginSession)
                && string.IsNullOrEmpty(profile.Options.EndpointName))
                profile.Region = regionArguments.GetRegion(useSDKFallback: false, sessionState);

            return AWSCredentialsFactory.GetAWSCredentials(profile, profileSource);
        }

        // useProfileCredentialsCache reuses the provider resolved for -ProfileName earlier in the session (see
        // ProfileCredentialsCache). Service cmdlets set it; cmdlets that hand the credentials to the user or store
        // them don't.
        public static bool TryGetCredentials(this IAWSCredentialsArguments self, PSHost psHost, out AWSPSCredentials credentials, SessionState sessionState, bool useProfileCredentialsCache = false)
        {
            if (self == null) throw new ArgumentNullException("self");

            credentials = null;
            AWSCredentials innerCredentials = null;
            string name = null;
            string credentialsFilePath = null;
            var source = CredentialsSource.Unknown;
            var userSpecifiedProfile = !string.IsNullOrEmpty(self.ProfileName);

            var profileChain = new CredentialProfileStoreChain(self.ProfileLocation);

            // we probe for credentials by first checking the bound parameters to see if explicit credentials 
            // were supplied (keys, profile name, credential object), overriding anything in the shell environment
            if (AWSCredentialsFactory.TryGetAWSCredentials(self.GetCredentialProfileOptions(), profileChain, out innerCredentials))
            {
                source = CredentialsSource.Strings;
                name = "Supplied Key Parameters";
                SetProxyAndCallbackIfNecessary(innerCredentials, self, psHost, sessionState);
            }

            // user gave us the profile name?
            if (innerCredentials == null && userSpecifiedProfile)
            {
                CredentialProfile credentialProfile;
                if (profileChain.TryGetProfile(self.ProfileName, out credentialProfile))
                {
                    // reuse the provider an earlier cmdlet in this session resolved for the profile, so its
                    // cached credentials and refresh state carry over
                    var profileCredentialsCache = useProfileCredentialsCache ? ProfileCredentialsCache.GetOrCreate(sessionState) : null;
                    if (profileCredentialsCache == null || !profileCredentialsCache.TryGet(self.ProfileName, self.ProfileLocation, out innerCredentials))
                    {
                        var regionArguments = self as IAWSRegionArguments
                            ?? new StandaloneRegionArguments { ProfileLocation = self.ProfileLocation };
                        innerCredentials = GetProfileCredentials(credentialProfile, profileChain, regionArguments, sessionState);
                        profileCredentialsCache?.Add(self.ProfileName, self.ProfileLocation, innerCredentials);
                    }
                    source = CredentialsSource.Profile;
                    name = self.ProfileName;
                    credentialsFilePath = (credentialProfile.CredentialProfileStore as SharedCredentialsFile)?.FilePath;
                    SetProxyAndCallbackIfNecessary(innerCredentials, self, psHost, sessionState);
                }
                else
                {
                    // if the user gave us an explicit profile name (and optional location) it's an error if we
                    // don't find it as otherwise we could drop through and pick up a 'default' profile that is
                    // for a different account
                    return false;
                }
           }

            // how about an aws credentials object?
            if (innerCredentials == null && self.Credential != null)
            {
                innerCredentials = self.Credential;
                source = CredentialsSource.CredentialsObject;
                name = "Credentials Object";
                // don't set proxy and callback, use self.Credential as-is
            }

            // shell session variable set (this allows override of machine-wide environment variables)
            if (innerCredentials == null && sessionState != null)
            {
                var variableValue = sessionState.PSVariable.GetValue(SessionKeys.AWSCredentialsVariableName);
                if (variableValue is AWSPSCredentials)
                {
                    credentials = variableValue as AWSPSCredentials;
                    RefreshSessionCredentialsIfFileChanged(credentials, self as Cmdlet);
                    source = CredentialsSource.Session;
                    innerCredentials = credentials.Credentials; // so remaining probes are skipped
                    // don't set proxy and callback, use credentials.Credentials as-is
                }
            }

            if (credentials == null && innerCredentials != null)
            {
                credentials = new AWSPSCredentials(innerCredentials, name, source, self.ProfileLocation, credentialsFilePath);
            }

            return (credentials != null);
        }

        /// <summary>
        /// If the cached session credentials came from a shared-credentials file that has since been
        /// rewritten externally (e.g. by aws-adfs rotating keys), re-resolve the named profile from
        /// disk and update the cached AWSPSCredentials in place. Best-effort: if the profile no longer
        /// exists or resolution fails, the existing cached credentials are kept and the next AWS call
        /// will surface whatever error the SDK returns. See PowerShell-608.
        /// </summary>
        private static void RefreshSessionCredentialsIfFileChanged(AWSPSCredentials cached, Cmdlet cmdlet)
        {
            if (cached == null || !cached.ShouldRefreshFromFile())
                return;

            try
            {
                var refreshChain = new CredentialProfileStoreChain(cached.ProfileLocation);
                if (refreshChain.TryGetProfile(cached.Name, out var refreshedProfile))
                {
                    var refreshedCredentials = AWSCredentialsFactory.GetAWSCredentials(refreshedProfile, refreshChain);
                    if (refreshedCredentials != null)
                    {
                        cached.RefreshFromProfile(refreshedCredentials);
                        cmdlet?.WriteVerbose(string.Format(
                            "Detected change to credentials file '{0}'; re-resolved profile '{1}' from disk.",
                            cached.CredentialsFilePath, cached.Name));
                    }
                }
                else
                {
                    cmdlet?.WriteVerbose(string.Format(
                        "Credentials file '{0}' was modified but profile '{1}' is no longer present; continuing with cached credentials.",
                        cached.CredentialsFilePath, cached.Name));
                }
            }
            catch (Exception ex)
            {
                cmdlet?.WriteDebug(string.Format(
                    "Failed to refresh credentials for profile '{0}' from '{1}': {2}",
                    cached.Name, cached.CredentialsFilePath, ex.Message));
            }
        }

        private static void SetProxyAndCallbackIfNecessary(AWSCredentials innerCredentials, IAWSCredentialsArguments self, PSHost psHost, SessionState sessionState)
        {
            SetupIfFederatedCredentials(innerCredentials, psHost, self, sessionState);
            SetupIfAssumeRoleCredentials(innerCredentials, self, sessionState);
        }

        private static WebProxy GetWebProxy(IAWSCredentialsArguments self, SessionState sessionState)
        {
            var proxySettings = ProxySettings.GetFromSettingsVariable(sessionState);
            return proxySettings != null ? proxySettings.GetWebProxy() : null;
        }

        private static void SetupIfFederatedCredentials(AWSCredentials credentials, PSHost psHost, IAWSCredentialsArguments self, SessionState sessionState)
        {
            // if we have picked up a SAML-based credentials profile, make sure the callback
            // to authenticate the user is set. The underlying SDK will then call us back
            // if it needs to (we could skip setting if the profile indicates its for the
            // default identity, but it's simpler to just set up anyway)
            var samlCredentials = credentials as FederatedAWSCredentials;
            if (samlCredentials != null)
            {
                // set up callback
                var state = new SAMLCredentialCallbackState
                {
                    Host = psHost,
                    CmdletNetworkCredentialParameter = self.NetworkCredential
                };
                samlCredentials.Options.CredentialRequestCallback = UserCredentialCallbackHandler;
                samlCredentials.Options.CustomCallbackState = state;

                //set up proxy
                samlCredentials.Options.ProxySettings = GetWebProxy(self, sessionState);
            }
        }

        private static void SetupIfAssumeRoleCredentials(AWSCredentials credentials, IAWSCredentialsArguments self, SessionState sessionState)
        {
            var assumeRoleCredentials = credentials as AssumeRoleAWSCredentials;
            if (assumeRoleCredentials != null)
            {
                // set up callback
                assumeRoleCredentials.Options.MfaTokenCodeCallback = ReadMFACode;
                // set up proxy
                assumeRoleCredentials.Options.ProxySettings = GetWebProxy(self, sessionState);
            }
        }

        private static String ReadMFACode()
        {
            Console.Write("Enter MFA code:");

            String mfaCode = "";
            while (true)
            {
                ConsoleKeyInfo info = Console.ReadKey(true);
                if (info.Key == ConsoleKey.Backspace)
                {
                    if (mfaCode.Length > 0)
                    {
                        // remove the character from the string
                        mfaCode = mfaCode.Remove(mfaCode.Length - 1);

                        // remove the * from the console
                        var position = Console.CursorLeft - 1;
                        Console.SetCursorPosition(position, Console.CursorTop);
                        Console.Write(" ");
                        Console.SetCursorPosition(position, Console.CursorTop);
                    }
                }
                else if (info.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                else
                {
                    mfaCode += info.KeyChar;
                    Console.Write("*");
                }
            }
            return mfaCode;
        }

        private static NetworkCredential UserCredentialCallbackHandler(CredentialRequestCallbackArgs args)
        {
            var callbackContext = args.CustomState as SAMLCredentialCallbackState;
            if (callbackContext == null) // not our callback, so don't attempt to handle
                return null;

            // if we are not retrying due to auth failure, did the user pre-supply a credential
            // via the -NetworkCredential parameter to either the cmdlet or Set-AWSCredentials?
            PSCredential psCredential = null;
            string msgPrompt = null;
            if (!args.PreviousAuthenticationFailed)
            {
                if (callbackContext.CmdletNetworkCredentialParameter != null)
                {
                    psCredential = callbackContext.CmdletNetworkCredentialParameter;
                    callbackContext.CmdletNetworkCredentialParameter = null; // the cmdlet override is single use
                }
                else if (callbackContext.ShellNetworkCredentialParameter != null)
                    psCredential = callbackContext.ShellNetworkCredentialParameter;
                else
                    msgPrompt = string.Format("Enter your credentials to authenticate and obtain AWS role credentials for the profile '{0}'", args.ProfileName);
            }
            else
                msgPrompt = string.Format("Authentication failed. Enter the password for '{0}' to try again.", args.UserIdentity);

            // some profiles have a user identity expressed in email terms with a mishandled domain, leading to
            // identity of \me@domain.com - the user then has to strip the \, so let's do it for them
            var userIdentity = string.IsNullOrEmpty(args.UserIdentity) ? null : args.UserIdentity.TrimStart('\\');
            if (psCredential == null)
                psCredential = callbackContext.Host.UI.PromptForCredential("Authenticating for AWS Role Credentials", msgPrompt, userIdentity, "");

            return psCredential != null ? psCredential.GetNetworkCredential() : null;
        }
    }

    /// <summary>
    /// Captures the PSHost and executing cmdlet state for use in our credential callback
    /// handler.
    /// </summary>
    internal class SAMLCredentialCallbackState
    {
        /// <summary>
        /// The execution host, used to display credential prompts
        /// </summary>
        public PSHost Host { get; set; }

        /// <summary>
        /// Any PSCredential argument supplied to the current cmdlet invocation.
        /// This overrides ShellNetworkCredentialParameter that may have been set 
        /// in the shell when Set-AWSCredentials was invoked. The value is cleared
        /// after use.
        /// </summary>
        public PSCredential CmdletNetworkCredentialParameter { get; set; }

        /// <summary>
        /// Null or the value of the NetworkCredential parameter that was supplied
        /// when the role profile was set active in the shell via Set-AWSCredentials.
        /// If set, this credential is used if a more local scope credential cannot
        /// be found in SelfNetworkCredentialParameter. This value is retained after 
        /// use.
        /// </summary>
        public PSCredential ShellNetworkCredentialParameter { get; set; }
    }

#endregion

#region Region arguments

    public enum RegionSource
    {
        String, Saved, RegionObject, Session, Environment, InstanceMetadata, Unknown
    }
    /// <summary>
    /// This interface is used for classes that need to do region resolution with the full BaseCmdlet Implementation
    /// </summary>
    public interface IAWSRegionArguments
    {
        object Region { get; }
        string ProfileLocation { get; }
    }
    /// <summary>
    /// Standalone class to resolve a region without a full BaseCmdlet implementation
    /// </summary>
    public class StandaloneRegionArguments : IAWSRegionArguments
    {
        public object Region { get; set; }
        public string ProfileLocation { get; set; }
    }
    /// <summary>
    /// This class contains the methods used to do region resolution and load a user's profile.
    /// </summary>
    public static class IAWSRegionArgumentsMethods
    {
        public static bool TryGetRegion(this IAWSRegionArguments self, bool useInstanceMetadata, out RegionEndpoint region, out RegionSource source, SessionState sessionState)
        {
            if (self == null) throw new ArgumentNullException("self");

            region = null;
            source = RegionSource.Unknown;

            // user gave a command-level region parameter override?
            if (self.Region != null)
            {
                string regionSysName = string.Empty;
                if (self.Region is PSObject)
                {
                    PSObject paramObject = self.Region as PSObject;
                    if (paramObject.BaseObject is AWSRegion)
                        regionSysName = (paramObject.BaseObject as AWSRegion).Region;
                    else
                        regionSysName = paramObject.BaseObject as string;
                }
                else if (self.Region is string)
                    regionSysName = self.Region as string;

                if (string.IsNullOrEmpty(regionSysName))
                    throw new ArgumentException("Unsupported parameter type; Region must be a string containing the system name for a region, or an AWSRegion instance");

                try
                {
                    region = RegionEndpoint.GetBySystemName(regionSysName);
                    source = RegionSource.String;
                }
                catch (Exception)
                {
                    // be nice and informative :-)
                    StringBuilder sb = new StringBuilder("Unsupported Region value. Supported values: ");
                    var regions = RegionEndpoint.EnumerableAllRegions;
                    for (int i = 0; i < regions.Count<RegionEndpoint>(); i++)
                    {
                        if (i > 0) sb.Append(",");
                        sb.Append(regions.ElementAt<RegionEndpoint>(i).SystemName);
                    }
                    throw new ArgumentOutOfRangeException(sb.ToString());
                }
            }

            // user pushed default shell variable? (this allows override of machine-wide environment setting)
            if (region == null && sessionState != null)
            {
                object variableValue = sessionState.PSVariable.GetValue(SessionKeys.AWSRegionVariableName);
                if (variableValue is string)
                {
                    region = RegionEndpoint.GetBySystemName(variableValue as string);
                    source = RegionSource.Session;
                }
            }

            // region set in profile store (including legacy key name)?
            if (region == null)
            {
                // If the cmdlet was invoked with -ProfileName, look up that profile's region first.
                // Otherwise (or if it has no region), fall back to the [default] / legacy-default profile.
                var namedProfile = (self as IAWSCredentialsArguments)?.ProfileName;
                if (!string.IsNullOrEmpty(namedProfile))
                {
                    TryLoadProfile(self, namedProfile, self.ProfileLocation, ref region, ref source);
                }

                if (region == null)
                {
                    if (!TryLoadProfile(self, SettingsStore.PSDefaultSettingName, self.ProfileLocation, ref region, ref source))
                        TryLoadProfile(self, SettingsStore.PSLegacyDefaultSettingName, self.ProfileLocation, ref region, ref source);
                }
            }

            // region set in environment variables?
            if (region == null)
            {
                try
                {
                    var environmentRegion = new EnvironmentVariableAWSRegion();
                    region = environmentRegion.Region;
                    source = RegionSource.Environment;
                }
                catch { }
            }

            // last chance, attempt load from EC2 instance metadata if allowed
            if (region == null && useInstanceMetadata)
            {
                try
                {
                    region = EC2InstanceMetadata.Region;
                    if (region != null)
                        source = RegionSource.InstanceMetadata;
                }
                catch { }
            }

            return (region != null && source != RegionSource.Unknown);
        }

        public static bool TryLoadProfile(this IAWSRegionArguments self, string name, string profileLocation, ref RegionEndpoint region, ref RegionSource source)
        {
            CredentialProfile profile;
            if (SettingsStore.TryGetProfile(name, profileLocation, out profile) && profile.Region != null)
            {
                region = profile.Region;
                source = RegionSource.Saved;
                return true;
            }
            return false;
        }

        public static RegionEndpoint GetRegion(this IAWSRegionArguments self, bool useSDKFallback, SessionState sessionState)
        {
            RegionEndpoint region;
            RegionSource source;
            if (!TryGetRegion(self, useSDKFallback, out region, out source, sessionState))
                region = null;
            return region;
        }
    }

    #endregion


    #region Common arguments

    internal interface IAWSCommonArguments : IAWSRegionArguments, IAWSCredentialsArguments
    {
    }

    internal interface IAWSCommonArgumentsFull : IAWSRegionArguments, IAWSCredentialsArgumentsFull
    {
    }

    #endregion


    #region Concrete classes
    public class AWSRegionArgumentsCmdlet : BaseCmdlet, IAWSRegionArguments
    {
        /// <summary>
        /// <para>
        /// In some cases, the Region parameter collides with other parameters (e.g. RegionName on the Get-EC2Region cmdlet).
        /// This alias is provided to specify the Region to be used for the API call in those cases.
        /// </para>
        /// </summary>
        internal const string RegionParameterAlias = "RegionToCall";

        #region Parameter Region
        /// <summary>
        /// <para>
        /// The system name of an AWS region or an AWSRegion instance. This governs
        /// the endpoint that will be used when calling service operations. Note that 
        /// the AWS resources referenced in a call are usually region-specific.
        /// </para>
        /// <para>
        /// If the Region parameter is supplied the cmdlet ignores the ProfileLocation
        /// parameter.
        /// </para>
        /// </summary>
        [Parameter(Mandatory = false,
                   ValueFromPipeline = true,
                   ValueFromPipelineByPropertyName = true,
                   Position = 210)]
        [Alias(RegionParameterAlias)]
        public object Region { get; set; }
#endregion

#region Parameter ProfileLocation
        /// <summary>
        /// <para>
        /// Used to specify the name and location of the ini-format credential file (shared with
        /// the AWS CLI and other AWS SDKs). When supplied the cmdlet will attempt to read the
        /// default region to be used from the credential file's default profile.
        /// </para>
        /// <para>
        /// If this optional parameter is omitted this cmdlet will search the encrypted credential
        /// file used by the AWS SDK for .NET and AWS Toolkit for Visual Studio first.
        /// If the profile is not found then the cmdlet will search in the ini-format credential
        /// file at the default location: (user's home directory)\.aws\credentials.
        /// </para>
        /// <para>
        /// If this parameter is specified then this cmdlet will only search the ini-format credential
        /// file at the location given.
        /// </para>
        /// <para>
        /// As the current folder can vary in a shell or during script execution it is advised
        /// that you use specify a fully qualified path instead of a relative path.
        /// </para>
        /// </summary>
        /// <remarks>
        /// Note that the encrypted credential file is not supported on all platforms.
        /// It will be skipped when searching for profiles on Windows Nano Server, Mac, and Linux platforms.
        /// </remarks>
        [Parameter(Position = 211, ValueFromPipelineByPropertyName = true)]
        [Alias("AWSProfilesLocation", "ProfilesLocation")]
        public String ProfileLocation { get; set; }
#endregion
    }

    public class AWSCommonArgumentsCmdlet : BaseCmdlet, IAWSCommonArguments
    {
#region Parameter Region
        /// <summary>
        /// The system name of an AWS region or an AWSRegion instance. This governs
        /// the endpoint that will be used when calling service operations. Note that 
        /// the AWS resources referenced in a call are usually region-specific.
        /// </summary>
        [Parameter(Mandatory = false, ValueFromPipelineByPropertyName = true)]
        [Alias(AWSRegionArgumentsCmdlet.RegionParameterAlias)]
        public object Region { get; set; }
#endregion

#region Parameter AccessKey
        /// <summary>
        /// The AWS access key for the user account. This can be a temporary access key
        /// if the corresponding session token is supplied to the -SessionToken parameter.
        /// </summary>
        [Alias("AK")]
        [Parameter(ValueFromPipelineByPropertyName = true)]
        public string AccessKey { get; set; }
#endregion

#region Parameter SecretKey
        /// <summary>
        /// The AWS secret key for the user account. This can be a temporary secret key
        /// if the corresponding session token is supplied to the -SessionToken parameter.
        /// </summary>
        [Alias("SK", "SecretAccessKey")]
        [Parameter(ValueFromPipelineByPropertyName = true)]
        public string SecretKey { get; set; }
#endregion

#region Parameter SessionToken
        /// <summary>
        /// The session token if the access and secret keys are temporary session-based credentials.
        /// </summary>
        [Alias("ST")]
        [Parameter(ValueFromPipelineByPropertyName = true)]
        public string SessionToken { get; set; }
#endregion

#region Parameter ProfileName
        /// <summary>
        /// The user-defined name of an AWS credentials or SAML-based role profile containing
        /// credential information. The profile is expected to be found in the secure credential
        /// file shared with the AWS SDK for .NET and AWS Toolkit for Visual Studio. You can also
        /// specify the name of a profile stored in the .ini-format credential file used with 
        /// the AWS CLI and other AWS SDKs.
        /// </summary>
        [Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("StoredCredentials", "AWSProfileName")]
        public string ProfileName { get; set; }
#endregion

#region Parameter ProfileLocation
        /// <summary>
        /// <para>
        /// Used to specify the name and location of the ini-format credential file (shared with
        /// the AWS CLI and other AWS SDKs)
        /// </para>
        /// <para>
        /// If this optional parameter is omitted this cmdlet will search the encrypted credential
        /// file used by the AWS SDK for .NET and AWS Toolkit for Visual Studio first.
        /// If the profile is not found then the cmdlet will search in the ini-format credential
        /// file at the default location: (user's home directory)\.aws\credentials.
        /// </para>
        /// <para>
        /// If this parameter is specified then this cmdlet will only search the ini-format credential
        /// file at the location given.
        /// </para>
        /// <para>
        /// As the current folder can vary in a shell or during script execution it is advised
        /// that you use specify a fully qualified path instead of a relative path.
        /// </para>
        /// </summary>
        /// <remarks>
        /// Note that the encrypted credential file is not supported on all platforms.
        /// It will be skipped when searching for profiles on Windows Nano Server, Mac, and Linux platforms.
        /// </remarks>
        [Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AWSProfilesLocation", "ProfilesLocation")]
        public string ProfileLocation { get; set; }
#endregion

#region Parameter Credential
        /// <summary>
        /// An AWSCredentials object instance containing access and secret key information,
        /// and optionally a token for session-based credentials.
        /// </summary>
        [Parameter(ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
        public AWSCredentials Credential { get; set; }
#endregion

#region Parameter NetworkCredential
        /// <summary>
        /// Used with SAML-based authentication when ProfileName references a SAML role profile. 
        /// Contains the network credentials to be supplied during authentication with the 
        /// configured identity provider's endpoint. This parameter is not required if the
        /// user's default network identity can or should be used during authentication.
        /// </summary>
        [Parameter(ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
        public PSCredential NetworkCredential { get; set; }
#endregion

        public CredentialProfileOptions GetCredentialProfileOptions()
        {
            return new CredentialProfileOptions
            {
                AccessKey = AccessKey,
                SecretKey = SecretKey,
                Token = SessionToken,
            };
        }
    }
#endregion

#region Helper utils

    public static class SettingsStore
    {
        public const string PSDefaultSettingName = "default";
        public const string PSLegacyDefaultSettingName = "AWS PS Default";

        public static List<ProfileInfo> GetProfileInfo(string profileLocation)
        {
            var profiles = (new CredentialProfileStoreChain(profileLocation)).ListProfiles();
            var result = new List<ProfileInfo>();
            foreach (var profile in profiles)
            {
                string location = null;
                var sharedCredentialsFile = profile.CredentialProfileStore as SharedCredentialsFile;
                if (sharedCredentialsFile == null)
                {
                    var netsSDKCredentialsFile = profile.CredentialProfileStore as NetSDKCredentialsFile;
                    if (netsSDKCredentialsFile != null)
                    {
                        location = null;
                    }
                }
                else
                {
                    location = sharedCredentialsFile.FilePath;
                }
                result.Add(new ProfileInfo
                {
                    ProfileLocation = location,
                    ProfileName = profile.Name,
                    StoreTypeName = profile.CredentialProfileStore.GetType().Name
                });
            }
            return result;
        }

        public static bool ProfileExists(string name, string profileLocation)
        {
            return GetProfileInfo(profileLocation).Any(pi => string.Equals(pi.ProfileName, name, StringComparison.Ordinal));
        }

        public static bool TryGetAWSCredentials(string name, string profileLocation, out AWSCredentials credentials)
        {
            return new CredentialProfileStoreChain(profileLocation).TryGetAWSCredentials(name, out credentials);
        }

        public static bool TryGetProfile(string name, string profileLocation, out CredentialProfile profile)
        {
            return new CredentialProfileStoreChain(profileLocation).TryGetProfile(name, out profile);
        }

        /// <summary>
        /// If <paramref name="credentials"/> are SSO credentials whose cached token has expired and
        /// cannot be refreshed without an interactive login, throws an
        /// <see cref="UnauthorizedAccessException"/> carrying the guided message
        /// "SSO Token has expired. Please login by running Invoke-AWSSSOLogin.". A no-op for any other
        /// credential type. SupportsGettingNewToken is forced off first so this only validates the cached
        /// token and never starts an interactive login flow.
        /// </summary>
        [Obsolete("The cmdlets no longer check the SSO token before a call: the AWS SDK for .NET reports an expired sign-in when it has to refresh the credentials, and the cmdlets add the sign-in cmdlet to that error. This method is no longer used and will be removed in a future major version.")]
        public static void ThrowIfSsoLoginRequired(AWSCredentials credentials)
        {
            if (!(credentials is SSOAWSCredentials ssoCredentials))
                return;

            // Never initiate the interactive login flow from here; only validate the cached token.
            ssoCredentials.Options.SupportsGettingNewToken = false;

            var options = Internal.SSOUtils.BuildSSOTokenManagerGetTokenOptions(
                ssoCredentials, supportsGettingNewToken: false, ssoVerificationCallback: null);
            if (Internal.SSOUtils.IsSsoLoginRequiredAsync(options).GetAwaiter().GetResult())
                throw new UnauthorizedAccessException(
                    "SSO Token has expired. Please login by running Invoke-AWSSSOLogin.");
        }

        // Bounds the walks over inner exceptions and assume-role source credentials.
        private const int MaxRemediationSearchDepth = 8;

        /// <summary>
        /// Describes how a customer signs in again after a sign-in has expired: the cmdlet to run and the
        /// sentence to add to the error.
        /// </summary>
        internal sealed class CredentialRemediation
        {
            internal CredentialRemediation(string command, string hint)
            {
                Command = command;
                Hint = hint;
            }

            /// <summary>The cmdlet that signs in again, for example Invoke-AWSSSOLogin.</summary>
            internal string Command { get; }

            /// <summary>The sentence added to the error message.</summary>
            internal string Hint { get; }

            /// <summary>True when the credentials come from IAM Identity Center.</summary>
            internal bool IsSso => string.Equals(Command, SsoSignInCommand, StringComparison.Ordinal);
        }

        internal const string SsoSignInCommand = "Invoke-AWSSSOLogin";
        internal const string LoginSignInCommand = "Invoke-AWSLogin";

        /// <summary>
        /// The message the cmdlets reported from their own SSO token check before the SDK took over
        /// reporting an expired sign-in. Kept so that the error a customer sees, and matches on, is
        /// unchanged.
        /// </summary>
        internal const string SsoTokenExpiredMessage = "SSO Token has expired. Please login by running Invoke-AWSSSOLogin.";

        /// <summary>
        /// Returns text telling the user which cmdlet to run to sign in again when <paramref name="error"/>
        /// is a non-recoverable credential error raised because an SSO or Login sign-in has expired, or null.
        /// </summary>
        internal static string GetCredentialRemediationHint(AWSCredentials credentials, string profileName, Exception error)
        {
            return GetCredentialRemediation(credentials, profileName, error)?.Hint;
        }

        /// <summary>
        /// Returns how to sign in again when <paramref name="error"/> is a non-recoverable credential error
        /// raised because an SSO or Login sign-in has expired, or null.
        /// <paramref name="credentials"/> are the credentials the failed call used (null when the SDK's default
        /// chain resolved them) and <paramref name="profileName"/> the profile they came from, if known.
        /// Assume-role credentials are followed to their source credentials, and credentials that don't sign
        /// in themselves fall back to what the profile signs in with, which is how an expired bearer token for
        /// an SSO profile is recognized. Errors that a sign-in can't fix, such as STS rejecting the AssumeRole
        /// call, return null.
        ///
        /// Shared with the S3 PSDrive provider, which lives in a separate assembly and cannot reach the
        /// cmdlet base classes.
        /// </summary>
        internal static CredentialRemediation GetCredentialRemediation(AWSCredentials credentials, string profileName, Exception error)
        {
            if (!IsReauthenticationError(error))
                return null;

            string command = null;
            if (credentials != null)
            {
                var root = credentials;
                for (var depth = 0; depth < MaxRemediationSearchDepth && root is AssumeRoleAWSCredentials assumeRole && assumeRole.SourceCredentials != null; depth++)
                    root = assumeRole.SourceCredentials;

                if (root is SSOAWSCredentials)
                    command = SsoSignInCommand;
                else if (root is LoginAWSCredentials)
                    command = LoginSignInCommand;
                else
                    // the credentials themselves don't sign in, but the profile may: a bearer token for an
                    // SSO profile expires the same way, and the error then comes from the token provider
                    command = GetSignInCommandForProfile(profileName);
            }
            else
            {
                // the SDK's default chain resolved the credentials; check what the default profile signs in with
                profileName = Amazon.Runtime.Credentials.DefaultAWSCredentialsIdentityResolver.GetProfileName();
                command = GetSignInCommandForProfile(profileName);
            }

            if (command == null)
                return null;

            var hint = string.IsNullOrEmpty(profileName)
                ? $"Run {command} to sign in again."
                : $"Run {command} -ProfileName {QuoteArgumentIfNeeded(profileName)} to sign in again.";
            return new CredentialRemediation(command, hint);
        }

        // True if the exception chain holds a non-recoverable credential error that isn't an STS rejection.
        private static bool IsReauthenticationError(Exception error)
        {
            var nonRecoverable = false;
            for (var depth = 0; error != null && depth < MaxRemediationSearchDepth; depth++, error = error.InnerException)
            {
                if (error is Amazon.SecurityToken.AmazonSecurityTokenServiceException)
                    return false;
                if (error is AmazonNonRecoverableCredentialsException)
                    nonRecoverable = true;
            }
            return nonRecoverable;
        }

        // Follows source_profile from the named profile and returns the sign-in cmdlet of the profile that
        // supplies the credentials, or null when it doesn't use SSO or Login.
        private static string GetSignInCommandForProfile(string profileName)
        {
            var chain = new CredentialProfileStoreChain();
            for (var depth = 0; depth < MaxRemediationSearchDepth && !string.IsNullOrEmpty(profileName); depth++)
            {
                if (!chain.TryGetProfile(profileName, out var profile))
                    return null;

                var options = profile.Options;
                if (!string.IsNullOrEmpty(options.SsoSession) || !string.IsNullOrEmpty(options.SsoStartUrl))
                    return SsoSignInCommand;
                if (!string.IsNullOrEmpty(options.LoginSession))
                    return LoginSignInCommand;

                profileName = options.SourceProfile;
            }
            return null;
        }

        private static string QuoteArgumentIfNeeded(string value)
        {
            return value.All(c => char.IsLetterOrDigit(c) || c == '-' || c == '_' || c == '.')
                ? value
                : "'" + value.Replace("'", "''") + "'";
        }

        public static IEnumerable<CredentialProfile> ListProfiles(string profileLocation)
        {
            return new CredentialProfileStoreChain(profileLocation).ListProfiles();
        }

        public static void RegisterProfile(CredentialProfileOptions profileOptions, string name, string profileLocation, RegionEndpoint region)
        {
            var profile = new CredentialProfile(name, profileOptions);

            // Reject line breaks before any values reach the shared credentials or config file.
            if (profileOptions != null)
            {
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.AccessKey, nameof(profileOptions.AccessKey));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.CredentialSource, nameof(profileOptions.CredentialSource));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.EndpointName, nameof(profileOptions.EndpointName));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.ExternalID, nameof(profileOptions.ExternalID));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.MfaSerial, nameof(profileOptions.MfaSerial));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.RoleArn, nameof(profileOptions.RoleArn));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.RoleSessionName, nameof(profileOptions.RoleSessionName));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.SecretKey, nameof(profileOptions.SecretKey));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.SourceProfile, nameof(profileOptions.SourceProfile));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.Token, nameof(profileOptions.Token));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.UserIdentity, nameof(profileOptions.UserIdentity));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.CredentialProcess, nameof(profileOptions.CredentialProcess));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.WebIdentityTokenFile, nameof(profileOptions.WebIdentityTokenFile));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.SsoAccountId, nameof(profileOptions.SsoAccountId));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.SsoRegion, nameof(profileOptions.SsoRegion));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.SsoRegistrationScopes, nameof(profileOptions.SsoRegistrationScopes));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.SsoRoleName, nameof(profileOptions.SsoRoleName));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.SsoSession, nameof(profileOptions.SsoSession));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.SsoStartUrl, nameof(profileOptions.SsoStartUrl));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.LoginSession, nameof(profileOptions.LoginSession));
                Internal.IniValidationUtils.ValidatePropertyValue(profileOptions.AwsAccountId, nameof(profileOptions.AwsAccountId));
            }

            Internal.IniValidationUtils.ValidatePropertyValue(region?.SystemName, nameof(region));
            profile.Region = region;
            new CredentialProfileStoreChain(profileLocation).RegisterProfile(profile);
        }

        public static void UnregisterProfile(string name, string profileLocation)
        {
            new CredentialProfileStoreChain(profileLocation).UnregisterProfile(name);
        }
    }

    internal static class SessionKeys
    {
        public const string AWSCredentialsVariableName = "StoredAWSCredentials";
        public const string AWSRegionVariableName = "StoredAWSRegion";
        public const string AWSShowSensitiveData = "AWSPowerShell_Show_Sensitive_Data";
        public const string AWSProxyVariableName = "AWSProxy";
        public const string AWSAutoIterationMode = "AWSPowerShell_AutoIteration_Mode";
    }

    internal static class CredentialProfileOptionsExtractor
    {
#pragma warning disable CS0618 //A class was marked with the Obsolete attribute
        private static HashSet<Type> PassThroughExtractTypes = new HashSet<Type>
        {
            typeof(InstanceProfileAWSCredentials),
            typeof(FederatedAWSCredentials),
        };

        private static HashSet<Type> ThrowExtractTypes = new HashSet<Type>
        {
            typeof(AssumeRoleAWSCredentials),
            typeof(URIBasedRefreshingCredentialHelper),
            typeof(AnonymousAWSCredentials),
            typeof(GenericContainerCredentials),
            typeof(EnvironmentVariablesAWSCredentials),
            typeof(SharedCredentialsFile),
            typeof(EnvironmentVariablesAWSCredentials)
        };
#pragma warning restore CS0618 //A class was marked with the Obsolete attribute

        public static CredentialProfileOptions ExtractProfileOptions(AWSCredentials credentials)
        {
            var type = credentials.GetType();
            if (type == typeof(BasicAWSCredentials) || type == typeof(SessionAWSCredentials))
            {
                var immutableCredentials = credentials.GetCredentials();
                return new CredentialProfileOptions
                {
                    AccessKey = immutableCredentials.AccessKey,
                    SecretKey = immutableCredentials.SecretKey,
                    Token = immutableCredentials.Token
                };
            }
            else if (PassThroughExtractTypes.Contains(type))
                return null;
            else if (ThrowExtractTypes.Contains(type))
                throw new InvalidOperationException("Cannot save credentials of type " + type.Name);
            else
                throw new InvalidOperationException("Unrecognized credentials type: " + type.Name);
        }
    }

    public class ProfileInfo
    {
        public string ProfileName { get; set; }
        public string StoreTypeName { get; set; }
        public string ProfileLocation { get; set; }
    }
#endregion
}
