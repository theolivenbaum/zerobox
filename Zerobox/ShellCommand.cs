using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Zerobox
{
    public class ShellCommand
    {
        private readonly string _bin;
        private readonly List<string> _argv;

        public ShellCommand(string bin, string[] flags, string cmd, string[] args)
        {
            _bin = bin;
            _argv = new List<string>(flags);
            _argv.Add("--");
            _argv.Add(cmd);
            _argv.AddRange(args);
        }

        private async Task<CommandOutput> RunAsync(CommandOptions? options)
        {
            var cancellationToken = options?.CancellationToken ?? CancellationToken.None;

            var processInfo = new ProcessStartInfo
            {
                FileName = _bin,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            foreach (var arg in _argv)
            {
                processInfo.ArgumentList.Add(arg);
            }

            try
            {
                using var process = new Process { StartInfo = processInfo };

                process.Start();

                var stdoutTask = process.StandardOutput.ReadToEndAsync();
                var stderrTask = process.StandardError.ReadToEndAsync();

                await process.WaitForExitAsync(cancellationToken);

                return new CommandOutput
                {
                    Code = process.ExitCode,
                    Stdout = await stdoutTask,
                    Stderr = await stderrTask
                };
            }
            catch (OperationCanceledException)
            {
                throw new OperationCanceledException("The operation was aborted.");
            }
            catch (System.ComponentModel.Win32Exception)
            {
                throw new Exception($"zerobox binary not found at \"{_bin}\". Set ZEROBOX_BIN or install it.");
            }
        }

        public async Task<string> TextAsync(CommandOptions? options = null)
        {
            var result = await RunAsync(options);
            if (result.Code != 0)
            {
                throw new SandboxCommandException(result);
            }
            return result.Stdout;
        }

        public async Task<T?> JsonAsync<T>(CommandOptions? options = null)
        {
            var text = await TextAsync(options);
            return JsonSerializer.Deserialize<T>(text);
        }

        public async Task<CommandOutput> OutputAsync(CommandOptions? options = null)
        {
            return await RunAsync(options);
        }
    }
}
