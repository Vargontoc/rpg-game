# Producto: Exo AI

## Visión

- Para quién: jugadores de RPG/supervivencia y colección de criaturas (estilo Pokémon) en un solo jugador, a quienes gusta explorar e investigar el entorno.
- Problema que resuelve: domesticar criaturas suele resolverse con objetos de captura y no premia investigar el mundo; pocos juegos tienen un NPC con autonomía real que aprenda del jugador.
- Propuesta de valor (1 o 2 frases): RPG 3D de mundo abierto donde se domestican criaturas mediante vínculos aprendidos investigando fauna y flora (sin dispositivos de captura): unas sirven para combatir y otras para automatización de tareas. Un NPC especial (un replicador de una civilización extinta, LLM entrenado) vive en el mundo, actúa de forma autónoma y aprende de lo que observa del jugador; el juego se puede jugar sin él.
- Restricciones (legales, presupuesto, plataforma): escritorio como plataforma principal; con el NPC LLM local el mínimo es RTX 4070 SUPER; sin NPC el objetivo es hardware mucho más bajo para llegar a web y Steam Deck (viabilidad real por confirmar); un solo jugador; el core debe ser jugable sin el NPC AI (parte ai-agent).

## Funcionalidades

| ID | Funcionalidad | Valor | Prioridad | Estado | Notas | Especificacion SDD |
|---|---|---|---|---|---|---|
| FUN-001 | Exploración de mundo abierto e investigación de fauna y flora | premia investigar y explorar | imprescindible | acordada | Estudio/observación con pistas (estilo Monster Hunter World), no inmediato como una Pokédex | |
| FUN-002 | Domesticación por vínculos, sin dispositivos de captura | identidad del juego | imprescindible | acordada | Se aprende a domesticar investigando | |
| FUN-003 | Criaturas para combate | | imprescindible | acordada | Combate por turnos, diseñado para sentirse divertido; el NPC AI también puede combatir (por turnos la latencia no molesta) | |
| FUN-004 | Criaturas para automatización de tareas | | imprescindible | acordada | Arranca mínimo y se amplía según se implemente | |
| FUN-005 | Construcción y gestión de recursos | | imprescindible | acordada | Base de producción mínima al inicio; "survival" y el resto se escalan después | |
| FUN-006 | NPC especial (LLM entrenado) autónomo que aprende observando al jugador | diferenciador | imprescindible | acordada | Parte ai-agent; vive en el mundo; replicador de una civilización extinta | |
| FUN-007 | Jugar sin NPC AI | | imprescindible | acordada | El core no depende del NPC | |
| FUN-008 | Prueba de laboratorio de escalabilidad con uso concurrente del NPC (varios jugadores simulados) | experimento | futuro | idea | Probablemente no viable; no es requisito del juego | |
| FUN-009 | Árbol de habilidades del jugador, con pasivas que mejoran el estudio | | imprescindible | acordada | Algunas pasivas mejoran la investigación | |
| FUN-010 | Niveles de dificultad, con una extrema en la que al morir se bloquea la partida | | imprescindible | acordada | Cada nivel define las necesidades de supervivencia activas y la consecuencia de morir (en la extrema, partida bloqueada) | |

## Opciones de tecnología

### Lenguaje del core (agnóstico de motor)

| Opción | Ventajas | Costes y riesgos | Fuente y fecha |
|---|---|---|---|
| C# (.NET) | Puente directo con Unity (C#) y con Godot (.NET); un solo lenguaje y ecosistema amplio | Si el render es Godot, el export web con C#/.NET no está soportado oficialmente (a dic-2026); solo Godot 3 lo tiene | Foro y docs de Godot, consultado 2026-12-19 |
| Rust | Rápido, portable, compila a WASM; puente a Unity por librería nativa y a Godot por GDExtension | Más trabajo de puente; menos gente | — |
| C++ | Control total; puentes nativos en ambos motores | Mayor esfuerzo y riesgo de errores | — |

Recomendación: C# (.NET). Decidida: PDEC-008.

### Motor de render (Unity o Godot)

| Opción | Ventajas | Costes y riesgos | Fuente y fecha |
|---|---|---|---|
| Godot | Licencia MIT, sin royalties; export nativo a Linux/Steam Deck y web con GDScript | C#/.NET sin export web oficial; ecosistema 3D más joven | Docs de export web de Godot; foro de Godot, consultado 2026-12-19 |
| Unity | Ecosistema 3D maduro; C#; export WebGL | Personal gratis solo con ingresos/financiación < 200.000 USD en los últimos 12 meses; por encima, Unity Pro obligatorio (~2.300 USD/asiento/año); historial de cambios de política | unity.com/products y unity.com/pages/license-compliance; prensa de 2026, consultado 2026-12-19 |

Recomendación: Unity. Decidida: PDEC-009.

## Decisiones

| ID | Decisión | Motivo | Alternativas descartadas |
|---|---|---|---|
| PDEC-001 | Un solo jugador | Validar el bucle primero; el NPC LLM local ya exige recursos | Multijugador desde el inicio |
| PDEC-002 | El juego debe poder jugarse sin el NPC AI | El core no depende de ai-agent ni del hardware del LLM | NPC AI obligatorio |
| PDEC-003 | Dos niveles de requisitos: con NPC local, RTX 4070 SUPER; sin NPC, hardware mucho más bajo para llegar a web y Steam Deck | El LLM local es lo que dispara el hardware; el modo sin NPC amplía alcance | RTX 4070 SUPER en todo (B); NPC en la nube (C). Distribución real por confirmar |
| PDEC-004 | Combate por turnos | Menor coste y deja brillar a las criaturas; la latencia del NPC AI no molesta al ser por turnos | Acción en tiempo real (B); híbrido (C) |
| PDEC-005 | Primer corte jugable = la identidad: explorar → seguir pistas → estudiar → domar una criatura → combate por turnos | Valida lo que hace único al juego | Empezar por gestión (B) o por supervivencia (C) |
| PDEC-006 | Construcción y automatización arrancan con lo mínimo y escalan según se implemente | Bucle corto de validación; se amplía sin bloquear | Construir A+B+C completos de inicio |
| PDEC-007 | Core agnóstico de motor: lógica propia del juego y puente hacia el motor de render | No ata la lógica al render y permite integrarse con motores existentes | Core construido sobre un único motor (A) |
| PDEC-008 | Lenguaje del core: C# (.NET) | Puente directo con Unity; un solo lenguaje y ecosistema amplio | Rust (más trabajo de puente); C++ (más esfuerzo y riesgo) |
| PDEC-009 | Motor de render: Unity | Encaja con escritorio, web (WebGL) y Steam Deck; licencia Personal gratis por debajo de 200.000 USD en 12 meses | Godot (el export web con C# está bloqueado) |

## Preguntas abiertas

- [ ] Niveles de dificultad: cuántos hay y qué necesidades de supervivencia (hambre, sed, clima...) y consecuencias de morir activa cada uno (a detallar en requisitos/diseño).
- [ ] Mínimo de construcción y automatización: qué instalaciones y tareas entran al principio.
- [ ] NPC AI "entrenado": ¿modelo afinado offline o modelo base con memoria/adaptación en partida?
- [ ] Prueba de laboratorio de concurrencia: ¿experimento dentro de ai-agent o del core?
