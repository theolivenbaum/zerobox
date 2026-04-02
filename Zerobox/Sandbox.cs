using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Zerobox
{
    public class Sandbox : IDisposable, IAsyncDisposable
    {
        public SandboxOptions Options { get; }
        private readonly string _bin;
        private readonly string[] _flags;

        private Sandbox(SandboxOptions options, string bin)
        {
            Options = options;
            _bin = bin;
            _flags = FlagsBuilder.BuildFlags(options);
        }

        public static Sandbox Create(SandboxOptions? options = null)
        {
            options ??= new SandboxOptions();
            var bin = BinaryResolver.VerifyBinary();
            return new Sandbox(options, bin);
        }

        /// <summary>
        /// Execute a shell command via FormattableString (similar to JS tagged template literal).
        /// Example: sandbox.Sh($"echo {variable}");
        /// </summary>
        public ShellCommand Sh(FormattableString command)
        {
            // By interpolating here, we get the exact string. We don't try to sanitize it,
            // as this matches the TS behavior (which just concats).
            var cmdString = command.ToString();
            return new ShellCommand(_bin, _flags, "sh", new[] { "-c", cmdString });
        }

        /// <summary>
        /// Execute a shell command directly.
        /// Example: sandbox.Sh("echo hello");
        /// </summary>
        public ShellCommand Sh(string command)
        {
            return new ShellCommand(_bin, _flags, "sh", new[] { "-c", command });
        }

        /// <summary>
        /// Execute inline JavaScript via Node.js.
        /// </summary>
        public ShellCommand Js(FormattableString code)
        {
            return new ShellCommand(_bin, _flags, "node", new[] { "-e", code.ToString() });
        }

        /// <summary>
        /// Execute inline JavaScript via Node.js.
        /// </summary>
        public ShellCommand Js(string code)
        {
            return new ShellCommand(_bin, _flags, "node", new[] { "-e", code });
        }

        /// <summary>
        /// Execute a command with explicit arguments.
        /// </summary>
        public ShellCommand Exec(string cmd, string[]? args = null)
        {
            return new ShellCommand(_bin, _flags, cmd, args ?? Array.Empty<string>());
        }

        public void Dispose()
        {
            // No-op. Each command is a fresh process.
        }

        public ValueTask DisposeAsync()
        {
            return default;
        }
    }
}
