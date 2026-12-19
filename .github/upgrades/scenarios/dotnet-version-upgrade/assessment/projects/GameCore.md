# src\game-core\GameCore.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** netstandard2.1✅
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 1
- **Number of Files**: 17
- **Lines of Code**: 804
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

## Related Projects

**Depended on by (1)** — projects that reference this one:

- [D:\Workspace\rpg-game-ai\tests\game-core-tests\GameCore.Tests.csproj](../projects/GameCore.Tests.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P2["<b>📦&nbsp;GameCore.Tests.csproj</b><br/><small>net9.0</small>"]
        click P2 "../projects/GameCore.Tests.md"
    end
    subgraph current["GameCore.csproj"]
        MAIN["<b>📦&nbsp;GameCore.csproj</b><br/><small>netstandard2.1</small>"]
        click MAIN "../projects/GameCore.md"
    end
    P2 --> MAIN

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 750 |  |
| ***Total APIs Analyzed*** | ***750*** |  |

