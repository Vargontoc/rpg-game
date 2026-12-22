# .NET Version Upgrade Plan

## Overview

**Target**: Upgrade `tests\game-core-tests\GameCore.Tests.csproj` from .NET 9 to .NET 10 (`net10.0`)
**Scope**: One SDK-style test project with a single project reference; `src\game-core\GameCore.csproj` remains on `netstandard2.1` with C# 9.0 for Unity 6.7 compatibility

### Selected Strategy
**All-At-Once** — All projects in the confirmed upgrade scope are upgraded simultaneously in a single operation.
**Rationale**: The scoped upgrade affects one low-difficulty project, has no API compatibility findings, and does not require dependency-layer phasing.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | The single-project scope is a straightforward TFM migration with a clear dependency boundary. |

## Tasks

### 01-upgrade-game-core-tests: Upgrade the GameCore test project to .NET 10

Update `tests\game-core-tests\GameCore.Tests.csproj` to target `net10.0` and verify that the installed SDK, project restore, build, and existing test execution support the new target. The assessment identifies this as a low-difficulty SDK-style project with one dependency and no API compatibility issues. Keep the change scoped to the confirmed test-project framework migration; the assessed package warning for the deprecated `xunit` meta-package does not require package expansion unless it blocks the upgrade.

Preserve the project reference to `src\game-core\GameCore.csproj` and retain that library at `netstandard2.1` with `LangVersion` 9.0, so the test host gains .NET 10 support without changing the Unity 6.7-compatible production-library target.

**Done when**: `GameCore.Tests.csproj` targets `net10.0`; `GameCore.csproj` remains `netstandard2.1` with `LangVersion` 9.0; dependencies restore successfully; the full solution builds with no errors; and the existing GameCore test suite passes.
