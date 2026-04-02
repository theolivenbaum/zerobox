# TODO

- **Setup .NET 10 Project:**
  - Create a new .NET 10 solution named `Zerobox`.
  - Create `Zerobox.Core` class library targeting `net10.0`.
  - Create `Zerobox.Tests` MSTest or xUnit project targeting `net10.0`.

- **Models:**
  - Map `.reference/packages/zerobox/src/types.ts` into C# POCOs (e.g., `SandboxOptions`, `Secret`).

- **Flags Builder:**
  - Replicate `.reference/packages/zerobox/src/flags.ts` logic in C# to correctly translate `SandboxOptions` into a string list of CLI arguments for `zerobox`.

- **Binary Resolution:**
  - Replicate `.reference/packages/zerobox/src/binary.ts`.
  - Look for `ZEROBOX_BIN` environment variable.
  - Check `$PATH` as a fallback.
  - Perform validation on creation to ensure the binary is reachable (`zerobox --help`).

- **Command Execution:**
  - Replicate `.reference/packages/zerobox/src/command.ts`.
  - Create a wrapper that invokes `System.Diagnostics.Process`.
  - Expose asynchronous methods to get standard output as a string or parsed JSON, and capture raw output (code, stdout, stderr).
  - Handle `SandboxCommandException` when exit code is non-zero.

- **Sandbox API:**
  - Replicate `.reference/packages/zerobox/src/sandbox.ts`.
  - Create a factory `Sandbox.Create(...)`.
  - Expose methods `ShAsync`, `JsAsync`, `ExecAsync`.

- **Platform specific tests:**
  - Add simple unit tests covering flag generation.
  - Add end-to-end execution tests using basic Linux/macOS/Windows commands (e.g. `echo hello`). Use `#if` or xUnit traits to run only on matching OS if necessary, though ideally cross-platform tests check the current OS.
