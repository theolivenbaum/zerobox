# Zerobox C# Library

This is a C# library targeting .NET 10 that provides a wrapper around the `zerobox` CLI, matching the API of the original Node.js/TypeScript library.

## Goals

- Provide a fluent, simple API for C# developers to sandbox execution of commands.
- Target .NET 10.
- Support Windows, Linux, and macOS.
- Ensure feature parity with the original TypeScript library.

## Sandboxing Details

The library relies on the `zerobox` CLI, which implements the actual sandboxing mechanisms for each OS:
- **macOS:** Uses `sandbox-exec` (Seatbelt).
- **Linux:** Uses Bubblewrap (`bwrap`) + Seccomp + Namespaces.
- **Windows:** Currently uses Restricted Tokens, ACLs, and Windows Firewall (planned in upstream `zerobox`).

This library wraps the CLI arguments cleanly so developers don't have to construct arguments manually.

## Build and Test

- Run `dotnet build` to compile the library.
- Run `dotnet test` to execute platform-specific tests (ensuring `zerobox` is installed or available in the PATH or `ZEROBOX_BIN`).
