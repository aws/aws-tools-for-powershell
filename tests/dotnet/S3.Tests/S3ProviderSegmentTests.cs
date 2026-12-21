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

        // A bucket-root key starting with "AWS.S3::" would be emitted as "<bucket>\AWS.S3::...", which the
        // engine keeps as an already provider-qualified PSPath when the bucket is named like the module.
        [DataTestMethod]
        [DataRow("AWS.S3::other-bucket/secret.txt", true)]
        [DataRow("aws.s3::other-bucket/secret.txt", true)]
        [DataRow("AWS.S3::other-bucket/", true)]
        [DataRow("AWS.S3::other-bucket\\secret.txt", true)]
        [DataRow("home/alice/AWS.S3::other-bucket/secret.txt", false)]
        [DataRow("AWS.S3/x", false)]
        [DataRow("AWS.S3:x", false)]
        [DataRow("notes::AWS.S3.txt", false)]
        public void FlagsBucketRootProviderQualifier(string fullKey, bool expected)
        {
            Assert.AreEqual(expected, S3Provider.StartsWithProviderQualifier(fullKey));
            var name = fullKey.TrimEnd('/');
            Assert.AreEqual(expected, S3Provider.IsUnsafeKey(name, fullKey));
        }
    }
}
