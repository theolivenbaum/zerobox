using System;
using System.Threading.Tasks;
using Xunit;
using Zerobox;

namespace Zerobox.Tests
{
    // These tests assume "zerobox" is available in the environment path or ZEROBOX_BIN is set.
    // If running in an environment without zerobox built, you must point ZEROBOX_BIN to the
    // executable for these tests to pass.
    public class SandboxTests
    {
        private readonly Sandbox _sandbox;

        public SandboxTests()
        {
            // For tests, allow all permissions just to verify execution wrapper
            var options = new SandboxOptions { AllowAll = true };
            _sandbox = Sandbox.Create(options);
        }

        [Fact]
        public async Task Sh_Echo_ReturnsOutput()
        {
            var result = await _sandbox.Sh("echo hello").TextAsync();
            Assert.Equal("hello\n", result);
        }

        [Fact]
        public async Task Js_ConsoleLog_ReturnsOutput()
        {
            var result = await _sandbox.Js("console.log('hello from node')").TextAsync();
            Assert.Equal("hello from node\n", result);
        }

        [Fact]
        public async Task Exec_ReturnsOutput()
        {
            // Node is typically available, otherwise test fails
            var result = await _sandbox.Exec("node", new[] { "-e", "console.log(42)" }).TextAsync();
            Assert.Equal("42\n", result);
        }

        [Fact]
        public async Task Exec_FailsWithExceptionOnNonZeroExit()
        {
            await Assert.ThrowsAsync<SandboxCommandException>(async () =>
            {
                await _sandbox.Sh("exit 1").TextAsync();
            });
        }
    }
}
