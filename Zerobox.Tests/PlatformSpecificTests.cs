using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Xunit;

namespace Zerobox.Tests
{
    public class PlatformSpecificTests
    {
        private readonly Sandbox _sandbox;

        public PlatformSpecificTests()
        {
            var options = new SandboxOptions { AllowAll = true };
            _sandbox = Sandbox.Create(options);
        }

        [Fact]
        public async Task Run_LinuxSpecificCommand()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                var result = await _sandbox.Sh("uname").TextAsync();
                Assert.Equal("Linux\n", result);
            }
        }

        [Fact]
        public async Task Run_MacSpecificCommand()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                var result = await _sandbox.Sh("uname").TextAsync();
                Assert.Equal("Darwin\n", result);
            }
        }

        [Fact]
        public async Task Run_WindowsSpecificCommand()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                var result = await _sandbox.Exec("cmd.exe", new[] { "/c", "echo windows" }).TextAsync();
                Assert.Equal("windows\r\n", result);
            }
        }
    }
}
