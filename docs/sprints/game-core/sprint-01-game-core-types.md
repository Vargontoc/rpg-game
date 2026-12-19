# Sprint 01: game-core-types - game-core

Estado: aprobado

## Alcance

- Tareas: TASK-001 a TASK-017 (de `specs/game-core-types/tasks.md`).
- Dependencias internas: todas las declaradas en las tareas; TASK-017 depende de TASK-008, TASK-014 y TASK-016.
- Dependencias externas: Ninguna.

## Origen SDD

- Requirements: 2
- Design: 1
- Tasks: 2

## Enfoque técnico

Se creará un único módulo .NET sin referencias a Unity, al NPC AI ni a otros módulos. Como no existe solución, proyecto ni código C# aún, las rutas, namespace `GameCore` y tipos de este plan son propuestas. Se usarán tipos de valor inmutables para atributos y combinaciones; las entidades conservarán identidad por identificador y validarán el estado completo antes de sustituirlo. Toda entrada inválida se comunicará mediante una excepción de dominio común que exponga el nombre del dato inválido. El TargetFramework y el framework de pruebas se fijarán al crear TASK-001, tras comprobar la compatibilidad con Unity 6.7; no se presupone ninguno.

## Cambios por tarea

### TASK-001 Módulo game-core y validación común

- **Ficheros:** `src/game-core/GameCore.csproj` (nuevo), `tests/game-core-tests/GameCore.Tests.csproj` (nuevo), `src/game-core/Validation/DomainValidationException.cs` (nuevo), `src/game-core/Validation/Guard.cs` (nuevo), `tests/game-core-tests/Validation/GuardTests.cs` (nuevo).
- **Enfoque:** crear los proyectos y la solución o proyecto de prueba que los ejecute; decidir y documentar el TargetFramework compatible con Unity 6.7 antes de declararlo. `DomainValidationException` incluirá el dato inválido; `Guard` centralizará texto requerido, referencia obligatoria e intervalos, incluidos máximos abiertos. Sin `PackageReference` de Unity ni AI.
- **Pruebas automáticas:** el proyecto de pruebas (nuevo, framework por decidir) cubrirá nulo/vacío/espacios, texto válido, dato ausente, límites inclusivos, valores fuera de límite y máximo ausente. Comando propuesto tras crear los proyectos: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~GuardTests"`.
- **Prueba manual:** contrastar el TargetFramework elegido con Unity 6.7 (6000.7.1f1) y revisar `.csproj` para confirmar cero dependencias de Unity y AI.

### TASK-002 Conjunto de tipos elementales

- **Ficheros:** `src/game-core/Elements/ElementType.cs` (nuevo), `src/game-core/Elements/ElementTypeSet.cs` (nuevo), `tests/game-core-tests/Elements/ElementTypeSetTests.cs` (nuevo).
- **Enfoque:** definir `ElementType` y un `ElementTypeSet` inmutable con la instancia del juego que contiene Fuego, Agua, Planta, Hielo, Veneno y Caos; exponer pertenencia y especialidad sin que consumidores enumeren valores concretos.
- **Pruebas automáticas:** comprobar los seis tipos exactos, que solo Caos sea especial, rechazo lógico de un tipo ajeno y conjunto ampliado aislado. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~ElementTypeSetTests"`.
- **Prueba manual:** no aplica.

### TASK-003 Combinaciones de tipos elementales

- **Ficheros:** `src/game-core/Elements/ElementTypeCombination.cs` (nuevo), `tests/game-core-tests/Elements/ElementTypeCombinationTests.cs` (nuevo).
- **Enfoque:** representar una combinación inmutable comparable por contenido, normalizada para no depender del orden; validarla contra `ElementTypeSet` con uno o dos tipos distintos y Caos únicamente en solitario.
- **Pruebas automáticas:** cubrir combinaciones válidas de uno/dos tipos, vacío, tres, repetido, Caos combinado, ajeno y las comparaciones sin orden. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~ElementTypeCombinationTests"`.
- **Prueba manual:** no aplica.

### TASK-004 Atributos de combate

- **Ficheros:** `src/game-core/Combat/CombatAttributes.cs` (nuevo), `tests/game-core-tests/Combat/CombatAttributesTests.cs` (nuevo).
- **Enfoque:** usar un valor inmutable para vida actual/máxima, ataque, defensa y velocidad; concentrar sus límites en el tipo y requerir sustitución completa para cualquier cambio posterior.
- **Pruebas automáticas:** cubrir valores válidos, ausencia individual, máximos mínimos, vida fuera/dentro de rango, mínimos de ataque/defensa/velocidad, primer error y igualdad por contenido. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~CombatAttributesTests"`.
- **Prueba manual:** no aplica.

### TASK-005 Especie: identidad, nombre y categoría

- **Ficheros:** `src/game-core/Species/SpeciesCategory.cs` (nuevo), `src/game-core/Species/Species.cs` (nuevo), `tests/game-core-tests/Species/SpeciesTests.cs` (nuevo).
- **Enfoque:** introducir `Species` con identificador, nombre y `SpeciesCategory`; la igualdad de entidad se basará exclusivamente en el identificador. En este paso quedará disponible la forma de flora y se validarán datos comunes y categoría.
- **Pruebas automáticas:** cubrir flora válida, identificador/nombre inválidos, categoría ausente o ajena e igualdad/diferencia por identificador. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~SpeciesTests"`.
- **Prueba manual:** no aplica.

### TASK-006 Especie: datos según la categoría

- **Ficheros:** `src/game-core/Species/Species.cs` (modificar), `tests/game-core-tests/Species/SpeciesTests.cs` (modificar).
- **Enfoque:** completar `Species` para exigir `ElementTypeCombination` y valores base `CombatAttributes` para fauna, y prohibir ambos para flora; inyectar o recibir el conjunto de tipos como dependencia de creación para soportar conjuntos de prueba. La especie solo consultará el conjunto, sin nombrar tipos concretos.
- **Pruebas automáticas:** cubrir fauna válida (normal, doble y Caos), todas las combinaciones y atributos inválidos, flora vacía válida, datos sobrantes y conjunto ampliado. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~SpeciesTests"`.
- **Prueba manual:** revisar que `Species` no enumere tipos elementales concretos.

### TASK-007 Criatura: identidad, especie y atributos propios

- **Ficheros:** `src/game-core/Creatures/Creature.cs` (nuevo), `tests/game-core-tests/Creatures/CreatureTests.cs` (nuevo).
- **Enfoque:** crear `Creature` con identificador, especie exclusivamente de fauna y `CombatAttributes` propios; exponer los tipos desde la especie y ofrecer sustitución atómica de atributos tras validarla.
- **Pruebas automáticas:** cubrir creación válida, id inválido, flora/ausencia, igualdad por id, atributos independientes de la especie y de otras criaturas, sustitución rechazada sin mutación y consulta de tipos de especie no Caos. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~CreatureTests"`.
- **Prueba manual:** no aplica.

### TASK-008 Criatura: tipo concreto de Caos

- **Ficheros:** `src/game-core/Creatures/Creature.cs` (modificar), `tests/game-core-tests/Creatures/CreatureTests.cs` (modificar).
- **Enfoque:** añadir tipo concreto opcional, fijado en construcción: obligatorio y no especial para especies de Caos, ausente para cualquier otra; no exponer operación para modificarlo.
- **Pruebas automáticas:** cubrir Caos con tipos concretos válidos, ausencia/Caos/ajeno, independencia entre criaturas, prohibición en no-Caos y conservación al sustituir atributos. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~CreatureTests"`.
- **Prueba manual:** revisar que la API no ofrezca mutación del tipo concreto ni enumere tipos concretos.

### TASK-009 Pista

- **Ficheros:** `src/game-core/Clues/Clue.cs` (nuevo), `tests/game-core-tests/Clues/ClueTests.cs` (nuevo).
- **Enfoque:** definir `Clue` con identificador y `Species` obligatoria, de cualquiera de sus categorías; igualdad por identificador.
- **Pruebas automáticas:** cubrir fauna/flora, especie ausente, id inválido e igualdad por identificador. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~ClueTests"`.
- **Prueba manual:** no aplica.

### TASK-010 Conocimiento: nivel y porcentaje de estudio

- **Ficheros:** `src/game-core/Knowledge/KnowledgeLevel.cs` (nuevo), `src/game-core/Knowledge/Knowledge.cs` (nuevo), `tests/game-core-tests/Knowledge/KnowledgeTests.cs` (nuevo).
- **Enfoque:** modelar los cuatro niveles ordenados y `Knowledge` de una especie; validar nivel y porcentaje como transición atómica y mantener el registro de pistas fuera de esta operación.
- **Pruebas automáticas:** cubrir orden, fauna/flora, nivel ajeno, porcentajes 0/55/100, límites/ausencia, incompatibilidad fuera de en estudio y sustitución rechazada sin cambio. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~KnowledgeTests"`.
- **Prueba manual:** no aplica.

### TASK-011 Conocimiento: registro de pistas encontradas

- **Ficheros:** `src/game-core/Knowledge/Knowledge.cs` (modificar), `tests/game-core-tests/Knowledge/KnowledgeTests.cs` (modificar).
- **Enfoque:** mantener pistas por identidad en una colección sin duplicados; la inserción repetida será idempotente y se rechazará una pista de otra especie sin afectar al estado.
- **Pruebas automáticas:** cubrir dos pistas, conservación de nivel/porcentaje, repetición sin efecto y especie distinta sin cambios. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~KnowledgeTests"`.
- **Prueba manual:** no aplica.

### TASK-012 Atributos del jugador

- **Ficheros:** `src/game-core/Players/PlayerAttributes.cs` (nuevo), `tests/game-core-tests/Players/PlayerAttributesTests.cs` (nuevo).
- **Enfoque:** crear valor inmutable para ocho atributos y sus límites: máximos positivos, valores actuales en rango, hambre/sed/cansancio 0..100 y fuerza no negativa.
- **Pruebas automáticas:** cubrir valores válidos, ausencia individual, máximos, actuales, necesidades, fuerza y igualdad por contenido. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~PlayerAttributesTests"`.
- **Prueba manual:** no aplica.

### TASK-013 Jugador: identidad y atributos

- **Ficheros:** `src/game-core/Players/Player.cs` (nuevo), `tests/game-core-tests/Players/PlayerTests.cs` (nuevo).
- **Enfoque:** introducir `Player` con id y `PlayerAttributes` obligatorios, identidad por id y sustitución atómica de atributos ya validados.
- **Pruebas automáticas:** cubrir creación, id/atributos ausentes, igualdad por id y actualización válida/rechazada sin estado parcial. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~PlayerTests"`.
- **Prueba manual:** no aplica.

### TASK-014 Jugador: conocimientos por especie

- **Ficheros:** `src/game-core/Players/Player.cs` (modificar), `tests/game-core-tests/Players/PlayerTests.cs` (modificar).
- **Enfoque:** añadir almacenamiento indexado por especie, admitir uno solo y exponer consulta que devuelva conocimiento efímero desconocido y sin pistas cuando no exista, sin registrar efecto lateral.
- **Pruebas automáticas:** cubrir dos especies, duplicado rechazado y conservado, consulta registrada, consulta ausente sin inserción y alta posterior. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~PlayerTests"`.
- **Prueba manual:** no aplica.

### TASK-015 Vínculo

- **Ficheros:** `src/game-core/Bonds/DomesticationState.cs` (nuevo), `src/game-core/Bonds/Bond.cs` (nuevo), `tests/game-core-tests/Bonds/BondTests.cs` (nuevo).
- **Enfoque:** crear `Bond` entre un `Player` y una `Creature`, con valor 0..100 y estado `DomesticationState`; ofrecer cambios separados y atómicos sin derivar el estado del valor.
- **Pruebas automáticas:** cubrir creación, jugador/criatura ausentes, límites de valor, estados válidos/inválidos, combinaciones independientes y cambio inválido sin mutación. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~BondTests"`.
- **Prueba manual:** no aplica.

### TASK-016 Jugador: vínculos por criatura

- **Ficheros:** `src/game-core/Players/Player.cs` (modificar), `tests/game-core-tests/Players/PlayerTests.cs` (modificar).
- **Enfoque:** mantener vínculos indexados por criatura, aceptar solo los que identifican al propio jugador y rechazar duplicados conservando el existente.
- **Pruebas automáticas:** cubrir jugador nuevo, dos criaturas, duplicado, vínculo de otro jugador y cambios aislados entre criaturas de la misma especie. Comando: `dotnet test tests/game-core-tests/GameCore.Tests.csproj --filter "FullyQualifiedName~PlayerTests"`.
- **Prueba manual:** no aplica.

### TASK-017 Independencia del módulo completo

- **Ficheros:** `src/game-core/GameCore.csproj` (modificar, solo si hace falta eliminar una dependencia), `tests/game-core-tests/GameCore.Tests.csproj` (modificar, solo si hace falta), `docs/sprints/game-core/sprint-01-game-core-types.md` (modificar, solo sección Validación por encargo del desarrollador).
- **Enfoque:** revisar referencias de proyectos y ejecutar las pruebas de TASK-001 a TASK-016 en una instalación que no contenga el motor ni AI; no añadir abstracciones ni dependencias para esta comprobación.
- **Pruebas automáticas:** inspeccionar `PackageReference`/`ProjectReference` y ejecutar `dotnet test tests/game-core-tests/GameCore.Tests.csproj`; resultado esperado: cero dependencias prohibidas, ninguna prueba omitida y todas correctas.
- **Prueba manual:** recorrer REQ-001 a REQ-043 y enlazar cada criterio con su prueba, excepto las revisiones manuales ya descritas.

## Orden de implementación

1. TASK-001 (habilitada por: sin dependencias; debe fijar proyectos, TargetFramework y pruebas).
2. TASK-002, TASK-004, TASK-005 y TASK-012 (habilitadas por: TASK-001 entregada).
3. TASK-003 (habilitada por: TASK-002 entregada).
4. TASK-006 (habilitada por: TASK-003, TASK-004 y TASK-005 entregadas).
5. TASK-007, TASK-009 y TASK-010 (habilitadas por: TASK-006 entregada).
6. TASK-008 (habilitada por: TASK-007 entregada).
7. TASK-011 (habilitada por: TASK-009 y TASK-010 entregadas).
8. TASK-013 (habilitada por: TASK-012 entregada).
9. TASK-014 (habilitada por: TASK-011 y TASK-013 entregadas).
10. TASK-015 (habilitada por: TASK-007 y TASK-013 entregadas).
11. TASK-016 (habilitada por: TASK-015 entregada).
12. TASK-017 (habilitada por: TASK-008, TASK-014 y TASK-016 entregadas).

## Riesgos y dudas técnicas

- El TargetFramework, la solución y el framework de pruebas no existen aún; TASK-001 debe elegirlos solo tras la comprobación de compatibilidad con Unity 6.7.
- Las rutas y namespace son propuestas de este sprint porque el repositorio no contiene código base. El desarrollador deberá registrar las rutas reales de componentes nuevos en `tasks.md` al implementarlos.
- `Knowledge` y `Bond` son objetos asociados a un jugador, pero el diseño no exige identidad propia; el plan los mantiene como objetos de dominio no identificados, controlados por `Player`.

## Validación

- Suite del módulo: correcta (origen: confirmación del usuario "success"; alcance: `dotnet test tests/game-core-tests/GameCore.Tests.csproj` con el código de TASK-001 a TASK-016)
- Integración: pendiente
- Validación manual: pendiente
