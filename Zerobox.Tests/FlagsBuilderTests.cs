using System.Collections.Generic;
using System.Linq;
using Xunit;
using Zerobox;

namespace Zerobox.Tests
{
    public class FlagsBuilderTests
    {
        [Fact]
        public void ReturnsEmptyArrayForDefaultOptions()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions());
            Assert.Empty(flags);
        }

        [Fact]
        public void ReturnsAllowAllWithoutFsNetFlags()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions
            {
                AllowAll = true,
                AllowWrite = new[] { "/tmp" }
            });
            Assert.Equal(new[] { "--allow-all" }, flags);
        }

        [Fact]
        public void ReturnsNoSandboxAndNothingElse()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions
            {
                NoSandbox = true,
                AllowWrite = new[] { "/tmp" }
            });
            Assert.Equal(new[] { "--no-sandbox" }, flags);
        }

        [Fact]
        public void BuildsStrictSandboxFlag()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions
            {
                StrictSandbox = true,
                AllowWrite = new[] { "/tmp" }
            });
            Assert.Contains("--strict-sandbox", flags);
            Assert.Contains("--allow-write=/tmp", flags);
        }

        [Fact]
        public void BuildsAllowReadWithCommaSeparatedPaths()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions
            {
                AllowRead = new[] { "/tmp", "/data" }
            });
            Assert.Equal(new[] { "--allow-read=/tmp,/data" }, flags);
        }

        [Fact]
        public void BuildsDenyRead()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions
            {
                DenyRead = new[] { "/secret" }
            });
            Assert.Equal(new[] { "--deny-read=/secret" }, flags);
        }

        [Fact]
        public void BuildsAllowNetAsBoolean()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions
            {
                AllowNet = true
            });
            Assert.Equal(new[] { "--allow-net" }, flags);
        }

        [Fact]
        public void BuildsAllowNetWithDomains()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions
            {
                AllowNet = new[] { "example.com", "api.example.com" }
            });
            Assert.Equal(new[] { "--allow-net=example.com,api.example.com" }, flags);
        }

        [Fact]
        public void IgnoresAllowNetFalse()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions
            {
                AllowNet = false
            });
            Assert.Empty(flags);
        }

        [Fact]
        public void BuildsEnvFlags()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions
            {
                Env = new Dictionary<string, string> { { "FOO", "bar" } }
            });
            Assert.Equal(new[] { "--env", "FOO=bar" }, flags);
        }

        [Fact]
        public void BuildsAllowEnvAsBoolean()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions
            {
                AllowEnv = true
            });
            Assert.Equal(new[] { "--allow-env" }, flags);
        }

        [Fact]
        public void BuildsAllowEnvWithKeys()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions
            {
                AllowEnv = new[] { "PATH", "HOME" }
            });
            Assert.Equal(new[] { "--allow-env=PATH,HOME" }, flags);
        }

        [Fact]
        public void EmitsSecretAndSecretHostFlags()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions
            {
                Secrets = new Dictionary<string, SecretConfig>
                {
                    { "API_KEY", new SecretConfig { Value = "sk-123", Hosts = new[] { "api.example.com" } } }
                }
            });
            Assert.Contains("--secret", flags);
            Assert.Contains("API_KEY=sk-123", flags);
            Assert.Contains("--secret-host", flags);
            Assert.Contains("API_KEY=api.example.com", flags);
        }

        [Fact]
        public void SecretWithoutHostsEmitsOnlySecret()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions
            {
                Secrets = new Dictionary<string, SecretConfig>
                {
                    { "TOKEN", new SecretConfig { Value = "abc", Hosts = new string[0] } }
                }
            });
            Assert.Contains("--secret", flags);
            Assert.Contains("TOKEN=abc", flags);
            Assert.DoesNotContain("--secret-host", flags);
        }

        [Fact]
        public void MergesSecretHostsWithExistingAllowNetDomains()
        {
            var flags = FlagsBuilder.BuildFlags(new SandboxOptions
            {
                AllowNet = new[] { "other.com" },
                Secrets = new Dictionary<string, SecretConfig>
                {
                    { "KEY", new SecretConfig { Value = "v", Hosts = new[] { "api.com" } } }
                }
            });
            Assert.Contains("--allow-net=other.com,api.com", flags);
        }
    }
}
