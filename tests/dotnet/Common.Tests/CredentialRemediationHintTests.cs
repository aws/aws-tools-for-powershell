using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Amazon.PowerShell.Common;
using Amazon.Runtime;
using Amazon.SecurityToken;

namespace Common.Tests
{
    [TestClass]
    public class CredentialRemediationHintTests
    {
        private static SSOAWSCredentials CreateSSOCredentials()
        {
            return new SSOAWSCredentials("123456789012", "us-west-2", "ReadOnly", "https://example.awsapps.com/start");
        }

        private static LoginAWSCredentials CreateLoginCredentials()
        {
            return new LoginAWSCredentials(new LoginAWSCredentialsOptions
            {
                LoginSession = "arn:aws:iam::123456789012:user/example",
                Region = "us-west-2",
                ProfileName = "login-profile"
            });
        }

        private static AWSCredentials CreateAssumeRoleCredentials(AWSCredentials source)
        {
            return new AssumeRoleAWSCredentials(source, "arn:aws:iam::123456789012:role/Example", "session");
        }

        private static Exception NonRecoverable()
        {
            return new AmazonNonRecoverableCredentialsException("SSO Token has expired and can not be refreshed. Please reauthenticate.");
        }

        [TestMethod]
        public void SSOCredentials_NonRecoverableError_ReturnsSSOLoginHint()
        {
            var hint = SettingsStore.GetCredentialRemediationHint(CreateSSOCredentials(), null, NonRecoverable());

            Assert.AreEqual("Run Invoke-AWSSSOLogin to sign in again.", hint);
        }

        [TestMethod]
        public void SSOCredentials_WithProfileName_HintIncludesProfileName()
        {
            var hint = SettingsStore.GetCredentialRemediationHint(CreateSSOCredentials(), "my-sso", NonRecoverable());

            Assert.AreEqual("Run Invoke-AWSSSOLogin -ProfileName my-sso to sign in again.", hint);
        }

        [TestMethod]
        public void ProfileNameWithSpaces_IsQuoted()
        {
            var hint = SettingsStore.GetCredentialRemediationHint(CreateSSOCredentials(), "it's mine", NonRecoverable());

            Assert.AreEqual("Run Invoke-AWSSSOLogin -ProfileName 'it''s mine' to sign in again.", hint);
        }

        [TestMethod]
        public void LoginCredentials_NonRecoverableError_ReturnsLoginHint()
        {
            var error = new AmazonNonRecoverableCredentialsException("Login Token has expired and cannot be refreshed. Please reauthenticate.");

            var hint = SettingsStore.GetCredentialRemediationHint(CreateLoginCredentials(), "login-profile", error);

            Assert.AreEqual("Run Invoke-AWSLogin -ProfileName login-profile to sign in again.", hint);
        }

        [TestMethod]
        public void AssumeRoleOverSSO_ReturnsSSOLoginHint()
        {
            var credentials = CreateAssumeRoleCredentials(CreateSSOCredentials());
            var error = new AmazonNonRecoverableCredentialsException("Error calling AssumeRole for role arn:aws:iam::123456789012:role/Example", NonRecoverable());

            var hint = SettingsStore.GetCredentialRemediationHint(credentials, "chained", error);

            Assert.AreEqual("Run Invoke-AWSSSOLogin -ProfileName chained to sign in again.", hint);
        }

        [TestMethod]
        public void AssumeRoleOverLogin_ReturnsLoginHint()
        {
            var credentials = CreateAssumeRoleCredentials(CreateLoginCredentials());

            var hint = SettingsStore.GetCredentialRemediationHint(credentials, null, NonRecoverable());

            Assert.AreEqual("Run Invoke-AWSLogin to sign in again.", hint);
        }

        [TestMethod]
        public void AssumeRoleOverAssumeRoleOverSSO_FollowsChainToRoot()
        {
            var credentials = CreateAssumeRoleCredentials(CreateAssumeRoleCredentials(CreateSSOCredentials()));

            var hint = SettingsStore.GetCredentialRemediationHint(credentials, null, NonRecoverable());

            Assert.AreEqual("Run Invoke-AWSSSOLogin to sign in again.", hint);
        }

        [TestMethod]
        public void NonRecoverableErrorInInnerException_ReturnsHint()
        {
            var error = new InvalidOperationException("outer", new AmazonClientException("middle", NonRecoverable()));

            var hint = SettingsStore.GetCredentialRemediationHint(CreateSSOCredentials(), null, error);

            Assert.AreEqual("Run Invoke-AWSSSOLogin to sign in again.", hint);
        }

        [TestMethod]
        public void StsAccessDenied_ReturnsNoHint()
        {
            // The SDK raises STS rejections as non-recoverable too; signing in again doesn't fix them.
            var credentials = CreateAssumeRoleCredentials(CreateSSOCredentials());
            var error = new AmazonNonRecoverableCredentialsException(
                "Error calling AssumeRole for role arn:aws:iam::123456789012:role/Example",
                new AmazonSecurityTokenServiceException("User is not authorized to perform: sts:AssumeRole"));

            var hint = SettingsStore.GetCredentialRemediationHint(credentials, null, error);

            Assert.IsNull(hint);
        }

        [TestMethod]
        public void NonCredentialException_ReturnsNoHint()
        {
            var hint = SettingsStore.GetCredentialRemediationHint(CreateSSOCredentials(), null, new InvalidOperationException("boom"));

            Assert.IsNull(hint);
        }

        [TestMethod]
        public void RecoverableClientException_ReturnsNoHint()
        {
            var hint = SettingsStore.GetCredentialRemediationHint(CreateSSOCredentials(), null, new AmazonClientException("network error"));

            Assert.IsNull(hint);
        }

        [TestMethod]
        public void StaticCredentials_ReturnsNoHint()
        {
            var hint = SettingsStore.GetCredentialRemediationHint(new BasicAWSCredentials("AKIDEXAMPLE", "secret"), null, NonRecoverable());

            Assert.IsNull(hint);
        }

        [TestMethod]
        public void AssumeRoleOverStaticKeys_ReturnsNoHint()
        {
            var credentials = CreateAssumeRoleCredentials(new BasicAWSCredentials("AKIDEXAMPLE", "secret"));

            var hint = SettingsStore.GetCredentialRemediationHint(credentials, null, NonRecoverable());

            Assert.IsNull(hint);
        }

        [TestMethod]
        public void NullError_ReturnsNoHint()
        {
            Assert.IsNull(SettingsStore.GetCredentialRemediationHint(CreateSSOCredentials(), null, null));
        }

        [TestMethod]
        public void SSOCredentials_RemediationIsMarkedSso()
        {
            // the cmdlets keep raising the message they used to for an expired SSO sign-in, which this flags
            var remediation = SettingsStore.GetCredentialRemediation(CreateSSOCredentials(), "my-sso", NonRecoverable());

            Assert.IsNotNull(remediation);
            Assert.IsTrue(remediation!.IsSso);
            Assert.AreEqual("Invoke-AWSSSOLogin", remediation.Command);
        }

        [TestMethod]
        public void LoginCredentials_RemediationIsNotMarkedSso()
        {
            var remediation = SettingsStore.GetCredentialRemediation(CreateLoginCredentials(), "login-profile", NonRecoverable());

            Assert.IsNotNull(remediation);
            Assert.IsFalse(remediation!.IsSso);
            Assert.AreEqual("Invoke-AWSLogin", remediation.Command);
        }

        [TestMethod]
        public void AssumeRoleOverSSO_RemediationIsMarkedSso()
        {
            var credentials = CreateAssumeRoleCredentials(CreateSSOCredentials());

            var remediation = SettingsStore.GetCredentialRemediation(credentials, null, NonRecoverable());

            Assert.IsNotNull(remediation);
            Assert.IsTrue(remediation!.IsSso);
        }

        [TestMethod]
        public void SsoTokenExpiredMessage_IsTheMessageTheCmdletsUsedBefore()
        {
            // pinned: scripts match on this text, so it must not drift
            Assert.AreEqual("SSO Token has expired. Please login by running Invoke-AWSSSOLogin.",
                SettingsStore.SsoTokenExpiredMessage);
        }
    }
}
