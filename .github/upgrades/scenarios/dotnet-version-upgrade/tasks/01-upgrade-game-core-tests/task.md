# 01-upgrade-game-core-tests: Upgrade the GameCore test project to .NET 10

Update `tests\game-core-tests\GameCore.Tests.csproj` to target `net10.0` and verify that the installed SDK, project restore, build, and existing test execution support the new target. The assessment identifies this as a low-difficulty SDK-style project with one dependency and no API compatibility issues. Keep the change scoped to the confirmed test-project framework migration; the assessed package warning for the deprecated `xunit` meta-package does not require package expansion unless it blocks the upgrade.

Preserve the project reference to `src\game-core\GameCore.csproj` and retain that library at `netstandard2.1` with `LangVersion` 9.0, so the test host gains .NET 10 support without changing the Unity 6.7-compatible production-library target.

**Done when**: `GameCore.Tests.csproj` targets `net10.0`; `GameCore.csproj` remains `netstandard2.1` with `LangVersion` 9.0; dependencies restore successfully; the full solution builds with no errors; and the existing GameCore test suite passes.

## Research findings

- Confirmed `tests\game-core-tests\GameCore.Tests.csproj` is SDK-style and currently has the singular `<TargetFramework>net9.0</TargetFramework>` property defined directly in the project file. No `Directory.Build.props` or other local target/language override exists.
- The test project directly references `Microsoft.NET.Test.Sdk` 17.12.0, `xunit` 2.9.2, and `xunit.runner.visualstudio` 2.8.2, and has one project reference to `src\game-core\GameCore.csproj`. The assessment reports the first and third packages as compatible with .NET 10.
- Assessment query confirms two findings: mandatory `Project.0002` (retarget net9.0 to net10.0) and optional `NuGet.0005` (the `xunit` 2.9.2 meta-package is deprecated). There are no API compatibility issues. The optional package warning is not expanded because it does not block the requested framework migration.
- Confirmed `src\game-core\GameCore.csproj` currently targets `netstandard2.1` with `LangVersion` 9.0. This file is preserved because the test project references its .NET Standard library and it must remain compatible with Unity 6.7.
- No `// STUB:` markers were found in either affected project, and no package replacement/removal is in scope.
- .NET SDK 10.0.405 is installed and validation reports a compatible SDK for `net10.0`; `dotnet build` is the correct tool for these SDK-style, modern .NET projects.
- The repository contains no `.sln` or `.slnx`. The full project graph consists of the GameCore test project plus its GameCore production dependency, so final restore/build will validate that graph; a temporary external solution will be used for an equivalent whole-graph solution build if needed, without adding repository artifacts.
- Decomposition assessment is atomic: one property replacement in one test project, no independent concerns or validation gate, and only one test project. The evaluated common and test breakdown hints do not require a split.

## Behavioral API review

No behavioral API notices were reported by the assessment for either project (zero binary, source-incompatible, or behavioral API issues). Existing GameCore tests are the applicable regression check; no focused user-only check remains.
