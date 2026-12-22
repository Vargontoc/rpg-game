# Mapa de arquitectura

Actualizado: <!-- Fecha de actualización -->

<!-- Para agentes. Una línea por elemento, siempre el mismo patrón. Si no cabe en una línea, no es imprescindible. El código manda sobre este fichero. -->

## Módulos

### core

- game-core | src/game-core/ | Tipos de dominio del juego y validación de sus datos | -
- validacion | src/game-core/Validation/ | Rechazo común del dominio y validaciones de texto, presencia e intervalo | -
- tipos-elementales | src/game-core/Elements/ | Conjunto de tipos elementales y combinaciones válidas de uno o dos | validacion
- atributos-combate | src/game-core/Combat/ | Grupo de vida, ataque, defensa y velocidad con sus límites | validacion
- especie | src/game-core/SpeciesModel/ | Especies de fauna o flora con reglas según su categoría | validacion, tipos-elementales, atributos-combate
- criatura | src/game-core/Creatures/ | Individuo de fauna con atributos propios y tipo concreto si especial | validacion, especie, tipos-elementales, atributos-combate
- pista | src/game-core/Clues/ | Pista identificable asociada a una especie de fauna o flora | validacion, especie
- conocimiento | src/game-core/KnowledgeModel/ | Nivel, porcentaje de estudio y registro de pistas por especie | validacion, especie, pista
- atributos-jugador | src/game-core/Players/PlayerAttributes.cs | Ocho atributos del jugador con límites y sustitución completa | validacion
- vinculo | src/game-core/Bonds/ | Relación jugador-criatura con valor y estado de domesticación | validacion, jugador, criatura
- jugador | src/game-core/Players/Player.cs | Jugador con atributos, conocimientos por especie y vínculos por criatura | validacion, atributos-jugador, conocimiento, vinculo, especie, criatura

### bridge

### ai

### dev

### unity
<!-- id | ruta | responsabilidad (máx. 12 palabras) | depende de (ids separados por coma, o -) -->

## Contratos

<!-- protocolo | ruta del contrato | origen -> destino -->

## Convenciones

<!-- clave: valor. Solo lo que condiciona un diseño nuevo. -->
- dependencias-game-core: no depende del motor de render ni del NPC AI
- validacion-dominio: cada tipo valida sus datos al crearse y al cambiar
