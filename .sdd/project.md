## Nombre del proyecto

Exo AI

## Descripción

RPG 3D de mundo abierto para un jugador, con supervivencia, domesticación de criaturas y gestión de recursos. El jugador explora e investiga fauna y flora siguiendo pistas y doma criaturas mediante vínculos (sin dispositivos de captura): unas combaten por turnos y otras automatizan tareas. Un NPC especial (LLM entrenado que vive en el mundo, actúa de forma autónoma y aprende observando al jugador) es el diferenciador; el juego es jugable sin él.

## Alcance

Incluye (core del juego): exploración e investigación de fauna y flora con pistas; domesticación por vínculos; combate por turnos (con criaturas y con el NPC); árbol de habilidades con pasivas que mejoran el estudio; construcción y automatización de recursos (arranca mínimo y se amplía); niveles de dificultad, con modo extremo que bloquea la partida al morir.
Fuera del core: NPC AI (parte ai-agent), dev-kit, integración con Unity (el puente) y multijugador.
Primer corte jugable: explorar → seguir pistas → estudiar → domar una criatura → combate por turnos.

## Stack tecnológico

- Core agnóstico de motor en C# (.NET), con puente hacia Unity como motor de render.
- Con el NPC LLM local el mínimo es RTX 4070 SUPER; sin NPC, el objetivo es hardware mucho más bajo (web y Steam Deck, viabilidad por confirmar).
- Licencia: Unity Personal gratis por debajo de 200.000 USD de ingresos/financiación en 12 meses; por encima, Unity Pro.
