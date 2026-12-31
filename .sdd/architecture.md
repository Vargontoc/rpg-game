# Mapa de arquitectura

Actualizado: 2026-12-30

<!-- Para agentes. Una línea por elemento, siempre el mismo patrón. Si no cabe en una línea, no es imprescindible. El código manda sobre este fichero. -->

## Módulos

### core

- game-core | src/game-core/ | Núcleo agnóstico del motor con simulación y dominio | -
- matematicas | src/game-core/Mathematics/, src/game-core/Spatial/ | Vectores y transformada espacial de entidades | -
- entidades | src/game-core/Entities/Entity.cs | Entidad con identidad, estado, transformada y componentes | matematicas
- componentes-base | src/game-core/Components/Component.cs, src/game-core/Components/HealthComponent.cs, src/game-core/Components/MovementComponent.cs, src/game-core/Components/ResouceComponent.cs, src/game-core/Components/FoodOfferingComponent.cs | Base y datos de salud, movimiento, recursos y oferta | entidades
- mundo | src/game-core/Map/World.cs | Registro de entidades, consultas espaciales y eventos | entidades, eventos
- eventos | src/game-core/Events/ | Eventos de mundo y cola FIFO segura | -
- manejadores | src/game-core/Handlers/ | Contrato de reacción y manejo de alimento colocado | eventos, mundo, componentes-base
- acciones | src/game-core/Actions/PlaceFoodAction.cs | Colocación validada de alimento con proveedor | mundo, eventos, componentes-base
- simulacion | src/game-core/Systems/Simulation.cs, src/game-core/Systems/ISimulationSystem.cs | Orquesta sistemas y despacha eventos del mundo | mundo, eventos, manejadores
- hambre | src/game-core/Components/HungerComponent.cs, src/game-core/Systems/HungerSystem.cs | Decaimiento y alimentación de la saciedad | mundo, simulacion
- percepcion | src/game-core/Components/PerceptionComponent.cs, src/game-core/Systems/PerceptionSystem.cs | Detección de entidades por radio y campo de visión | entidades, mundo, simulacion
- criaturas | src/game-core/Components/CreatureBehaviourComponent.cs, src/game-core/Enums/CreatureState.cs, src/game-core/Systems/CreatureBehaviourSystem.cs | Estados de criatura, alimentación y seguimiento del domador | componentes-base, hambre, percepcion, acciones, eventos, mundo, simulacion
- domesticacion | src/game-core/Components/TamingComponent.cs, src/game-core/Systems/TamingSystem.cs | Confianza por proveedor, domesticación y evento de criatura domada | componentes-base, eventos, mundo, simulacion
- replicador | src/game-core/Components/Replicator/, src/game-core/Systems/Replicator/, src/game-core/Observers/, src/game-core/Enums/ObservationType.cs, src/game-core/Enums/LearnedPattern.cs, src/game-core/Enums/ReplicatorState.cs | Observación episódica, aprendizaje y comportamiento de domesticación | componentes-base, criaturas, percepcion, acciones, domesticacion, eventos, mundo, simulacion
- bucle | src/game-core/GameLoop.cs, src/game-core/GameTime.cs | Bucle y tiempo de ejecución para consola | -

### bridge

### ai

### dev

### unity

- entidad-vista | integrations/unity/game/Assets/Scripts/EntityView.cs, integrations/unity/game/Assets/Scripts/Enums/PositionAuthority.cs | Vincula entidades Core con transformadas Unity | entidades
- sandbox | integrations/unity/game/Assets/Scripts/Controllers/SandboxController.cs | Orquesta mundo, sistemas, entidades y sincronización del sandbox | entidad-vista, simulacion, mundo, eventos, componentes-base, hambre, percepcion, criaturas, domesticacion, replicador, acciones, manejadores, manejador-vista-comida, manejador-historial-eventos, vista-domesticacion, hud-simulacion, hud-replicador
- vista-salud | integrations/unity/game/Assets/Scripts/Views/HealthView.cs | Color del renderer según salud restante | entidad-vista, componentes-base
- vista-hambre | integrations/unity/game/Assets/Scripts/Views/HungerView.cs | Barra de saciedad sobre criatura | entidad-vista, hambre, criaturas
- vista-percepcion | integrations/unity/game/Assets/Scripts/Views/PerceptionView.cs | Indica si el ojo detecta su objetivo | entidad-vista, percepcion
- vista-recursos | integrations/unity/game/Assets/Scripts/Views/ResourcesView.cs | Estado visual de recursos de una entidad | entidad-vista, componentes-base
- vista-domesticacion | integrations/unity/game/Assets/Scripts/Views/CreatureTamingView.cs | Barra de confianza, corazón y color por domador | entidad-vista, domesticacion
- hud-simulacion | integrations/unity/game/Assets/Scripts/HUD/SimulationHUD.cs | Métricas globales e historial de eventos en pantalla | mundo, hambre, manejador-historial-eventos
- hud-replicador | integrations/unity/game/Assets/Scripts/HUD/ReplicatorHUD.cs | Estado, memoria, conocimiento y percepción del replicador | mundo, entidad-vista, componentes-base, percepcion, replicador
- seguidor-hud-replicador | integrations/unity/game/Assets/Scripts/HUD/ReplicatorHudFollower.cs | Posiciona y orienta el HUD sobre el replicador | -
- manejador-historial-eventos | integrations/unity/game/Assets/Scripts/Custom/EventHistoryHandler.cs | Registra y resume los últimos eventos del mundo | eventos, manejadores
- manejador-vista-comida | integrations/unity/game/Assets/Scripts/Custom/FoodViewEventHandler.cs | Crea y limpia vistas de comidas colocadas | eventos, manejadores, mundo, entidad-vista

## Contratos

<!-- protocolo | ruta del contrato | origen -> destino -->

## Convenciones

<!-- clave: valor. Solo lo que condiciona un diseño nuevo. -->
- dependencias-game-core: no depende del motor de render ni del NPC AI
- validacion-dominio: cada tipo valida sus datos al crearse y al cambiar
