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
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management.Automation;
using Amazon.Runtime;
using Amazon.Runtime.CredentialManagement;
using Amazon.Runtime.Internal.Settings;

namespace Amazon.PowerShell.Common
{
    /// <summary>
    /// Holds the credentials resolved from -ProfileName for one shell session, so cmdlets that use the
    /// same profile share one provider: it fetches credentials once per credential lifetime instead of
    /// once per cmdlet, and its refresh state carries over from one cmdlet to the next. Each runspace has
    /// its own cache, stored in a session variable, so runspaces, jobs and parallel pipelines never share
    /// another runspace's callbacks.
    ///
    /// An entry is replaced when any file backing the profile chain has changed since it was cached, so
    /// edits to the credentials or config file take effect on the next cmdlet.
    /// </summary>
    internal class ProfileCredentialsCache
    {
        internal const string SessionVariableName = "AWSPowerShell_ProfileCredentialsCache";

        private readonly object _lock = new object();
        private readonly Dictionary<string, Entry> _entries = new Dictionary<string, Entry>(StringComparer.Ordinal);

        private class Entry
        {
            public AWSCredentials Credentials;
            public string Fingerprint;
        }

        /// <summary>
        /// Returns the cache for the session, creating it on first use. Returns null when there is no session.
        /// </summary>
        internal static ProfileCredentialsCache GetOrCreate(SessionState sessionState)
        {
            if (sessionState == null)
                return null;

            if (sessionState.PSVariable.GetValue("global:" + SessionVariableName) is ProfileCredentialsCache cache)
                return cache;

            cache = new ProfileCredentialsCache();
            sessionState.PSVariable.Set("global:" + SessionVariableName, cache);
            return cache;
        }

        /// <summary>
        /// Clears the session's cache, if it has one. Cmdlets that change profiles or sign-in state call this
        /// so the next cmdlet resolves its profile again.
        /// </summary>
        internal static void Clear(SessionState sessionState)
        {
            if (sessionState?.PSVariable.GetValue("global:" + SessionVariableName) is ProfileCredentialsCache cache)
                cache.Clear();
        }

        /// <summary>
        /// Only the providers that refresh temporary credentials through the SDK's refresh lifecycle are
        /// cached. Static keys are cheap to rebuild and are re-read when the credentials file changes.
        /// credential_process and SAML credentials keep resolving once per cmdlet: a process may return
        /// credentials that never expire, and SAML credentials keep per-host callback state.
        /// </summary>
        internal static bool IsCacheable(AWSCredentials credentials)
        {
            return credentials is AssumeRoleAWSCredentials
                || credentials is AssumeRoleWithWebIdentityCredentials
                || credentials is SSOAWSCredentials
                || credentials is LoginAWSCredentials;
        }

        /// <summary>
        /// Returns the cached credentials for the profile if the files backing it haven't changed since
        /// they were cached.
        /// </summary>
        internal bool TryGet(string profileName, string profileLocation, out AWSCredentials credentials)
        {
            credentials = null;
            if (string.IsNullOrEmpty(profileName))
                return false;

            var key = GetKey(profileName, profileLocation);
            var fingerprint = GetFingerprint(profileLocation);
            lock (_lock)
            {
                if (!_entries.TryGetValue(key, out var entry))
                    return false;

                if (!string.Equals(entry.Fingerprint, fingerprint, StringComparison.Ordinal))
                {
                    // don't dispose the evicted provider: a pipeline that's still running may hold it
                    _entries.Remove(key);
                    return false;
                }

                credentials = entry.Credentials;
                return true;
            }
        }

        /// <summary>
        /// Caches the credentials resolved for the profile if they're cacheable.
        /// </summary>
        internal void Add(string profileName, string profileLocation, AWSCredentials credentials)
        {
            if (string.IsNullOrEmpty(profileName) || !IsCacheable(credentials))
                return;

            var entry = new Entry
            {
                Credentials = credentials,
                Fingerprint = GetFingerprint(profileLocation)
            };
            lock (_lock)
            {
                _entries[GetKey(profileName, profileLocation)] = entry;
            }
        }

        /// <summary>
        /// Removes all entries.
        /// </summary>
        internal void Clear()
        {
            lock (_lock)
            {
                _entries.Clear();
            }
        }

        /// <summary>
        /// The number of cached entries.
        /// </summary>
        internal int Count
        {
            get
            {
                lock (_lock)
                {
                    return _entries.Count;
                }
            }
        }

        public override string ToString()
        {
            return $"{nameof(ProfileCredentialsCache)} ({Count} entries)";
        }

        private static string GetKey(string profileName, string profileLocation)
        {
            return profileName + "|" + NormalizeLocation(profileLocation);
        }

        private static string NormalizeLocation(string profileLocation)
        {
            if (string.IsNullOrEmpty(profileLocation))
                return string.Empty;
            try
            {
                return Path.GetFullPath(profileLocation);
            }
            catch
            {
                return profileLocation;
            }
        }

        /// <summary>
        /// Returns the last-write time and length of each file the profile chain reads: the shared
        /// credentials file, the shared config file and, for the default chain, the .NET SDK credential store.
        /// </summary>
        internal static string GetFingerprint(string profileLocation)
        {
            var paths = new List<string>();
            if (!string.IsNullOrEmpty(profileLocation))
                paths.Add(profileLocation);
            else
            {
                paths.Add(string.IsNullOrEmpty(AWSConfigs.AWSProfilesLocation) ? SharedCredentialsFile.DefaultFilePath : AWSConfigs.AWSProfilesLocation);
                paths.Add(GetNetSDKCredentialsFilePath());
            }
            paths.Add(SharedCredentialsFile.DefaultConfigFilePath);

            return string.Join(";", paths.Select(GetFileStamp));
        }

        private static string GetNetSDKCredentialsFilePath()
        {
            try
            {
                var folder = PersistenceManager.GetSettingsStoreFolder();
                return string.IsNullOrEmpty(folder) ? null : Path.Combine(folder, SettingsConstants.RegisteredProfiles + ".json");
            }
            catch
            {
                return null;
            }
        }

        private static string GetFileStamp(string path)
        {
            if (string.IsNullOrEmpty(path))
                return string.Empty;
            try
            {
                var file = new FileInfo(path);
                return file.Exists ? $"{file.LastWriteTimeUtc.Ticks}:{file.Length}" : "-";
            }
            catch
            {
                return "?";
            }
        }
    }
}
