# Transformation Plan: MultiTarget.Demo

- **Solution Path**: 481d0966-e2e6-4b82-914e-5325ac5a8ff3_extracted/sourceCode/MultiTarget.Demo.sln
- **Created**: 2025-01-27T12:00:00Z
- **Default Target Framework**: net10.0

## Projects

### 1. MultiTarget.Demo

- **Path**: 481d0966-e2e6-4b82-914e-5325ac5a8ff3_extracted/sourceCode/MultiTarget.Demo.csproj
- **Current Framework**: net48;netstandard2.0
- **Target Framework**: net10.0

#### Migration Overview

- **Complexity**: low
- **Summary**: Migration of MultiTarget.Demo from unknown framework. 1 NuGet reference(s) to review.
- **Estimated Changes**: 1
- **Blocking Issues**:
  - None
- **Notes**: No special concerns identified.

#### Work Items

- Set target framework: net10.0

#### NuGet Packages

| Package | Current Version | Recommended Version | Compatible |
|---------|----------------|--------------------:|:----------:|
| System.Net.Http | 4.3.4 | 4.3.4 | yes |

#### Migration Notes

- This is already an SDK-style project, so no structural conversion is needed — only the target framework and conditional references require updating.
- The primary strategy is to retarget from `net48;netstandard2.0` to `net8.0` (single-target) unless downstream consumers still need .NET Standard 2.0 compatibility, in which case use `net8.0;netstandard2.0`.
- Remove the entire `.NETFramework`-conditional ItemGroup (`System.Net.Http`, `System.Security`, `System.Web` framework references) — these are not applicable on .NET 8.
- The `System.Net.Http` NuGet package (4.3.4) is unnecessary on .NET 8; `HttpClient` ships in the runtime. Remove the package reference.
- **Watch out for `System.Web` usage**: any code referencing `HttpContext`, `HttpRuntime`, or `HttpServerUtility` must be refactored. Check for `#if` directives that gate these calls and remove the .NET Framework branches.
- `System.Security` usages should compile cleanly on .NET 8 in most cases, but verify that no deprecated crypto APIs (e.g., `RijndaelManaged`) are in use — replace with `Aes.Create()` if so.
- After retargeting, clean up any remaining `#if NETFRAMEWORK` / `#if NETSTANDARD` conditional compilation blocks that are now dead code.
- Update `LangVersion` to `latest` and consider enabling `ImplicitUsings`.

#### Dependencies

- None

#### Migration Risks

- None
