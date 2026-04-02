using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Zerobox
{
    public class SandboxOptions
    {
        public IEnumerable<string>? AllowRead { get; set; }
        public IEnumerable<string>? DenyRead { get; set; }
        public IEnumerable<string>? AllowWrite { get; set; }
        public IEnumerable<string>? DenyWrite { get; set; }

        /// <summary>
        /// True to allow all network access, or a list of specific domains.
        /// </summary>
        public object? AllowNet { get; set; }

        public IEnumerable<string>? DenyNet { get; set; }
        public bool? AllowAll { get; set; }
        public string? Cwd { get; set; }
        public bool? NoSandbox { get; set; }
        public bool? StrictSandbox { get; set; }
        public bool? Debug { get; set; }
        public IDictionary<string, string>? Env { get; set; }

        /// <summary>
        /// True to inherit all parent env vars, or a list of specific keys.
        /// </summary>
        public object? AllowEnv { get; set; }

        public IEnumerable<string>? DenyEnv { get; set; }

        public IDictionary<string, SecretConfig>? Secrets { get; set; }
    }

    public class SecretConfig
    {
        public string Value { get; set; } = string.Empty;
        public IEnumerable<string> Hosts { get; set; } = new List<string>();
    }

    public class CommandOutput
    {
        public int Code { get; set; }
        public string Stdout { get; set; } = string.Empty;
        public string Stderr { get; set; } = string.Empty;
    }

    public class CommandOptions
    {
        // Cancellation token is the C# equivalent for AbortSignal
        public System.Threading.CancellationToken CancellationToken { get; set; } = System.Threading.CancellationToken.None;
    }
}
