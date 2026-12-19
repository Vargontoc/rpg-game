# .NET Version Upgrade

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: .NET 10 (`net10.0`)
- **Project Scope**: Upgrade `tests\game-core-tests\GameCore.Tests.csproj`; retain `src\game-core\GameCore.csproj` at `netstandard2.1` for Unity 6.7 compatibility.

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

## Source Control
- **Source Branch**: feature/core-game
- **Working Branch**: upgrade-dotnet-10
- **Commit Strategy**: Single Commit at End
- **Branch Sync**: Manual

## Strategy
**Selected**: All-at-Once
**Rationale**: The confirmed scope is a single SDK-style test project with low migration difficulty, no API compatibility issues, and a straightforward dependency on the intentionally retained netstandard2.1 library.

### Execution Constraints
- Perform the .NET 10 test-project upgrade as one atomic operation.
- Verify the required SDK and project compatibility before changing the target framework.
- Preserve `src\game-core\GameCore.csproj` at `netstandard2.1` and `LangVersion` 9.0 for Unity 6.7.
- Complete the operation with dependency restore, a whole-solution build, and the existing automated test suite.
- Do not broaden the upgrade to packages or source-code modernization unless required to build or test on .NET 10.
