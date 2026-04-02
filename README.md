# Zerobox for .NET

<div align="center">
  <h1>🫙 Zerobox</h1>
  <p><strong>Sandbox any command with file, network, and credential controls.</strong></p>
</div>

Lightweight, cross-platform process sandboxing using the `zerobox` CLI, now available for .NET 10.

- **Deny by default:** Writes, network, and environment variables are blocked unless you allow them
- **Credential injection:** Pass API keys that the process never sees
- **File access control:** Allow or deny reads and writes to specific paths
- **Network filtering:** Allow or deny outbound traffic by domain
- **Clean environment:** Only essential env vars are inherited by default
- **Cross-platform:** macOS, Linux, and Windows (.NET 10)

## Install

First, ensure you have the `zerobox` CLI installed on your system.
```bash
# macOS/Linux
curl -fsSL https://raw.githubusercontent.com/afshinm/zerobox/main/install.sh | bash
```

Then add the NuGet package:
```bash
dotnet add package Zerobox
```

## Quick Start

```csharp
using Zerobox;

var options = new SandboxOptions
{
    AllowWrite = new[] { "/tmp" },
    AllowNet = new[] { "api.openai.com" },
    Secrets = new Dictionary<string, SecretOptions>
    {
        ["OPENAI_API_KEY"] = new SecretOptions
        {
            Value = Environment.GetEnvironmentVariable("OPENAI_API_KEY"),
            Hosts = new[] { "api.openai.com" }
        }
    }
};

using var sandbox = Sandbox.Create(options);

var result = await sandbox.ExecAsync("python3", new[] { "/tmp/task.py" });
Console.WriteLine(result.Stdout);
```

For more details on flags and usage, refer to the original [Zerobox documentation](https://github.com/afshinm/zerobox).
