using System;

namespace Zerobox
{
    public class SandboxCommandException : Exception
    {
        public int Code { get; }
        public string Stdout { get; }
        public string Stderr { get; }

        public SandboxCommandException(CommandOutput output)
            : base(GetMessage(output))
        {
            Code = output.Code;
            Stdout = output.Stdout;
            Stderr = output.Stderr;
        }

        private static string GetMessage(CommandOutput output)
        {
            var stderr = output.Stderr.Trim();
            if (!string.IsNullOrEmpty(stderr)) return stderr;

            var stdout = output.Stdout.Trim();
            if (!string.IsNullOrEmpty(stdout)) return stdout;

            return $"command exited with code {output.Code}";
        }
    }
}
