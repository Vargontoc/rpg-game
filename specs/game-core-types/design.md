# Diseño: game-core-types

Estado: aprobado
Revisión: 1
Basado en: requirements@2

## Resumen

Un único módulo nuevo, `game-core`, reúne los tipos de dominio y no depende de nada externo. Cada tipo valida sus propios datos al crearse y al cambiar, de modo que nunca existe un elemento con datos inválidos, y todos los rechazos se expresan de la misma forma. El módulo no contiene reglas de juego: las features posteriores lo usarán desde fuera.

## Supuestos sobre el sistema actual

- El mapa de arquitectura no registra módulos, contratos ni convenciones, así que se diseña como si no hubiera código previo que reutilizar (coherente con SUP-010, aún pendiente de validar).
- Los módulos futuros (sistemas de juego, puente con Unity, NPC AI) usarán `game-core` dentro del mismo proceso. Esta feature no necesita comunicación por red ni por mensajes.

## Componentes

Todos pertenecen al módulo `game-core`.

| Componente | Responsabilidad | Existente o nuevo |
|---|---|---|
| validacion | Define la forma común del rechazo (qué dato es inválido) y las comprobaciones compartidas: texto obligatorio, dato presente e intervalo numérico. | nuevo |
| tipos-elementales | Define el conjunto de tipos elementales, cuáles son especiales y qué combinaciones son válidas. | nuevo |
| atributos-combate | Agrupa vida actual, vida máxima, ataque, defensa y velocidad, y es el único lugar que define sus límites. | nuevo |
| especie | Describe una especie de fauna o flora y valida qué datos admite cada categoría. | nuevo |
| criatura | Representa un individuo de una especie de fauna, con atributos propios y, si es de Caos, tipo concreto. | nuevo |
| pista | Representa una pista asociada a una especie. | nuevo |
| conocimiento | Guarda el nivel, el porcentaje de estudio y las pistas encontradas de una especie. | nuevo |
| atributos-jugador | Agrupa los ocho atributos del jugador y sus límites. | nuevo |
| vinculo | Relaciona un jugador con una criatura, con valor y estado de domesticación. | nuevo |
| jugador | Reúne los atributos, conocimientos y vínculos de un jugador e impide duplicados. | nuevo |

## Flujo principal

Recorrido de los datos en el primer corte jugable. Cada paso lo iniciará una feature posterior; aquí solo se crean, validan y conservan los datos.

1. Se crea una `especie`. Si es de fauna, `tipos-elementales` valida sus tipos y los valores base se comprueban con los límites de `atributos-combate`.
2. Se crea una `criatura` de esa especie con sus propios `atributos-combate` y, solo si la especie es de Caos, con un tipo concreto que admite `tipos-elementales`.
3. Se crea una `pista` asociada a una especie.
4. Se crea un `jugador` con sus `atributos-jugador`, sin conocimientos ni vínculos.
5. Se añade al `jugador` un `conocimiento` de la especie. En él se registran pistas y se cambian a la vez el nivel y el porcentaje de estudio.
6. Se crea un `vinculo` entre el jugador y la criatura y se añade al `jugador`. Su valor y su estado cambian por separado.

## Flujos alternativos y de fallo

### ALT-001 Creación con un dato inválido

- **Condición:** al crear un elemento o un grupo de atributos falta un dato obligatorio, o uno está fuera de sus límites o de su conjunto de valores.
- **Comportamiento:** la creación se rechaza e indica cuál es el dato inválido.
- **Responsable:** validacion
- **Resultado:** el elemento no llega a existir.
- **Cubre:** REQ-002, REQ-003, REQ-005, REQ-006, REQ-011, REQ-012, REQ-013, REQ-014, REQ-015, REQ-017, REQ-019, REQ-020, REQ-021, REQ-026, REQ-027, REQ-028, REQ-039, REQ-040, REQ-041, REQ-042, REQ-043

### ALT-002 Cambio con un dato inválido

- **Condición:** un cambio sobre un elemento existente incluye algún dato inválido.
- **Comportamiento:** se valida el cambio completo antes de aplicarlo; si algo falla, se rechaza entero e indica el dato inválido.
- **Responsable:** validacion
- **Resultado:** el elemento conserva todos sus datos previos.
- **Cubre:** REQ-003, REQ-004

### ALT-003 Datos que no corresponden a la categoría de la especie

- **Condición:** una especie de flora incluye tipos elementales o valores base, o una de fauna no tiene tipos o le falta algún valor base.
- **Comportamiento:** la especie se rechaza e indica el dato que sobra o falta.
- **Responsable:** especie
- **Resultado:** la especie no llega a existir.
- **Cubre:** REQ-009, REQ-015, REQ-016

### ALT-004 Combinación de tipos elementales no válida

- **Condición:** una especie de fauna indica más de dos tipos, un tipo repetido, Caos junto con otro o un tipo ajeno al conjunto.
- **Comportamiento:** la combinación se rechaza e indica que los tipos elementales son el dato inválido.
- **Responsable:** tipos-elementales
- **Resultado:** la especie no llega a existir.
- **Cubre:** REQ-007, REQ-009, REQ-033, REQ-035

### ALT-005 Criatura incompatible con su especie

- **Condición:** la especie es de flora; es de Caos y el tipo concreto falta o es Caos; o no es de Caos y se indica tipo concreto.
- **Comportamiento:** la criatura se rechaza e indica si el dato inválido es la especie o el tipo concreto.
- **Responsable:** criatura
- **Resultado:** la criatura no llega a existir.
- **Cubre:** REQ-017, REQ-036, REQ-038

### ALT-006 Porcentaje incoherente con el nivel

- **Condición:** se indica porcentaje en un nivel distinto de "en estudio", o falta en "en estudio".
- **Comportamiento:** se rechaza e indica el porcentaje como dato inválido.
- **Responsable:** conocimiento
- **Resultado:** el conocimiento no se crea o, si ya existía, no cambia.
- **Cubre:** REQ-004, REQ-021, REQ-022

### ALT-007 Pista de otra especie

- **Condición:** se registra en un conocimiento una pista de otra especie.
- **Comportamiento:** la pista se rechaza.
- **Responsable:** conocimiento
- **Resultado:** el registro de pistas no cambia.
- **Cubre:** REQ-025

### ALT-008 Pista ya registrada

- **Condición:** se registra una pista que ya consta en el conocimiento.
- **Comportamiento:** se acepta sin efecto; no es un rechazo.
- **Responsable:** conocimiento
- **Resultado:** la pista aparece una sola vez.
- **Cubre:** REQ-024

### ALT-009 Conocimiento o vínculo duplicado

- **Condición:** se añade a un jugador un conocimiento de una especie, o un vínculo con una criatura, que ya tiene.
- **Comportamiento:** se rechaza el nuevo.
- **Responsable:** jugador
- **Resultado:** el jugador conserva el existente sin cambios.
- **Cubre:** REQ-030, REQ-032

### ALT-010 Consulta de una especie sin conocimiento registrado

- **Condición:** se consulta el conocimiento de una especie que el jugador no tiene registrada.
- **Comportamiento:** se responde con nivel desconocida y sin pistas; no es un error.
- **Responsable:** jugador
- **Resultado:** la consulta no añade ningún registro al jugador.
- **Cubre:** REQ-031

### ALT-011 Intento de cambiar el tipo concreto

- **Condición:** se intenta cambiar el tipo concreto de una criatura ya creada.
- **Comportamiento:** el cambio no es posible: el tipo concreto solo se fija al crear la criatura.
- **Responsable:** criatura
- **Resultado:** la criatura conserva su tipo concreto.
- **Cubre:** REQ-037

## Interfaces entre componentes

Todas son usos directos dentro del mismo módulo, sin protocolo.

| Origen | Destino | Qué se comunica | Protocolo |
|---|---|---|---|
| tipos-elementales, atributos-combate, especie, criatura, pista, conocimiento, atributos-jugador, vinculo, jugador | validacion | Piden las comprobaciones comunes y expresan sus rechazos | - |
| especie | tipos-elementales | Pide validar la combinación de tipos | - |
| especie | atributos-combate | Comprueba los valores base con los límites de combate | - |
| criatura | especie | Consulta la categoría y los tipos elementales | - |
| criatura | tipos-elementales | Comprueba si la especie es de Caos y si el tipo concreto es no especial | - |
| criatura | atributos-combate | Mantiene sus propios atributos | - |
| pista | especie | Indica a qué especie pertenece | - |
| conocimiento | especie | Indica sobre qué especie trata | - |
| conocimiento | pista | Comprueba la especie de la pista y la registra | - |
| vinculo | criatura | Identifica la criatura vinculada | - |
| vinculo | jugador | Identifica al jugador vinculado | - |
| jugador | atributos-jugador | Mantiene sus atributos | - |
| jugador | conocimiento | Mantiene como máximo uno por especie | - |
| jugador | vinculo | Mantiene como máximo uno por criatura | - |

## Modelo de datos lógico

Elementos con identidad propia (se comparan por identificador, dentro de su misma clase):

- Especie: clase de fauna o flora. Relaciones: la de fauna tiene una combinación de tipos elementales y unos valores base.
- Criatura: individuo concreto. Relaciones: pertenece a una Especie de fauna; tiene unos Atributos de combate; si es de Caos, tiene un Tipo elemental concreto.
- Pista: indicio encontrable. Relaciones: pertenece a una Especie.
- Jugador: quien juega. Relaciones: tiene unos Atributos del jugador, varios Conocimientos (uno por Especie) y varios Vínculos (uno por Criatura).

Datos que dependen de otros elementos:

- Conocimiento: lo que un Jugador sabe de una Especie. Relaciones: pertenece a un solo Jugador; trata de una Especie; registra varias Pistas de ella.
- Vínculo: relación entre un Jugador y una Criatura. Relaciones: exactamente uno de cada.

Valores sin identidad (se comparan por contenido):

- Tipo elemental: miembro del conjunto, especial o no especial.
- Combinación de tipos elementales: uno o dos tipos distintos, sin orden. Relaciones: pertenece a una Especie de fauna.
- Valores base: punto de partida de combate de una Especie de fauna.
- Atributos de combate: valores propios de una Criatura.
- Atributos del jugador: valores de un Jugador.

## Decisiones

### DEC-001 Un único módulo sin dependencias externas

- **Decisión:** todos los tipos viven en el módulo `game-core`, que no depende del motor de render, del NPC AI ni de otros módulos. Las dependencias siempre van hacia él.
- **Alternativas descartadas:** un módulo por concepto, porque los tipos están muy relacionados y aún son pocos; definirlos junto al puente de Unity, porque ata el core al motor.
- **Cubre:** NFR-001

### DEC-002 Cada tipo garantiza su propia validez

- **Decisión:** la validación ocurre al crear y al cambiar cada elemento, y la hace el propio tipo. Un cambio se valida completo antes de aplicarse.
- **Alternativas descartadas:** un validador externo que se invoca aparte, porque permitiría que existieran elementos inválidos si alguien olvida llamarlo.
- **Cubre:** REQ-002, REQ-004, REQ-005, REQ-006, REQ-009, REQ-011, REQ-012, REQ-013, REQ-014, REQ-015, REQ-016, REQ-017, REQ-019, REQ-020, REQ-021, REQ-022, REQ-025, REQ-027, REQ-028, REQ-036, REQ-038, REQ-039, REQ-040, REQ-041, REQ-042, REQ-043

### DEC-003 Rechazo común que identifica un dato

- **Decisión:** todos los tipos rechazan de la misma forma, y cada rechazo identifica un dato inválido: si hay varios, basta con el primero detectado. Si un valor actual supera su máximo, el dato inválido es el valor actual. El mecanismo concreto lo elige la capa técnica.
- **Alternativas descartadas:** acumular todos los datos inválidos en un mismo rechazo, porque los requisitos no lo piden y añade complejidad; un rechazo distinto por tipo, porque obligaría a cada feature a tratarlos por separado.
- **Cubre:** REQ-003

### DEC-004 Identidad en los elementos, contenido en los valores

- **Decisión:** especie, criatura, pista y jugador se comparan por identificador; los atributos y las combinaciones de tipos, por contenido. Los identificadores los aporta quien crea el elemento y se comparan de forma exacta.
- **Alternativas descartadas:** comparar siempre por contenido, porque una criatura dejaría de ser la misma al perder vida; que el core genere los identificadores, porque los requisitos no lo piden.
- **Cubre:** REQ-001, REQ-024, REQ-030, REQ-032, REQ-034

### DEC-005 Atributos como valores que se sustituyen enteros

- **Decisión:** los atributos de combate y los del jugador no se modifican por partes: un cambio produce un grupo nuevo, ya validado, que sustituye al anterior. Los valores base de la especie son un dato distinto de los atributos de la criatura.
- **Alternativas descartadas:** atributos modificables uno a uno, porque permiten estados intermedios inválidos y que dos criaturas compartan atributos por accidente; calcular los de la criatura a partir de los de la especie, porque es una regla de juego fuera de alcance.
- **Cubre:** REQ-004, REQ-011, REQ-018, REQ-039

### DEC-006 El conjunto de tipos elementales se define en un solo lugar

- **Decisión:** solo `tipos-elementales` conoce la lista de tipos y cuáles son especiales. Los demás componentes le preguntan si un tipo pertenece al conjunto o es especial, sin nombrar tipos concretos. Las pruebas deben poder trabajar con un conjunto ampliado sin alterar el del juego, que tiene exactamente seis.
- **Alternativas descartadas:** que especie y criatura comprueben tipos concretos, porque cada tipo nuevo obligaría a cambiarlas; cargar los tipos desde una configuración externa, porque hoy el conjunto es fijo y nadie lo ha pedido.
- **Cubre:** REQ-007, REQ-008, REQ-009, REQ-033, REQ-034, REQ-035, REQ-036, REQ-038, NFR-002

### DEC-007 Una sola especie con categoría

- **Decisión:** fauna y flora son el mismo concepto de especie, con una categoría que determina qué datos admite.
- **Alternativas descartadas:** dos conceptos separados, porque pistas y conocimientos tratan ambas por igual y habría que duplicar sus relaciones.
- **Cubre:** REQ-005, REQ-015, REQ-016, REQ-017, REQ-019, REQ-020

### DEC-008 Los tipos de la criatura se consultan en su especie

- **Decisión:** la criatura no guarda copia de los tipos elementales: los obtiene de su especie. El tipo concreto de Caos es un dato aparte de la criatura, fijado al crearla.
- **Alternativas descartadas:** copiar los tipos en la criatura, porque podrían divergir; sustituir Caos por el tipo concreto, porque se perdería que la criatura es de Caos.
- **Cubre:** REQ-010, REQ-036, REQ-037, REQ-038

### DEC-009 El jugador es dueño de sus conocimientos y vínculos

- **Decisión:** el jugador mantiene ambos conjuntos y garantiza que no haya duplicados. Solo admite vínculos en los que él es el jugador vinculado. El vínculo identifica a la criatura y al jugador, pero no guarda su estado.
- **Alternativas descartadas:** un registro global de conocimientos y vínculos, porque añade un componente sin necesidad con un solo jugador; guardar el vínculo en la criatura, porque mezclaría datos del jugador con los del individuo.
- **Cubre:** REQ-023, REQ-026, REQ-030, REQ-031, REQ-032

### DEC-010 Nivel y porcentaje cambian juntos; valor y estado, por separado

- **Decisión:** en el conocimiento, nivel y porcentaje se validan y cambian como una unidad, y las pistas son independientes de ambos. En el vínculo, valor y estado se validan sin relación entre sí.
- **Alternativas descartadas:** cambiar nivel y porcentaje por separado, porque pasaría por estados incoherentes; derivar el nivel del porcentaje o el estado del valor del vínculo, porque son reglas de features futuras.
- **Cubre:** REQ-020, REQ-021, REQ-022, REQ-023, REQ-027, REQ-028, REQ-029

## Riesgos

- Los requisitos no dicen qué ocurre al añadir a un jugador un vínculo de otro jugador. DEC-009 lo rechaza como consecuencia de REQ-026 y REQ-032; conviene confirmarlo al aprobar el diseño.
- La versión de .NET elegida podría no ser compatible con Unity. La capa técnica debe comprobarlo antes de crear el módulo.
- Las secciones de estudio previstas (biología por especie; doma y combate por criatura) cambiarán el conocimiento, que hoy es solo por especie. El nivel y el porcentaje quedan dentro de `conocimiento` para limitar el impacto.
- Las reglas de juego podrían acabar dentro de los tipos al crecer el proyecto. Las features posteriores deben situarlas en componentes propios que usen `game-core`.

## Trazabilidad

| Requisito | Componentes | Decisiones |
|---|---|---|
| REQ-001 | especie, criatura, pista, jugador | DEC-004 |
| REQ-002 | validacion, especie, criatura, pista, jugador | DEC-002 |
| REQ-003 | validacion | DEC-003 |
| REQ-004 | validacion, criatura, conocimiento, vinculo, jugador | DEC-002, DEC-005 |
| REQ-005 | especie | DEC-002, DEC-007 |
| REQ-006 | validacion, especie | DEC-002 |
| REQ-007 | tipos-elementales | DEC-006 |
| REQ-008 | tipos-elementales | DEC-006 |
| REQ-009 | especie, tipos-elementales | DEC-002, DEC-006 |
| REQ-010 | criatura, especie | DEC-008 |
| REQ-011 | atributos-combate | DEC-002, DEC-005 |
| REQ-012 | atributos-combate | DEC-002 |
| REQ-013 | atributos-combate | DEC-002 |
| REQ-014 | atributos-combate | DEC-002 |
| REQ-015 | especie, atributos-combate | DEC-002, DEC-007 |
| REQ-016 | especie | DEC-002, DEC-007 |
| REQ-017 | criatura, especie | DEC-002, DEC-007 |
| REQ-018 | criatura, atributos-combate | DEC-005 |
| REQ-019 | pista, especie | DEC-002, DEC-007 |
| REQ-020 | conocimiento | DEC-002, DEC-007, DEC-010 |
| REQ-021 | conocimiento | DEC-002, DEC-010 |
| REQ-022 | conocimiento | DEC-002, DEC-010 |
| REQ-023 | conocimiento, pista | DEC-009, DEC-010 |
| REQ-024 | conocimiento, pista | DEC-004 |
| REQ-025 | conocimiento, pista | DEC-002 |
| REQ-026 | vinculo, jugador, criatura | DEC-009 |
| REQ-027 | vinculo | DEC-002, DEC-010 |
| REQ-028 | vinculo | DEC-002, DEC-010 |
| REQ-029 | vinculo | DEC-010 |
| REQ-030 | jugador, conocimiento | DEC-004, DEC-009 |
| REQ-031 | jugador, conocimiento | DEC-009 |
| REQ-032 | jugador, vinculo | DEC-004, DEC-009 |
| REQ-033 | tipos-elementales, especie | DEC-006 |
| REQ-034 | tipos-elementales | DEC-004, DEC-006 |
| REQ-035 | tipos-elementales, especie | DEC-006 |
| REQ-036 | criatura, tipos-elementales | DEC-002, DEC-006, DEC-008 |
| REQ-037 | criatura | DEC-008 |
| REQ-038 | criatura, tipos-elementales | DEC-002, DEC-006, DEC-008 |
| REQ-039 | atributos-jugador, jugador | DEC-002, DEC-005 |
| REQ-040 | atributos-jugador | DEC-002 |
| REQ-041 | atributos-jugador | DEC-002 |
| REQ-042 | atributos-jugador | DEC-002 |
| REQ-043 | atributos-jugador | DEC-002 |
| NFR-001 | validacion, tipos-elementales, atributos-combate, especie, criatura, pista, conocimiento, atributos-jugador, vinculo, jugador | DEC-001 |
| NFR-002 | tipos-elementales | DEC-006 |

## Contratos afectados

Ninguno.

## Cambios sugeridos al mapa

La ruta del módulo la fijará la capa técnica al crearlo.

- `+ game-core | <ruta por definir> | Tipos de dominio del juego y validación de sus datos | -`
- `+ dependencias-game-core: no depende del motor de render ni del NPC AI`
- `+ validacion-dominio: cada tipo valida sus datos al crearse y al cambiar`
