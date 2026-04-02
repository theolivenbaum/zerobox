using System;
using Xunit;
using Zerobox;

namespace Zerobox.Tests
{
    public class BinaryResolverTests
    {
        [Fact]
        public void ResolveBinary_ReturnsEnvVarIfSet()
        {
            var original = Environment.GetEnvironmentVariable("ZEROBOX_BIN");
            try
            {
                Environment.SetEnvironmentVariable("ZEROBOX_BIN", "/custom/path/to/zerobox");
                var bin = BinaryResolver.ResolveBinary();
                Assert.Equal("/custom/path/to/zerobox", bin);
            }
            finally
            {
                Environment.SetEnvironmentVariable("ZEROBOX_BIN", original);
            }
        }

        [Fact]
        public void ResolveBinary_ReturnsDefaultIfNotSet()
        {
            var original = Environment.GetEnvironmentVariable("ZEROBOX_BIN");
            try
            {
                Environment.SetEnvironmentVariable("ZEROBOX_BIN", null);
                var bin = BinaryResolver.ResolveBinary();
                Assert.Equal("zerobox", bin);
            }
            finally
            {
                Environment.SetEnvironmentVariable("ZEROBOX_BIN", original);
            }
        }
    }
}
