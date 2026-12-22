# Projects Relationship Graph

[← Back to the assessment index](../assessment.md)

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;GameCore.csproj</b><br/><small>netstandard2.1</small>"]
    P2["<b>📦&nbsp;GameCore.Tests.csproj</b><br/><small>net9.0</small>"]
    P2 --> P1
    click P1 "projects/GameCore.md"
    click P2 "projects/GameCore.Tests.md"

```

