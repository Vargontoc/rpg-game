# Equipo

<!-- Para agentes. Una línea por módulo, siempre el mismo patrón. -->
<!-- modulo | id del mapa (o -) | rutas de código separadas por espacio -->
<!-- Los especialistas se llaman <rol>-<modulo> (roles: analista, desarrollador, documentador). -->
<!-- Ejemplo: - core | CORE | framework/core -->

## Módulos

- game-core | core | src/game-core/* tests/game-core-tests/*
- bridge-game | bridge | src/bridge-game/* tests/bridge-game-tests/*
- ai-agent-game | ai | src/ai-agent-game/* tests/ai-agent-game-tests/*
- dev-kit-game | dev | src/dev-kit/* tests/dev-kit-tests/*
- unity-integration | unity | integrations/game/*

## Opciones

<!-- Valores por defecto entre paréntesis. Una opción desconocida se notifica, no se interpreta. -->
<!-- sprints: si | no (si) -->
<!-- git-policy: balanced | strict (balanced) -->
<!-- contract-strategy: implementation-first | contract-first (implementation-first) -->
<!-- readme-owner: <modulo>; obligatorio para actualizar el README -->

- sprints: si
- git-policy: balanced
- contract-strategy: implementation-first
- readme-owner: game-core
