# ArchLinter — Architectural Roslyn Code Analyzer for .NET

An enterprise-grade static code analyzer built on the **Roslyn API** (`Microsoft.CodeAnalysis`) targeting `.NET Standard 2.0`. It acts as a real-time compilation guard by enforcing architecture-level code rules directly inside MSBuild and IDE workflows.

## Key Features

- **Roslyn Symbol Analysis**: Intercepts compiler symbol declarations to inspect methods in real time.
- **Architectural Rules (`ARCH001`)**: Enforces async method naming conventions across codebases (flags `Task`/`ValueTask` returns lacking the `Async` suffix).
- **Zero-Dependency Consumer Model**: Configured as an MSBuild analyzer NuGet package (`analyzers/dotnet/cs`) that runs during standard `dotnet build` without requiring runtime dependencies.
- **Integrated Test Suite**: Validates compiler diagnostics using the `Microsoft.CodeAnalysis.CSharp.Analyzer.Testing` framework.

## Tech Stack

- **Target Framework**: `.NET Standard 2.0` (Analyzer) / `.NET 8.0` (Tests)
- **Compiler SDK**: `Microsoft.CodeAnalysis.CSharp` (4.8.0)
- **Test Harness**: xUnit & Microsoft Roslyn Testing Framework

## Getting Started

### Prerequisites
- .NET 8 SDK

### Build & Run Tests
```bash
dotnet build
dotnet test
