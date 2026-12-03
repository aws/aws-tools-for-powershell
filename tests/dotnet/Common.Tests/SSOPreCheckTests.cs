using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Amazon.PowerShell.Common;
using Amazon.Runtime;

namespace Common.Tests
{
    [TestClass]
    public class SSOPreCheckTests
    {
        // Returns credentials that expire at a fixed time and counts how often they're fetched.
        private class FixedExpiryCredentials : RefreshingAWSCredentials
        {
            private readonly TimeSpan _lifetime;
            public int Fetches { get; private set; }

            public FixedExpiryCredentials(TimeSpan lifetime)
            {
                _lifetime = lifetime;
            }

            protected override CredentialsRefreshState GenerateNewCredentials()
            {
                Fetches++;
                return new CredentialsRefreshState(
                    new ImmutableCredentials("AKIDEXAMPLE", "secret", "token"),
                    DateTime.UtcNow + _lifetime);
            }
        }

        // SSO credentials whose role credentials come from the test instead of the SSO service. The start URL is
        // unique, so there's never a cached SSO token for it.
        private class FakeSSOCredentials : SSOAWSCredentials
        {
            public FakeSSOCredentials()
                : base("123456789012", "us-west-2", "ReadOnly", "https://" + Guid.NewGuid().ToString("N") + ".example.com/start")
            {
            }

            protected override CredentialsRefreshState GenerateNewCredentials()
            {
                return new CredentialsRefreshState(
                    new ImmutableCredentials("AKIDEXAMPLE", "secret", "token"),
                    DateTime.UtcNow.AddHours(1));
            }
        }

        [TestMethod]
        public void ThrowIfSsoLoginRequired_NoTokenAndNothingCached_Throws()
        {
            var credentials = new FakeSSOCredentials();

            var ex = Assert.ThrowsException<UnauthorizedAccessException>(() => SettingsStore.ThrowIfSsoLoginRequired(credentials));
            StringAssert.Contains(ex.Message, "Invoke-AWSSSOLogin");
        }

        [TestMethod]
        public void ThrowIfSsoLoginRequired_ValidRoleCredentialsCached_SkipsTokenCheck()
        {
            var credentials = new FakeSSOCredentials();
            credentials.GetCredentials();

            // there's no SSO token for the start URL, so the token check would throw
            SettingsStore.ThrowIfSsoLoginRequired(credentials);

            Assert.IsFalse(credentials.Options.SupportsGettingNewToken);
        }

        [TestMethod]
        public void HasValidCachedCredentials_NothingCached_ReturnsFalse()
        {
            var credentials = new FixedExpiryCredentials(TimeSpan.FromHours(1));

            Assert.IsFalse(SettingsStore.HasValidCachedCredentials(credentials));
            Assert.AreEqual(0, credentials.Fetches);
        }

        [TestMethod]
        public void HasValidCachedCredentials_UnexpiredCredentialsCached_ReturnsTrue()
        {
            var credentials = new FixedExpiryCredentials(TimeSpan.FromHours(1));
            credentials.GetCredentials();

            Assert.IsTrue(SettingsStore.HasValidCachedCredentials(credentials));
            Assert.AreEqual(1, credentials.Fetches);
        }

        [TestMethod]
        public void HasValidCachedCredentials_Null_ReturnsFalse()
        {
            Assert.IsFalse(SettingsStore.HasValidCachedCredentials(null!));
        }

        [TestMethod]
        public void HasValidCachedCredentials_NewSSOCredentials_ReturnsFalse()
        {
            // a provider that hasn't fetched role credentials yet still gets the token check
            var credentials = new SSOAWSCredentials("123456789012", "us-west-2", "ReadOnly", "https://example.awsapps.com/start");

            Assert.IsFalse(SettingsStore.HasValidCachedCredentials(credentials));
        }

        [TestMethod]
        public void ThrowIfSsoLoginRequired_NonSSOCredentials_IsNoOp()
        {
            SettingsStore.ThrowIfSsoLoginRequired(new BasicAWSCredentials("AKIDEXAMPLE", "secret"));
            SettingsStore.ThrowIfSsoLoginRequired(null!);
        }
    }
}
