using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Xunit;

namespace Zerobox.Tests
{
    public class SandboxFeaturesTests
    {
        [Fact]
        public async Task Network_DenyNet_BlocksAccess()
        {
            var options = new SandboxOptions
            {
                DenyNet = new[] { "google.com" }
            };

            using var sandbox = Sandbox.Create(options);

            await Assert.ThrowsAsync<SandboxCommandException>(async () =>
            {
                // We use Node's fetch to make it cross-platform
                await sandbox.Js("fetch('https://google.com').then(r => r.status)").TextAsync();
            });
        }

        [Fact]
        public async Task Network_AllowNet_AllowsAccess()
        {
            var options = new SandboxOptions
            {
                AllowNet = new[] { "google.com" }
            };

            using var sandbox = Sandbox.Create(options);

            var result = await sandbox.Js("fetch('https://google.com').then(r => console.log(r.status))").OutputAsync();
            Assert.Equal(0, result.Code);
        }

        [Fact]
        public async Task FileSystem_DenyWrite_BlocksWrite()
        {
            var tempDir = Path.Combine(Path.GetTempPath(), "zerobox_deny_write_test");
            Directory.CreateDirectory(tempDir);

            try
            {
                var options = new SandboxOptions
                {
                    DenyWrite = new[] { tempDir }
                };

                using var sandbox = Sandbox.Create(options);

                await Assert.ThrowsAsync<SandboxCommandException>(async () =>
                {
                    var testFile = Path.Combine(tempDir, "test.txt").Replace("\\", "/");
                    await sandbox.Js($"require('fs').writeFileSync('{testFile}', 'test')").TextAsync();
                });
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
        }

        [Fact]
        public async Task FileSystem_AllowWrite_AllowsWrite()
        {
            var tempDir = Path.Combine(Path.GetTempPath(), "zerobox_allow_write_test");
            Directory.CreateDirectory(tempDir);

            try
            {
                var options = new SandboxOptions
                {
                    AllowWrite = new[] { tempDir }
                };

                using var sandbox = Sandbox.Create(options);

                var testFile = Path.Combine(tempDir, "test.txt").Replace("\\", "/");
                var result = await sandbox.Js($"require('fs').writeFileSync('{testFile}', 'test')").OutputAsync();
                Assert.Equal(0, result.Code);

                // Verify it actually wrote
                Assert.True(File.Exists(Path.Combine(tempDir, "test.txt")));
                var content = await File.ReadAllTextAsync(Path.Combine(tempDir, "test.txt"));
                Assert.Contains("test", content);
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
        }

        [Fact]
        public async Task FileSystem_DenyRead_BlocksRead()
        {
            var tempDir = Path.Combine(Path.GetTempPath(), "zerobox_deny_read_test");
            Directory.CreateDirectory(tempDir);
            var testFile = Path.Combine(tempDir, "test.txt");
            await File.WriteAllTextAsync(testFile, "secret data");

            try
            {
                var options = new SandboxOptions
                {
                    DenyRead = new[] { tempDir }
                };

                using var sandbox = Sandbox.Create(options);

                await Assert.ThrowsAsync<SandboxCommandException>(async () =>
                {
                    var jsPath = testFile.Replace("\\", "/");
                    await sandbox.Js($"console.log(require('fs').readFileSync('{jsPath}', 'utf8'))").TextAsync();
                });
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
        }

        [Fact]
        public async Task FileSystem_AllowRead_AllowsRead()
        {
            var tempDir = Path.Combine(Path.GetTempPath(), "zerobox_allow_read_test");
            Directory.CreateDirectory(tempDir);
            var testFile = Path.Combine(tempDir, "test.txt");
            await File.WriteAllTextAsync(testFile, "public data");

            try
            {
                var options = new SandboxOptions
                {
                    AllowRead = new[] { tempDir }
                };

                using var sandbox = Sandbox.Create(options);

                var jsPath = testFile.Replace("\\", "/");
                var result = await sandbox.Js($"console.log(require('fs').readFileSync('{jsPath}', 'utf8'))").TextAsync();
                Assert.Contains("public data", result);
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
        }

        [Fact]
        public async Task Env_AllowEnv_ExposesVariable()
        {
            var options = new SandboxOptions
            {
                AllowEnv = new[] { "MY_CUSTOM_ENV" }
            };

            Environment.SetEnvironmentVariable("MY_CUSTOM_ENV", "hello_world");

            try
            {
                using var sandbox = Sandbox.Create(options);
                var result = await sandbox.Js("console.log(process.env.MY_CUSTOM_ENV)").TextAsync();
                Assert.Contains("hello_world", result);
            }
            finally
            {
                Environment.SetEnvironmentVariable("MY_CUSTOM_ENV", null);
            }
        }

        [Fact]
        public async Task Env_DenyEnv_HidesVariable()
        {
            var options = new SandboxOptions
            {
                DenyEnv = new[] { "MY_CUSTOM_ENV" }
            };

            Environment.SetEnvironmentVariable("MY_CUSTOM_ENV", "hidden_world");

            try
            {
                using var sandbox = Sandbox.Create(options);
                var result = await sandbox.Js("console.log(process.env.MY_CUSTOM_ENV)").TextAsync();
                Assert.DoesNotContain("hidden_world", result);
            }
            finally
            {
                Environment.SetEnvironmentVariable("MY_CUSTOM_ENV", null);
            }
        }

        [Fact]
        public async Task Secrets_InjectedIntoEnv()
        {
            var options = new SandboxOptions
            {
                Secrets = new Dictionary<string, SecretConfig>
                {
                    ["API_KEY"] = new SecretConfig
                    {
                        Value = "super_secret_key"
                    }
                }
            };

            using var sandbox = Sandbox.Create(options);
            var result = await sandbox.Js("console.log(process.env.API_KEY)").TextAsync();

            // The secret should be injected into the environment.
            // Note: The proxy substitutes this, so inside the sandbox it's a random placeholder,
            // but when logged it prints the placeholder, not the real secret.
            // We just want to check that the environment variable is set to *something* and not undefined/empty.
            Assert.False(string.IsNullOrWhiteSpace(result));
            Assert.DoesNotContain("undefined", result);
            Assert.DoesNotContain("super_secret_key", result); // Should not see the real key
        }
    }
}
