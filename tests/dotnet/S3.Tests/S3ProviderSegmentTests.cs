using Amazon.PowerShell.Cmdlets.S3;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace S3.Tests
{
    // Listed names with an empty, "." or ".." segment are skipped by the S3 drive, because the engine
    // normalizes such paths and a later operation would act on a different object than the one listed.
    [TestClass]
    public class S3ProviderSegmentTests
    {
        [DataTestMethod]
        [DataRow("..")]
        [DataRow(".")]
        [DataRow("../y")]
        [DataRow("a/./b")]
        [DataRow("..\\..\\other-bucket\\key")]
        [DataRow("a\\.\\b")]
        [DataRow("/x")]
        [DataRow("a//b")]
        [DataRow("a\\\\b")]
        [DataRow("a/\\b")]
        [DataRow("a/")]
        [DataRow("a\\")]
        public void FlagsUnsafeSegments(string name)
        {
            Assert.IsTrue(S3Provider.HasUnsafeSegment(name));
        }

        [DataTestMethod]
        [DataRow("notes.txt")]
        [DataRow(".config")]
        [DataRow("v1..v2")]
        [DataRow("...")]
        [DataRow("..x")]
        [DataRow("sub/deep.txt")]
        [DataRow("a\\b")]
        [DataRow("AWS.S3::bucket")]
        public void AllowsOrdinaryNames(string name)
        {
            Assert.IsFalse(S3Provider.HasUnsafeSegment(name));
        }
    }
}
