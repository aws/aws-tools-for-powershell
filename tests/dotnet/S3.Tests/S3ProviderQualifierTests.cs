using Amazon.PowerShell.Cmdlets.S3;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace S3.Tests
{
    // The S3 drive strips a leading provider qualifier ("AWS.S3::" or "<Module>\AWS.S3::") from paths.
    // Only an exact qualifier may match: anything else would let a key segment such as
    // "AWS.S3::other-bucket\key" redirect an operation to another bucket.
    [TestClass]
    public class S3ProviderQualifierTests
    {
        private const string Provider = "AWS.S3";

        [DataTestMethod]
        [DataRow("AWS.S3", "AWS.Tools.S3")]
        [DataRow("aws.s3", "AWS.Tools.S3")]
        [DataRow("AWS.Tools.S3\\AWS.S3", "AWS.Tools.S3")]
        [DataRow("AWS.Tools.S3/AWS.S3", "AWS.Tools.S3")]
        [DataRow("AWSPowerShell\\AWS.S3", "AWSPowerShell")]
        [DataRow("AWSPowerShell.NetCore\\AWS.S3", "AWSPowerShell.NetCore")]
        [DataRow("AWS.S3", null)]
        public void Matches(string qualifier, string? moduleName)
        {
            Assert.IsTrue(S3Provider.IsProviderQualifier(qualifier, Provider, moduleName));
        }

        [DataTestMethod]
        [DataRow("bucket\\home\\AWS.S3", "AWS.Tools.S3")]
        [DataRow("bucket/home/alice/AWS.S3", "AWS.Tools.S3")]
        [DataRow("bucket\\AWS.S3", "AWS.Tools.S3")]
        [DataRow("bucket\\AWS.Tools.S3\\AWS.S3", "AWS.Tools.S3")]
        [DataRow("aws.tools.s3\\aws.s3", "AWS.Tools.S3")]
        [DataRow("aws.tools.s3\\AWS.S3", "AWS.Tools.S3")]
        [DataRow("awspowershell\\AWS.S3", "AWSPowerShell")]
        [DataRow("AWSPowerShell\\AWS.S3", "AWS.Tools.S3")]
        [DataRow("AWS.Tools.S3\\AWS.S3", null)]
        [DataRow("AWS.S3x", "AWS.Tools.S3")]
        [DataRow("", "AWS.Tools.S3")]
        [DataRow(null, "AWS.Tools.S3")]
        public void DoesNotMatch(string? qualifier, string? moduleName)
        {
            Assert.IsFalse(S3Provider.IsProviderQualifier(qualifier!, Provider, moduleName!));
        }

        // The provider's own entry point takes the module name from the assembly ("AWS.Tools.S3"), not
        // from ProviderInfo.ModuleName, which keeps the import casing. A lowercase module segment, which
        // is what a bucket named "aws.tools.s3" produces, must not match even if the module was imported
        // with that casing.
        [DataTestMethod]
        [DataRow("AWS.S3", true)]
        [DataRow("AWS.Tools.S3\\AWS.S3", true)]
        [DataRow("aws.tools.s3\\AWS.S3", false)]
        [DataRow("aws.tools.s3\\aws.s3", false)]
        [DataRow("Aws.Tools.S3\\AWS.S3", false)]
        public void ProviderEntryPointUsesAssemblyName(string qualifier, bool expected)
        {
            Assert.AreEqual(expected, S3Provider.IsProviderQualifier(qualifier));
        }
    }
}
