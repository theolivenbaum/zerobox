using System;
using System.Diagnostics;
using System.IO;

namespace Zerobox
{
    public static class BinaryResolver
    {
        public static string ResolveBinary()
        {
            var envBin = Environment.GetEnvironmentVariable("ZEROBOX_BIN");
            if (!string.IsNullOrEmpty(envBin))
            {
                return envBin;
            }

            // Fallback to "zerobox" on PATH.
            // On Windows, the actual executable name will typically be "zerobox.exe".
            // In C# Process.Start, if we just say "zerobox", it might resolve if it's in the PATH,
            // but explicitly searching is safer. We'll just return "zerobox" and let the Process
            // resolution handle it.
            return "zerobox";
        }

        public static string VerifyBinary()
        {
            var bin = ResolveBinary();
            try
            {
                var processInfo = new ProcessStartInfo
                {
                    FileName = bin,
                    Arguments = "--help",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(processInfo);
                process?.WaitForExit();

                // If it successfully ran (even if exit code is not 0), we assume the binary is reachable.
                return bin;
            }
            catch (System.ComponentModel.Win32Exception)
            {
                // File not found exception from Process.Start
                throw new Exception($"zerobox binary not found at \"{bin}\". Ensure it is in your PATH or set ZEROBOX_BIN.");
            }
        }
    }
}
