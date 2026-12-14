using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Amazon.PowerShell.Common;
using Amazon.Runtime;

namespace Common.Tests
{
    [TestClass]
    public class ProfileCredentialsCacheTests
    {
        private string _profileLocation = null!;

        [TestInitialize]
        public void Setup()
        {
            _profileLocation = Path.Combine(Path.GetTempPath(), "pcc-" + Guid.NewGuid().ToString("N"), "credentials");
            Directory.CreateDirectory(Path.GetDirectoryName(_profileLocation)!);
            File.WriteAllText(_profileLocation, "[role]\nrole_arn = arn:aws:iam::123456789012:role/Example\nsource_profile = base\n");
        }

        [TestCleanup]
        public void Cleanup()
        {
            try { Directory.Delete(Path.GetDirectoryName(_profileLocation)!, true); } catch { }
        }

        private static AWSCredentials CreateRefreshingCredentials()
        {
            return new AssumeRoleAWSCredentials(new BasicAWSCredentials("AKIDEXAMPLE", "secret"), "arn:aws:iam::123456789012:role/Example", "session");
        }

        [TestMethod]
        public void TryGet_EmptyCache_Misses()
        {
            var cache = new ProfileCredentialsCache();

            Assert.IsFalse(cache.TryGet("role", _profileLocation, out var credentials));
            Assert.IsNull(credentials);
        }

        [TestMethod]
        public void TryGet_AfterAdd_ReturnsSameInstance()
        {
            var cache = new ProfileCredentialsCache();
            var added = CreateRefreshingCredentials();

            cache.Add("role", _profileLocation, added);

            Assert.IsTrue(cache.TryGet("role", _profileLocation, out var credentials));
            Assert.AreSame(added, credentials);
        }

        [TestMethod]
        public void TryGet_DifferentProfileName_Misses()
        {
            var cache = new ProfileCredentialsCache();
            cache.Add("role", _profileLocation, CreateRefreshingCredentials());

            Assert.IsFalse(cache.TryGet("other", _profileLocation, out _));
        }

        [TestMethod]
        public void TryGet_ProfileNameIsCaseSensitive()
        {
            var cache = new ProfileCredentialsCache();
            cache.Add("role", _profileLocation, CreateRefreshingCredentials());

            Assert.IsFalse(cache.TryGet("ROLE", _profileLocation, out _));
        }

        [TestMethod]
        public void TryGet_DifferentProfileLocation_Misses()
        {
            var cache = new ProfileCredentialsCache();
            cache.Add("role", _profileLocation, CreateRefreshingCredentials());

            var otherLocation = Path.Combine(Path.GetDirectoryName(_profileLocation)!, "other-credentials");
            File.WriteAllText(otherLocation, "[role]\n");

            Assert.IsFalse(cache.TryGet("role", otherLocation, out _));
        }

        [TestMethod]
        public void TryGet_ProfileFileChanged_MissesAndEvicts()
        {
            var cache = new ProfileCredentialsCache();
            cache.Add("role", _profileLocation, CreateRefreshingCredentials());

            File.AppendAllText(_profileLocation, "duration_seconds = 900\n");
            File.SetLastWriteTimeUtc(_profileLocation, DateTime.UtcNow.AddMinutes(1));

            Assert.IsFalse(cache.TryGet("role", _profileLocation, out _));
            Assert.AreEqual(0, cache.Count);
        }

        [TestMethod]
        public void TryGet_ProfileFileTouched_Misses()
        {
            // same length, newer timestamp
            var cache = new ProfileCredentialsCache();
            cache.Add("role", _profileLocation, CreateRefreshingCredentials());

            File.SetLastWriteTimeUtc(_profileLocation, DateTime.UtcNow.AddMinutes(1));

            Assert.IsFalse(cache.TryGet("role", _profileLocation, out _));
        }

        [TestMethod]
        public void TryGet_ProfileFileDeleted_Misses()
        {
            var cache = new ProfileCredentialsCache();
            cache.Add("role", _profileLocation, CreateRefreshingCredentials());

            File.Delete(_profileLocation);

            Assert.IsFalse(cache.TryGet("role", _profileLocation, out _));
        }

        [TestMethod]
        public void Add_StaticCredentials_AreNotCached()
        {
            var cache = new ProfileCredentialsCache();

            cache.Add("basic", _profileLocation, new BasicAWSCredentials("AKIDEXAMPLE", "secret"));
            cache.Add("session", _profileLocation, new SessionAWSCredentials("AKIDEXAMPLE", "secret", "token"));

            Assert.AreEqual(0, cache.Count);
            Assert.IsFalse(cache.TryGet("basic", _profileLocation, out _));
        }

        [TestMethod]
        public void IsCacheable_OnlyLifecycleManagedProviders()
        {
            Assert.IsTrue(ProfileCredentialsCache.IsCacheable(CreateRefreshingCredentials()));
            Assert.IsTrue(ProfileCredentialsCache.IsCacheable(new SSOAWSCredentials("123456789012", "us-west-2", "ReadOnly", "https://example.awsapps.com/start")));
            Assert.IsTrue(ProfileCredentialsCache.IsCacheable(new AssumeRoleWithWebIdentityCredentials(Path.Combine(Path.GetTempPath(), "token-file"), "arn:aws:iam::123456789012:role/Example", "session")));
            Assert.IsTrue(ProfileCredentialsCache.IsCacheable(new LoginAWSCredentials(new LoginAWSCredentialsOptions
            {
                LoginSession = "arn:aws:iam::123456789012:user/example",
                Region = "us-west-2",
                ProfileName = "login-profile"
            })));
            Assert.IsFalse(ProfileCredentialsCache.IsCacheable(new ProcessAWSCredentials("credential-process")));
            Assert.IsFalse(ProfileCredentialsCache.IsCacheable(new BasicAWSCredentials("AKIDEXAMPLE", "secret")));
            Assert.IsFalse(ProfileCredentialsCache.IsCacheable(new SessionAWSCredentials("AKIDEXAMPLE", "secret", "token")));
            Assert.IsFalse(ProfileCredentialsCache.IsCacheable(new AnonymousAWSCredentials()));
            Assert.IsFalse(ProfileCredentialsCache.IsCacheable(null!));
        }

        [TestMethod]
        public void Add_ReplacesExistingEntry()
        {
            var cache = new ProfileCredentialsCache();
            var second = CreateRefreshingCredentials();
            cache.Add("role", _profileLocation, CreateRefreshingCredentials());

            cache.Add("role", _profileLocation, second);

            Assert.AreEqual(1, cache.Count);
            Assert.IsTrue(cache.TryGet("role", _profileLocation, out var credentials));
            Assert.AreSame(second, credentials);
        }

        [TestMethod]
        public void Clear_RemovesAllEntries()
        {
            var cache = new ProfileCredentialsCache();
            cache.Add("a", _profileLocation, CreateRefreshingCredentials());
            cache.Add("b", _profileLocation, CreateRefreshingCredentials());

            cache.Clear();

            Assert.AreEqual(0, cache.Count);
            Assert.IsFalse(cache.TryGet("a", _profileLocation, out _));
        }

        [TestMethod]
        public void Instances_AreIsolated()
        {
            // each session gets its own instance
            var first = new ProfileCredentialsCache();
            var second = new ProfileCredentialsCache();

            first.Add("role", _profileLocation, CreateRefreshingCredentials());

            Assert.IsFalse(second.TryGet("role", _profileLocation, out _));
        }

        [TestMethod]
        public void NullOrEmptyProfileName_IsIgnored()
        {
            var cache = new ProfileCredentialsCache();

            cache.Add(null!, _profileLocation, CreateRefreshingCredentials());
            cache.Add("", _profileLocation, CreateRefreshingCredentials());

            Assert.AreEqual(0, cache.Count);
            Assert.IsFalse(cache.TryGet("", _profileLocation, out _));
        }
    }
}
