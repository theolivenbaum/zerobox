using System.Collections.Generic;
using System.Linq;

namespace Zerobox
{
    public static class FlagsBuilder
    {
        public static string[] BuildFlags(SandboxOptions options)
        {
            var flags = new List<string>();
            var secretHosts = new List<string>();

            if (options.Secrets != null)
            {
                foreach (var secret in options.Secrets)
                {
                    flags.Add("--secret");
                    flags.Add($"{secret.Key}={secret.Value.Value}");
                    if (secret.Value.Hosts != null && secret.Value.Hosts.Any())
                    {
                        flags.Add("--secret-host");
                        flags.Add($"{secret.Key}={string.Join(",", secret.Value.Hosts)}");
                        secretHosts.AddRange(secret.Value.Hosts);
                    }
                }
            }

            if (options.StrictSandbox == true)
            {
                flags.Add("--strict-sandbox");
            }

            if (options.Debug == true)
            {
                flags.Add("--debug");
            }

            if (options.AllowAll == true)
            {
                flags.Add("--allow-all");
            }
            else if (options.NoSandbox == true)
            {
                flags.Add("--no-sandbox");
            }
            else
            {
                if (options.AllowRead != null && options.AllowRead.Any())
                {
                    flags.Add($"--allow-read={string.Join(",", options.AllowRead)}");
                }
                if (options.DenyRead != null && options.DenyRead.Any())
                {
                    flags.Add($"--deny-read={string.Join(",", options.DenyRead)}");
                }
                if (options.AllowWrite != null && options.AllowWrite.Any())
                {
                    flags.Add($"--allow-write={string.Join(",", options.AllowWrite)}");
                }
                if (options.DenyWrite != null && options.DenyWrite.Any())
                {
                    flags.Add($"--deny-write={string.Join(",", options.DenyWrite)}");
                }

                object effectiveAllowNet = options.AllowNet;
                if (secretHosts.Count > 0)
                {
                    if (effectiveAllowNet is bool b && b)
                    {
                        // Already allowing all network.
                    }
                    else if (effectiveAllowNet is IEnumerable<string> hosts)
                    {
                        effectiveAllowNet = hosts.Concat(secretHosts).ToList();
                    }
                }

                if (effectiveAllowNet is bool allowNetBool && allowNetBool)
                {
                    flags.Add("--allow-net");
                }
                else if (effectiveAllowNet is IEnumerable<string> allowNetHosts && allowNetHosts.Any())
                {
                    flags.Add($"--allow-net={string.Join(",", allowNetHosts)}");
                }

                if (options.DenyNet != null && options.DenyNet.Any())
                {
                    flags.Add($"--deny-net={string.Join(",", options.DenyNet)}");
                }
            }

            if (options.AllowEnv is bool allowEnvBool && allowEnvBool)
            {
                flags.Add("--allow-env");
            }
            else if (options.AllowEnv is IEnumerable<string> allowEnvKeys && allowEnvKeys.Any())
            {
                flags.Add($"--allow-env={string.Join(",", allowEnvKeys)}");
            }

            if (options.DenyEnv != null && options.DenyEnv.Any())
            {
                flags.Add($"--deny-env={string.Join(",", options.DenyEnv)}");
            }

            if (options.Env != null)
            {
                foreach (var env in options.Env)
                {
                    flags.Add("--env");
                    flags.Add($"{env.Key}={env.Value}");
                }
            }

            if (!string.IsNullOrEmpty(options.Cwd))
            {
                flags.Add("-C");
                flags.Add(options.Cwd);
            }

            return flags.ToArray();
        }
    }
}
