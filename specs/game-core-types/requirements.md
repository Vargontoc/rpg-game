# Requisitos: game-core-types

Estado: aprobado
Revisión: 2

## Contexto

Definir los primeros tipos de dominio del core del juego (especie, criatura, pista, conocimiento, vínculo, jugador con sus atributos y atributos de combate) y garantizar que solo contienen datos válidos. Los usarán las features posteriores del primer corte jugable: explorar, seguir pistas, estudiar, domar y combatir por turnos. Es una primera versión básica que evolucionará en revisiones posteriores.

En este documento:

- "El core" es el game-core.
- "Rechazar" significa no aceptar el dato e indicar qué dato es inválido.
- "Fauna" y "flora" son las dos categorías de especie.
- "Tipo concreto" es el tipo elemental no especial con el que se crea una criatura de una especie de tipo Caos.
- "Resistencia" es la energía del jugador para realizar esfuerzos.
- "Fuerza" es el peso total que puede llevar el jugador.

## Fuera de alcance

- Reglas y sistemas de juego: estudio, domesticación, combate, muerte y cualquier otro. Cada uno tendrá su propia feature.
- Reglas con las que cada criatura incrementa el porcentaje de estudio, y transiciones automáticas entre niveles de conocimiento.
- Secciones del nivel "en estudio" (biología, doma, combate): se incorporarán más adelante. Queda decidido que biología será global por especie, y que doma y combate serán de cada criatura concreta.
- Umbral de vínculo necesario para domar una criatura y reglas con las que sube o baja el vínculo.
- Sorteo del tipo concreto de las criaturas de Caos (esta feature solo guarda y valida el resultado), y ventajas o desventajas entre tipos elementales.
- Orden de turno y cualquier otro uso de la velocidad, habilidades de combate, niveles y experiencia.
- Ataque, defensa, velocidad y tipos elementales del jugador.
- Reglas que hacen variar la vida, la resistencia, el hambre, la sed, el cansancio y la fuerza del jugador, y efectos de sus valores.
- Inventario, peso de los objetos y efecto de superar la carga que permite la fuerza.
- Árbol de habilidades, recursos, construcción y automatización, dificultad (incluido qué necesidades activa cada nivel), sistema de supervivencia, mapa o mundo, guardado de partida y NPC AI.
- Catálogo de especies, criaturas y pistas concretas del juego.

## Requisitos funcionales

### REQ-001 Identidad de los elementos

- **Requisito:** El core deberá tratar como el mismo elemento a dos especies, dos criaturas, dos pistas o dos jugadores que tengan el mismo identificador.
- **Criterios de aceptación:**
  - Dado dos representaciones de la criatura "c-1" con distinta vida actual, cuando se comparan, entonces son la misma criatura.
  - Dado dos criaturas "c-1" y "c-2" de la misma especie y con los mismos atributos, cuando se comparan, entonces son criaturas distintas.

### REQ-002 Identificador obligatorio

- **Requisito:** Si el identificador de una especie, criatura, pista o jugador falta, está vacío o solo contiene espacios, entonces el core deberá rechazar el elemento.
- **Criterios de aceptación:**
  - Dado un identificador vacío, cuando se crea una especie, una criatura, una pista o un jugador, entonces se rechaza indicando que el identificador es inválido.
  - Dado un identificador formado solo por espacios, cuando se crea cualquiera de esos elementos, entonces se rechaza indicando que el identificador es inválido.

### REQ-003 Motivo del rechazo

- **Requisito:** Cuando el core rechace un dato, el core deberá indicar cuál es el dato inválido.
- **Criterios de aceptación:**
  - Dado unos atributos de combate con defensa -1 y el resto de valores válidos, cuando se crean, entonces el rechazo identifica la defensa como dato inválido.

### REQ-004 Conservación del valor previo

- **Requisito:** Si un cambio sobre un elemento existente incluye un dato inválido, entonces el core deberá conservar los datos previos del elemento.
- **Criterios de aceptación:**
  - Dado un vínculo con valor 40, cuando se intenta cambiar a 101, entonces el cambio se rechaza y el valor sigue siendo 40.

### REQ-005 Categoría de la especie

- **Requisito:** El core deberá exigir que cada especie tenga exactamente una categoría: fauna o flora.
- **Criterios de aceptación:**
  - Dado los demás datos válidos, cuando se crea una especie con categoría fauna o con categoría flora, entonces se acepta y conserva esa categoría.
  - Dado una especie sin categoría o con una distinta de fauna y flora, cuando se crea, entonces se rechaza.

### REQ-006 Nombre de la especie

- **Requisito:** Si el nombre de una especie falta, está vacío o solo contiene espacios, entonces el core deberá rechazar la especie.
- **Criterios de aceptación:**
  - Dado un nombre vacío, cuando se crea la especie, entonces se rechaza indicando que el nombre es inválido.

### REQ-007 Conjunto de tipos elementales

- **Requisito:** El core deberá ofrecer exactamente estos tipos elementales: Fuego, Agua, Planta, Hielo, Veneno y Caos.
- **Criterios de aceptación:**
  - Dado el conjunto de tipos elementales, cuando se consulta, entonces contiene esos seis valores y ninguno más.
  - Dado un tipo que no pertenece al conjunto, cuando se asigna a una especie, entonces se rechaza.

### REQ-008 Distinción de Caos

- **Requisito:** El core deberá identificar Caos como tipo especial, distinto de los otros cinco tipos elementales.
- **Criterios de aceptación:**
  - Dado los seis tipos elementales, cuando se consulta cuáles son especiales, entonces solo lo es Caos.

### REQ-009 Tipos elementales de la especie de fauna

- **Requisito:** El core deberá exigir que cada especie de fauna tenga uno o dos tipos elementales.
- **Criterios de aceptación:**
  - Dado una especie de fauna de tipo Hielo con los demás datos válidos, cuando se crea, entonces se acepta y conserva el tipo Hielo.
  - Dado una especie de fauna de tipos Fuego y Veneno con los demás datos válidos, cuando se crea, entonces se acepta y conserva ambos tipos.
  - Dado una especie de fauna sin tipo elemental, cuando se crea, entonces se rechaza.
  - Dado una especie de fauna de tipos Fuego, Agua y Planta, cuando se crea, entonces se rechaza.

### REQ-010 Tipos elementales de la criatura

- **Requisito:** Cuando se consulten los tipos elementales de una criatura, el core deberá devolver los tipos elementales de su especie.
- **Criterios de aceptación:**
  - Dado una criatura de una especie de tipo Veneno, cuando se consultan sus tipos, entonces el resultado es solo Veneno.
  - Dado una criatura de una especie de tipos Agua y Hielo, cuando se consultan sus tipos, entonces el resultado es Agua y Hielo.
  - Dado una criatura de una especie de tipo Caos con tipo concreto Agua, cuando se consultan sus tipos elementales, entonces el resultado es solo Caos, y el tipo concreto se consulta como dato aparte.

### REQ-011 Atributos de combate

- **Requisito:** El core deberá representar los atributos de combate con cinco valores enteros: vida actual, vida máxima, ataque, defensa y velocidad.
- **Criterios de aceptación:**
  - Dado vida actual 30, vida máxima 50, ataque 12, defensa 8 y velocidad 10, cuando se crean los atributos, entonces se aceptan y se consultan con esos mismos valores.
  - Dado que falta uno de los cinco valores, cuando se crean los atributos, entonces se rechazan.

### REQ-012 Vida máxima válida

- **Requisito:** Si la vida máxima de los atributos de combate es menor que 1, entonces el core deberá rechazarla.
- **Criterios de aceptación:**
  - Dado una vida máxima de 0, cuando se crean los atributos, entonces se rechazan.
  - Dado una vida máxima de 1 y los demás datos válidos, cuando se crean los atributos, entonces se aceptan.

### REQ-013 Vida actual válida

- **Requisito:** Si la vida actual de los atributos de combate es menor que 0 o mayor que la vida máxima, entonces el core deberá rechazarla.
- **Criterios de aceptación:**
  - Dado una vida máxima de 50, cuando la vida actual es -1 o 51, entonces se rechaza.
  - Dado una vida máxima de 50, cuando la vida actual es 0 o 50, entonces se acepta.

### REQ-014 Ataque, defensa y velocidad válidos

- **Requisito:** Si el ataque, la defensa o la velocidad son menores que 0, entonces el core deberá rechazar los atributos de combate.
- **Criterios de aceptación:**
  - Dado un ataque de -1 y los demás datos válidos, cuando se crean los atributos, entonces se rechazan.
  - Dado una defensa de -1 y los demás datos válidos, cuando se crean los atributos, entonces se rechazan.
  - Dado una velocidad de -1 y los demás datos válidos, cuando se crean los atributos, entonces se rechazan.
  - Dado ataque 0, defensa 0, velocidad 0 y los demás datos válidos, cuando se crean los atributos, entonces se aceptan.

### REQ-015 Valores base de la especie de fauna

- **Requisito:** El core deberá exigir que cada especie de fauna defina valores base de vida máxima, ataque, defensa y velocidad, con los mismos límites que los atributos de combate.
- **Criterios de aceptación:**
  - Dado una especie de fauna con vida máxima base 50, ataque base 12, defensa base 8 y velocidad base 10, cuando se crea, entonces se acepta y conserva esos valores.
  - Dado una especie de fauna a la que le falta un valor base, cuando se crea, entonces se rechaza.
  - Dado una especie de fauna con vida máxima base 0, cuando se crea, entonces se rechaza.
  - Dado una especie de fauna con velocidad base -1, cuando se crea, entonces se rechaza.

### REQ-016 Flora sin datos de combate

- **Requisito:** Si una especie de flora incluye tipos elementales o valores base de combate, entonces el core deberá rechazarla.
- **Criterios de aceptación:**
  - Dado una especie de flora sin tipos elementales ni valores base, cuando se crea, entonces se acepta.
  - Dado una especie de flora con tipo elemental Planta, cuando se crea, entonces se rechaza.
  - Dado una especie de flora con ataque base 5, cuando se crea, entonces se rechaza.

### REQ-017 Especie de la criatura

- **Requisito:** El core deberá exigir que cada criatura pertenezca a exactamente una especie de fauna.
- **Criterios de aceptación:**
  - Dado una especie de fauna y los demás datos válidos, cuando se crea una criatura de esa especie, entonces se acepta y conserva su especie.
  - Dado una especie de flora, cuando se crea una criatura de esa especie, entonces se rechaza.
  - Dado que no se indica especie, cuando se crea una criatura, entonces se rechaza.

### REQ-018 Atributos propios de la criatura

- **Requisito:** El core deberá mantener para cada criatura sus propios atributos de combate, independientes de los de otras criaturas y de los valores base de su especie.
- **Criterios de aceptación:**
  - Dado dos criaturas de la misma especie, cuando cambia la vida actual de una, entonces no cambian los atributos de la otra ni los valores base de la especie.
  - Dado una especie con ataque base 12 y velocidad base 10, cuando se crea una criatura de esa especie con ataque 14 y velocidad 9, entonces se acepta, su ataque es 14 y su velocidad es 9.

### REQ-019 Especie de la pista

- **Requisito:** El core deberá exigir que cada pista esté asociada a exactamente una especie, de fauna o de flora.
- **Criterios de aceptación:**
  - Dado una especie de fauna o de flora, cuando se crea una pista asociada a ella, entonces se acepta y conserva esa especie.
  - Dado que no se indica especie, cuando se crea una pista, entonces se rechaza.

### REQ-020 Niveles de conocimiento

- **Requisito:** El core deberá representar el conocimiento del jugador sobre una especie, de fauna o de flora, con exactamente uno de estos niveles, ordenados de menor a mayor: desconocida, avistada, en estudio y estudiada.
- **Criterios de aceptación:**
  - Dado los cuatro niveles, cuando se ordenan de menor a mayor, entonces el resultado es desconocida, avistada, en estudio, estudiada.
  - Dado un nivel distinto de esos cuatro, cuando se asigna a un conocimiento, entonces se rechaza.

### REQ-021 Porcentaje de estudio

- **Requisito:** Mientras el nivel de conocimiento de una especie sea "en estudio", el core deberá mantener un único porcentaje de estudio de esa especie, entero de 0 a 100, ambos incluidos.
- **Criterios de aceptación:**
  - Dado el nivel "en estudio", cuando el porcentaje es 0, 55 o 100, entonces se acepta y el nivel sigue siendo "en estudio".
  - Dado el nivel "en estudio", cuando el porcentaje es -1 o 101, entonces se rechaza.
  - Dado el nivel "en estudio", cuando no se indica porcentaje, entonces se rechaza.

### REQ-022 Porcentaje solo en estudio

- **Requisito:** Si se indica un porcentaje de estudio con un nivel distinto de "en estudio", entonces el core deberá rechazar el conocimiento.
- **Criterios de aceptación:**
  - Dado el nivel desconocida, avistada o estudiada, cuando se indica un porcentaje de 50, entonces se rechaza.
  - Dado el nivel desconocida, avistada o estudiada, cuando no se indica porcentaje, entonces se acepta.

### REQ-023 Registro de pistas encontradas

- **Requisito:** El core deberá mantener, en el conocimiento de cada especie, el registro de las pistas encontradas de esa especie.
- **Criterios de aceptación:**
  - Dado un conocimiento sin pistas, cuando se registran dos pistas distintas de su especie, entonces el registro contiene exactamente esas dos.
  - Dado un conocimiento "en estudio" al 20 %, cuando se registra una pista, entonces el nivel y el porcentaje no cambian.

### REQ-024 Pistas sin repetir

- **Requisito:** Si se registra una pista que ya consta en el conocimiento, entonces el core deberá mantener una única aparición de esa pista.
- **Criterios de aceptación:**
  - Dado un registro que contiene solo la pista "p-1", cuando se registra de nuevo "p-1", entonces el registro sigue conteniendo una sola pista.

### REQ-025 Pistas de la misma especie

- **Requisito:** Si se registra en un conocimiento una pista de otra especie, entonces el core deberá rechazar la pista.
- **Criterios de aceptación:**
  - Dado el conocimiento de la especie A, cuando se registra una pista de la especie B, entonces se rechaza y el registro no cambia.

### REQ-026 Vínculo por criatura individual

- **Requisito:** El core deberá asociar cada vínculo a un jugador y a una criatura individual, no a una especie.
- **Criterios de aceptación:**
  - Dado un jugador con vínculos con dos criaturas de la misma especie, cuando cambia el valor de uno, entonces el otro no cambia.
  - Dado que no se indica criatura o no se indica jugador, cuando se crea un vínculo, entonces se rechaza.

### REQ-027 Valor del vínculo

- **Requisito:** Si el valor de un vínculo no es un entero de 0 a 100, ambos incluidos, entonces el core deberá rechazarlo.
- **Criterios de aceptación:**
  - Dado un vínculo, cuando su valor es 0 o 100, entonces se acepta.
  - Dado un vínculo, cuando su valor es -1 o 101, entonces se rechaza.

### REQ-028 Estado de domesticación

- **Requisito:** El core deberá exigir que cada vínculo tenga exactamente un estado de domesticación: salvaje o domesticada.
- **Criterios de aceptación:**
  - Dado un vínculo, cuando su estado es salvaje o domesticada, entonces se acepta.
  - Dado un vínculo sin estado o con otro distinto, cuando se crea, entonces se rechaza.

### REQ-029 Independencia de valor y estado del vínculo

- **Requisito:** El core deberá aceptar cualquier combinación de valor y estado de domesticación que sean válidos por separado.
- **Criterios de aceptación:**
  - Dado un vínculo de estado salvaje, cuando su valor pasa a 100, entonces se acepta y el estado sigue siendo salvaje.
  - Dado un valor de 0, cuando se crea un vínculo con estado domesticada, entonces se acepta.

### REQ-030 Conocimientos del jugador

- **Requisito:** El core deberá mantener para cada jugador como máximo un conocimiento por especie.
- **Criterios de aceptación:**
  - Dado un jugador con conocimiento de la especie A, cuando se le añade otro conocimiento de la especie A, entonces se rechaza y conserva el existente.
  - Dado un jugador con conocimiento de la especie A, cuando se le añade uno de la especie B, entonces tiene ambos.

### REQ-031 Especie sin conocimiento registrado

- **Requisito:** Cuando se consulte el conocimiento de una especie de la que el jugador no tiene registro, el core deberá devolver el nivel desconocida sin pistas encontradas.
- **Criterios de aceptación:**
  - Dado un jugador recién creado, cuando se consulta su conocimiento de cualquier especie, entonces el nivel es desconocida y no hay pistas encontradas.

### REQ-032 Vínculos del jugador

- **Requisito:** El core deberá mantener para cada jugador como máximo un vínculo por criatura.
- **Criterios de aceptación:**
  - Dado un jugador con un vínculo con la criatura "c-1", cuando se le añade otro vínculo con "c-1", entonces se rechaza y conserva el existente.
  - Dado un jugador con un vínculo con "c-1", cuando se le añade uno con "c-2", entonces tiene ambos.

### REQ-033 Tipos elementales distintos entre sí

- **Requisito:** Si una especie de fauna incluye dos veces el mismo tipo elemental, entonces el core deberá rechazarla.
- **Criterios de aceptación:**
  - Dado una especie de fauna de tipos Agua y Agua, cuando se crea, entonces se rechaza.

### REQ-034 Tipos elementales sin orden

- **Requisito:** El core deberá tratar como iguales dos combinaciones con los mismos tipos elementales, con independencia del orden en que se indiquen.
- **Criterios de aceptación:**
  - Dado una combinación Fuego y Agua y otra Agua y Fuego, cuando se comparan, entonces son iguales.

### REQ-035 Caos como único tipo

- **Requisito:** Si una especie de fauna incluye Caos junto con otro tipo elemental, entonces el core deberá rechazarla.
- **Criterios de aceptación:**
  - Dado una especie de fauna de tipos Caos y Fuego, cuando se crea, entonces se rechaza.
  - Dado una especie de fauna cuyo único tipo es Caos y con los demás datos válidos, cuando se crea, entonces se acepta.

### REQ-036 Tipo concreto de la criatura de Caos

- **Requisito:** El core deberá exigir que cada criatura de una especie de tipo Caos se cree con exactamente un tipo concreto, elegido entre los tipos elementales no especiales: Fuego, Agua, Planta, Hielo o Veneno.
- **Criterios de aceptación:**
  - Dado una especie de tipo Caos y los demás datos válidos, cuando se crea una criatura con tipo concreto Planta, entonces se acepta y al consultar su tipo concreto el resultado es Planta.
  - Dado una especie de tipo Caos, cuando se crea una criatura sin tipo concreto, entonces se rechaza.
  - Dado una especie de tipo Caos, cuando se crea una criatura con tipo concreto Caos, entonces se rechaza.
  - Dado dos criaturas de la misma especie de tipo Caos, cuando se crean con tipos concretos Fuego e Hielo, entonces se aceptan y cada una conserva el suyo.

### REQ-037 Tipo concreto invariable

- **Requisito:** Si se intenta cambiar el tipo concreto de una criatura ya creada, entonces el core deberá impedir el cambio.
- **Criterios de aceptación:**
  - Dado una criatura de una especie de tipo Caos con tipo concreto Fuego, cuando se intenta cambiar a Agua, entonces su tipo concreto sigue siendo Fuego.

### REQ-038 Tipo concreto solo en criaturas de Caos

- **Requisito:** Si se indica un tipo concreto para una criatura cuya especie no es de tipo Caos, entonces el core deberá rechazar la criatura.
- **Criterios de aceptación:**
  - Dado una especie de tipo Agua, cuando se crea una criatura con tipo concreto Fuego, entonces se rechaza.
  - Dado una especie de tipo Agua y los demás datos válidos, cuando se crea una criatura sin tipo concreto, entonces se acepta.

### REQ-039 Atributos del jugador

- **Requisito:** El core deberá exigir que cada jugador tenga estos ocho atributos, todos enteros: vida actual, vida máxima, resistencia actual, resistencia máxima, hambre, sed, cansancio y fuerza.
- **Criterios de aceptación:**
  - Dado vida 80 de 100, resistencia 40 de 60, hambre 10, sed 20, cansancio 30 y fuerza 25, cuando se crea un jugador con esos atributos, entonces se acepta y se consultan con esos mismos valores.
  - Dado que falta uno de los ocho atributos, cuando se crea un jugador, entonces se rechaza.

### REQ-040 Máximos de vida y resistencia del jugador

- **Requisito:** Si la vida máxima o la resistencia máxima del jugador son menores que 1, entonces el core deberá rechazar los atributos del jugador.
- **Criterios de aceptación:**
  - Dado los demás datos válidos, cuando la vida máxima es 0, entonces se rechazan.
  - Dado los demás datos válidos, cuando la resistencia máxima es 0, entonces se rechazan.
  - Dado los demás datos válidos, cuando la vida máxima y la resistencia máxima son 1, entonces se aceptan.

### REQ-041 Valores actuales de vida y resistencia del jugador

- **Requisito:** Si la vida actual o la resistencia actual del jugador son menores que 0 o mayores que su respectivo máximo, entonces el core deberá rechazar los atributos del jugador.
- **Criterios de aceptación:**
  - Dado una vida máxima de 100, cuando la vida actual es -1 o 101, entonces se rechazan.
  - Dado una resistencia máxima de 60, cuando la resistencia actual es -1 o 61, entonces se rechazan.
  - Dado una vida máxima de 100 y una resistencia máxima de 60, cuando ambos valores actuales son 0 o cada uno es igual a su máximo, entonces se aceptan.

### REQ-042 Hambre, sed y cansancio del jugador

- **Requisito:** Si el hambre, la sed o el cansancio del jugador están fuera del intervalo de 0 (sin necesidad) a 100 (necesidad máxima), ambos incluidos, entonces el core deberá rechazar los atributos del jugador.
- **Criterios de aceptación:**
  - Dado los demás datos válidos, cuando el hambre, la sed o el cansancio es -1 o 101, entonces se rechazan indicando cuál de ellos es inválido.
  - Dado los demás datos válidos, cuando el hambre, la sed y el cansancio son 0 o son 100, entonces se aceptan.

### REQ-043 Fuerza del jugador

- **Requisito:** Si la fuerza del jugador, que representa el peso total que puede llevar, es menor que 0, entonces el core deberá rechazar los atributos del jugador.
- **Criterios de aceptación:**
  - Dado los demás datos válidos, cuando la fuerza es -1, entonces se rechazan.
  - Dado los demás datos válidos, cuando la fuerza es 0, entonces se aceptan.

## Requisitos no funcionales

### NFR-001 Independencia del motor de render y del NPC AI

- **Requisito:** Los tipos de dominio deberán tener 0 dependencias del motor de render y 0 dependencias del NPC AI.
- **Criterios de aceptación:**
  - Dado un entorno sin el motor de render ni el NPC AI instalados, cuando se comprueban todos los criterios de aceptación funcionales, entonces el 100 % puede ejecutarse.

### NFR-002 Evolución de los tipos elementales

- **Requisito:** Añadir un tipo elemental no especial deberá requerir 0 cambios en las definiciones de especie, criatura, pista, conocimiento, vínculo, jugador, atributos del jugador y atributos de combate.
- **Criterios de aceptación:**
  - Dado un tipo elemental de prueba añadido al conjunto, cuando se crea una especie de fauna con ese tipo, solo o combinado con otro no especial, entonces se acepta con 0 cambios en esas definiciones.

## Supuestos

### SUP-001 Conceptos incluidos

- **Tipo:** decisional
- **Descripción:** La primera versión incluye especie, criatura, pista, conocimiento, vínculo, jugador (con sus atributos) y atributos de combate.
- **Impacto:** Alcance completo de la feature. Añadir o quitar un concepto añade o retira sus requisitos.
- **Estado:** validado

### SUP-002 Sin velocidad

- **Tipo:** decisional
- **Descripción:** La velocidad se excluía de los atributos de combate. El usuario decidió incluirla, con valor base en la especie y valor propio en cada criatura.
- **Impacto:** REQ-011, REQ-014, REQ-015 y REQ-018, ya corregidos para incluirla.
- **Estado:** descartado

### SUP-003 Caos sin resolver

- **Tipo:** decisional
- **Descripción:** Caos se guardaba solo como tipo asignado, sin conservar ningún tipo concreto. El usuario decidió que cada criatura de Caos se crea con un tipo concreto que ya no cambia.
- **Impacto:** REQ-010, ya corregido, y REQ-036 a REQ-038, añadidos.
- **Estado:** descartado

### SUP-004 Tipos elementales definidos por la especie

- **Tipo:** decisional
- **Descripción:** Los tipos elementales pertenecen a la especie de fauna y los comparten todas sus criaturas. Son uno o dos, distintos entre sí y sin orden de importancia; si uno es Caos, es el único. La flora no tiene tipo elemental.
- **Impacto:** REQ-009, REQ-010, REQ-016 y REQ-033 a REQ-035.
- **Estado:** validado

### SUP-005 Valores base y valores propios

- **Tipo:** decisional
- **Descripción:** La especie de fauna define valores base y cada criatura tiene los suyos, que pueden diferir sin límite de desviación. Cómo se obtienen unos a partir de otros es regla de juego.
- **Impacto:** REQ-015 y REQ-018.
- **Estado:** validado

### SUP-006 Límites numéricos de combate

- **Tipo:** decisional
- **Descripción:** La vida, el ataque y la defensa son enteros; la vida máxima mínima es 1, la vida actual mínima es 0, y el ataque y la defensa mínimos son 0. No se fija un máximo de juego. Los límites de la velocidad se recogen en SUP-013.
- **Impacto:** REQ-011 a REQ-015.
- **Estado:** validado

### SUP-007 Formato del porcentaje de estudio

- **Tipo:** decisional
- **Descripción:** El porcentaje de estudio es un número entero.
- **Impacto:** REQ-021.
- **Estado:** validado

### SUP-008 Pistas y nivel independientes

- **Tipo:** decisional
- **Descripción:** El registro de pistas encontradas se mantiene junto a los niveles y no se restringe qué niveles pueden tener pistas.
- **Impacto:** REQ-023 a REQ-025. Si encontrar una pista debiera implicar un nivel mínimo, habría una validación nueva.
- **Estado:** validado

### SUP-009 Datos mínimos de especie y jugador

- **Tipo:** decisional
- **Descripción:** La especie tiene nombre además de identificador. El jugador no tiene nombre: tiene identificador, conocimientos, vínculos y atributos de vida, resistencia, hambre, sed, cansancio y fuerza.
- **Impacto:** REQ-006, REQ-030, REQ-032 y REQ-039 a REQ-043.
- **Estado:** validado

### SUP-010 Punto de partida

- **Tipo:** contextual
- **Descripción:** La feature parte de cero, sin tomar como referencia versiones previas del código que pueda haber en el historial. Es el valor por defecto comunicado al usuario, que no respondió a este punto.
- **Impacto:** Ningún requisito depende de él. Si se quiere recuperar código previo, deberá contrastarse con estos requisitos.
- **Estado:** pendiente

### SUP-011 Llegar a 100 no cambia el nivel

- **Tipo:** decisional
- **Descripción:** Que el porcentaje de estudio llegue a 100 no cambia por sí solo el nivel a "estudiada". Esa transición corresponde a la feature de estudio.
- **Impacto:** REQ-021. Si el cambio debe ser automático, 100 dejaría de ser válido en el nivel "en estudio".
- **Estado:** validado

### SUP-012 Porcentaje exclusivo de "en estudio"

- **Tipo:** decisional
- **Descripción:** Los niveles desconocida, avistada y estudiada no admiten porcentaje; solo lo tiene "en estudio".
- **Impacto:** REQ-022.
- **Estado:** validado

### SUP-013 Límites de la velocidad

- **Tipo:** decisional
- **Descripción:** La velocidad sigue los mismos límites que el ataque y la defensa: entero, mínimo 0 y sin máximo fijado.
- **Impacto:** REQ-011, REQ-014 y REQ-015.
- **Estado:** validado

### SUP-014 Tipo concreto exclusivo de Caos

- **Tipo:** decisional
- **Descripción:** Solo las criaturas de especies de tipo Caos tienen tipo concreto; indicarlo en cualquier otra es un error.
- **Impacto:** REQ-038.
- **Estado:** validado

## Preguntas abiertas

- ¿Qué tipos elementales se añadirán o quitarán? Se definirá en el análisis posterior anunciado por el usuario.
- ¿En qué unidad de peso se expresa la fuerza del jugador? A resolver en la feature de inventario; mientras tanto es un entero sin unidad.
- Cuando se incorporen las secciones de "en estudio", ¿qué relación tendrán sus porcentajes con el porcentaje único por especie actual? A resolver en esa feature.
