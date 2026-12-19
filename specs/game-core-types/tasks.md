# Tareas: game-core-types

Estado: aprobado
Revisión: 2
Basado en: requirements@2, design@1

## Resumen

El trabajo avanza de los tipos sin dependencias a los que los usan: validación, valores, especie, criatura, pista, conocimiento, jugador y vínculo. Los componentes con más reglas se reparten en dos o tres tareas, y una última comprueba la independencia del módulo completo.

## Tareas

### [ ] TASK-001 Módulo game-core y validación común

- **Cubre:** REQ-002, REQ-003, REQ-006, NFR-001, DEC-001, DEC-002, DEC-003, ALT-001
- **Componente:** validacion | por definir (analista técnico)
- **Depende de:** -
- **Alcance:** crear el módulo `game-core`, sin dependencias externas, con la forma común del rechazo y las comprobaciones compartidas de texto obligatorio, dato presente e intervalo numérico.
- **Hecho cuando:** el módulo y sus pruebas se ejecutan sin el motor de render ni el NPC AI, se ha comprobado antes de crearlo que la versión de .NET elegida es compatible con la versión de Unity prevista, 6.7 (6000.7.1f1), y toda comprobación fallida produce un rechazo que identifica el dato inválido.
- **Pruebas automáticas:**
  - Texto ausente, vacío o formado solo por espacios: se rechaza e identifica el dato comprobado.
  - Texto con contenido: se acepta.
  - Dato obligatorio ausente: se rechaza e identifica ese dato.
  - Número igual al mínimo o al máximo del intervalo: se acepta.
  - Número una unidad por debajo del mínimo o por encima del máximo: se rechaza e identifica el dato.
  - Intervalo sin máximo: se acepta un número muy superior al mínimo.
- **Prueba manual:**
  1. Contrastar la versión de .NET del módulo con las que admite Unity 6.7 (6000.7.1f1), la versión prevista: son compatibles.
  2. Revisar las dependencias declaradas del módulo: no aparecen ni el motor de render ni el NPC AI.

### [ ] TASK-002 Conjunto de tipos elementales

- **Cubre:** REQ-007, REQ-008, NFR-002, DEC-006
- **Componente:** tipos-elementales | por definir (analista técnico)
- **Depende de:** TASK-001
- **Alcance:** definir en un solo lugar los seis tipos elementales, permitir consultar si un tipo pertenece al conjunto y si es especial, y permitir que las pruebas usen un conjunto ampliado.
- **Hecho cuando:** el conjunto del juego contiene exactamente los seis tipos, solo Caos es especial, y una prueba puede trabajar con un tipo adicional sin alterar el conjunto del juego.
- **Pruebas automáticas:**
  - Consultar el conjunto del juego: contiene Fuego, Agua, Planta, Hielo, Veneno y Caos, y ninguno más.
  - Consultar cuáles son especiales: solo Caos.
  - Comprobar un tipo ajeno al conjunto: consta como no perteneciente.
  - Usar un conjunto de prueba con un tipo no especial añadido: ese tipo pertenece al conjunto de prueba y el del juego sigue teniendo seis.
- **Prueba manual:** No aplica: no hay interfaz de usuario y las pruebas automáticas cubren todas las consultas.

### [ ] TASK-003 Combinaciones de tipos elementales

- **Cubre:** REQ-007, REQ-009, REQ-033, REQ-034, REQ-035, NFR-002, DEC-004, DEC-006, ALT-004
- **Componente:** tipos-elementales | por definir (analista técnico)
- **Depende de:** TASK-002
- **Alcance:** representar una combinación válida de uno o dos tipos elementales, comparable por contenido y sin orden.
- **Hecho cuando:** solo pueden existir combinaciones de uno o dos tipos distintos del conjunto, con Caos siempre como único tipo, y cada rechazo identifica los tipos elementales como dato inválido.
- **Pruebas automáticas:**
  - Solo Hielo, solo Caos, o Fuego y Veneno: se aceptan y conservan sus tipos.
  - Ningún tipo: se rechaza.
  - Fuego, Agua y Planta: se rechaza.
  - Agua y Agua: se rechaza.
  - Caos y Fuego, en cualquier orden: se rechaza.
  - Un tipo ajeno al conjunto: se rechaza.
  - Comparar Fuego y Agua con Agua y Fuego: son iguales.
  - Comparar Fuego y Agua con Fuego e Hielo: son distintas.
- **Prueba manual:** No aplica: no hay interfaz de usuario y las pruebas automáticas cubren todas las combinaciones relevantes.

### [ ] TASK-004 Atributos de combate

- **Cubre:** REQ-003, REQ-011, REQ-012, REQ-013, REQ-014, DEC-002, DEC-003, DEC-005, ALT-001
- **Componente:** atributos-combate | por definir (analista técnico)
- **Depende de:** TASK-001
- **Alcance:** representar vida actual, vida máxima, ataque, defensa y velocidad como un valor que se sustituye entero, y ser el único lugar que define sus límites, de forma que la especie pueda usarlos después.
- **Hecho cuando:** se cumplen los criterios de aceptación de REQ-011 a REQ-014 y el de REQ-003, y los atributos creados no pueden modificarse por partes.
- **Pruebas automáticas:**
  - Vida 30 de 50, ataque 12, defensa 8 y velocidad 10: se aceptan y se consultan con esos valores.
  - Falta cada uno de los cinco valores, uno por caso: se rechazan e identifican el que falta.
  - Vida máxima 0: se rechaza; vida máxima 1 con los demás datos válidos: se acepta.
  - Vida máxima 50 con vida actual -1 o 51: se rechaza e identifica la vida actual.
  - Vida máxima 50 con vida actual 0 o 50: se acepta.
  - Ataque, defensa o velocidad en -1, uno por caso: se rechaza e identifica ese dato.
  - Ataque, defensa y velocidad en 0: se aceptan.
  - Varios datos inválidos a la vez: se rechazan e identifican uno de ellos.
  - Dos grupos con los mismos valores: son iguales.
- **Prueba manual:** No aplica: no hay interfaz de usuario y las pruebas automáticas cubren los límites.

### [ ] TASK-005 Especie: identidad, nombre y categoría

- **Cubre:** REQ-001, REQ-002, REQ-005, REQ-006, DEC-002, DEC-004, DEC-007, ALT-001
- **Componente:** especie | por definir (analista técnico)
- **Depende de:** TASK-001
- **Alcance:** crear la especie con identificador, nombre y categoría, y dejar disponible la de flora; la de fauna se completa en TASK-006.
- **Hecho cuando:** se puede crear una especie de flora con datos válidos, se cumplen para la especie los criterios de REQ-001, REQ-002 y REQ-006, y se rechaza toda categoría ausente o ajena a fauna y flora.
- **Pruebas automáticas:**
  - Especie de flora con identificador y nombre válidos: se acepta y conserva sus datos y su categoría.
  - Identificador ausente, vacío o solo con espacios: se rechaza e identifica el identificador.
  - Nombre ausente, vacío o solo con espacios: se rechaza e identifica el nombre.
  - Categoría ausente o distinta de fauna y flora: se rechaza e identifica la categoría.
  - Dos especies con el mismo identificador y distinto nombre: son la misma.
  - Dos especies con distinto identificador y los demás datos iguales: son distintas.
- **Prueba manual:** No aplica: no hay interfaz de usuario y las pruebas automáticas cubren los criterios.

### [ ] TASK-006 Especie: datos según la categoría

- **Cubre:** REQ-005, REQ-007, REQ-009, REQ-015, REQ-016, REQ-033, REQ-035, NFR-002, DEC-002, DEC-006, DEC-007, ALT-003, ALT-004
- **Componente:** especie | por definir (analista técnico)
- **Depende de:** TASK-003, TASK-004, TASK-005
- **Alcance:** exigir tipos elementales y valores base a la especie de fauna, e impedirlos en la de flora, usando las combinaciones de `tipos-elementales` y los límites de `atributos-combate`.
- **Hecho cuando:** se cumplen los criterios de aceptación de REQ-005, REQ-009, REQ-015, REQ-016, REQ-033, REQ-035 y NFR-002, y la especie no nombra ningún tipo elemental concreto.
- **Pruebas automáticas:**
  - Fauna de tipo Hielo con valores base 50, 12, 8 y 10: se acepta y conserva categoría, tipo y valores.
  - Fauna de tipos Fuego y Veneno, o solo de tipo Caos: se acepta y conserva sus tipos.
  - Fauna sin tipos, con tres tipos, con Agua y Agua, con Caos y Fuego o con un tipo ajeno al conjunto: se rechaza e identifica los tipos elementales.
  - Fauna a la que le falta cada uno de los cuatro valores base, uno por caso: se rechaza e identifica el que falta.
  - Fauna con vida máxima base 0, o con ataque, defensa o velocidad base -1: se rechaza e identifica ese dato.
  - Fauna con vida máxima base 1 y los otros tres valores base en 0: se acepta.
  - Flora sin tipos ni valores base: se acepta.
  - Flora con tipo Planta, o con ataque base 5: se rechaza e identifica el dato que sobra.
  - Fauna con un tipo no especial de un conjunto de prueba ampliado, solo o combinado con otro no especial: se acepta.
- **Prueba manual:**
  1. Revisar la definición de la especie: no menciona tipos elementales concretos, solo consulta a `tipos-elementales`.

### [ ] TASK-007 Criatura: identidad, especie y atributos propios

- **Cubre:** REQ-001, REQ-002, REQ-004, REQ-010, REQ-017, REQ-018, DEC-002, DEC-004, DEC-005, DEC-008, ALT-001, ALT-002, ALT-005
- **Componente:** criatura | por definir (analista técnico)
- **Depende de:** TASK-006
- **Alcance:** crear la criatura con identificador, especie de fauna y atributos de combate propios que pueden sustituirse; el tipo concreto de Caos se añade en TASK-008.
- **Hecho cuando:** se cumplen los criterios de aceptación de REQ-001, REQ-017 y REQ-018, los de REQ-002 para la criatura y los de REQ-010 para las especies que no son de Caos.
- **Pruebas automáticas:**
  - Criatura de una especie de fauna con datos válidos: se acepta y conserva su especie.
  - Identificador ausente, vacío o solo con espacios: se rechaza e identifica el identificador.
  - Especie de flora o especie ausente: se rechaza e identifica la especie.
  - Dos representaciones de "c-1" con distinta vida actual: son la misma criatura.
  - "c-1" y "c-2" con la misma especie y atributos: son distintas.
  - Especie con ataque base 12 y velocidad base 10, criatura con ataque 14 y velocidad 9: se acepta y conserva 14 y 9.
  - Cambiar la vida actual de una de dos criaturas de la misma especie: no cambian la otra ni los valores base.
  - Intentar cambiar a una vida actual mayor que la máxima: se rechaza y la criatura conserva todos sus atributos previos.
  - Especie de tipo Veneno, o de tipos Agua y Hielo: al consultar los tipos de la criatura se obtienen exactamente los de su especie.
- **Prueba manual:** No aplica: no hay interfaz de usuario y las pruebas automáticas cubren los criterios.

### [ ] TASK-008 Criatura: tipo concreto de Caos

- **Cubre:** REQ-010, REQ-036, REQ-037, REQ-038, DEC-002, DEC-006, DEC-008, ALT-005, ALT-011
- **Componente:** criatura | por definir (analista técnico)
- **Depende de:** TASK-007
- **Alcance:** exigir un tipo concreto no especial a las criaturas de especies de Caos, fijarlo al crearlas e impedirlo en las demás.
- **Hecho cuando:** se cumplen los criterios de aceptación de REQ-010, REQ-036, REQ-037 y REQ-038, y la criatura no nombra ningún tipo elemental concreto.
- **Pruebas automáticas:**
  - Especie de Caos con tipo concreto Planta: se acepta y el tipo concreto consultado es Planta.
  - Especie de Caos con tipo concreto Agua: los tipos elementales consultados son solo Caos y el tipo concreto se obtiene aparte.
  - Especie de Caos sin tipo concreto, con tipo concreto Caos o con uno ajeno al conjunto: se rechaza e identifica el tipo concreto.
  - Dos criaturas de la misma especie de Caos con tipos concretos Fuego e Hielo: se aceptan y cada una conserva el suyo.
  - Especie de Agua con tipo concreto Fuego: se rechaza e identifica el tipo concreto.
  - Especie de Agua sin tipo concreto: se acepta.
  - Criatura con tipo concreto Fuego a la que se le cambian los atributos: su tipo concreto sigue siendo Fuego.
- **Prueba manual:**
  1. Revisar las operaciones que ofrece la criatura: ninguna permite cambiar el tipo concreto después de crearla.
  2. Revisar la definición de la criatura: no menciona tipos elementales concretos.

### [ ] TASK-009 Pista

- **Cubre:** REQ-001, REQ-002, REQ-019, DEC-002, DEC-004, DEC-007, ALT-001
- **Componente:** pista | por definir (analista técnico)
- **Depende de:** TASK-006
- **Alcance:** crear la pista con identificador y una especie asociada, de fauna o de flora.
- **Hecho cuando:** se cumplen los criterios de aceptación de REQ-019 y, para la pista, los de REQ-001 y REQ-002.
- **Pruebas automáticas:**
  - Pista de una especie de fauna y pista de una de flora: se aceptan y conservan su especie.
  - Especie ausente: se rechaza e identifica la especie.
  - Identificador ausente, vacío o solo con espacios: se rechaza e identifica el identificador.
  - Dos pistas con el mismo identificador: son la misma; con distinto identificador y la misma especie: son distintas.
- **Prueba manual:** No aplica: no hay interfaz de usuario y las pruebas automáticas cubren los criterios.

### [ ] TASK-010 Conocimiento: nivel y porcentaje de estudio

- **Cubre:** REQ-004, REQ-020, REQ-021, REQ-022, DEC-002, DEC-007, DEC-010, ALT-001, ALT-002, ALT-006
- **Componente:** conocimiento | por definir (analista técnico)
- **Depende de:** TASK-006
- **Alcance:** representar el conocimiento de una especie con sus cuatro niveles ordenados y su porcentaje de estudio, que se validan y cambian juntos.
- **Hecho cuando:** se cumplen los criterios de aceptación de REQ-020, REQ-021 y REQ-022, y un cambio rechazado conserva el nivel y el porcentaje previos.
- **Pruebas automáticas:**
  - Ordenar los niveles: desconocida, avistada, en estudio, estudiada.
  - Conocimiento de una especie de fauna y de una de flora: ambos se aceptan.
  - Nivel ajeno a los cuatro: se rechaza e identifica el nivel.
  - "En estudio" con 0, 55 o 100: se acepta y el nivel sigue siendo "en estudio".
  - "En estudio" con -1, con 101 o sin porcentaje: se rechaza e identifica el porcentaje.
  - Desconocida, avistada o estudiada con porcentaje 50: se rechaza e identifica el porcentaje.
  - Desconocida, avistada o estudiada sin porcentaje: se acepta.
  - Cambiar un conocimiento de "en estudio" al 20 % a estudiada con porcentaje 50: se rechaza y sigue "en estudio" al 20 %.
  - Cambiar un conocimiento de "en estudio" al 20 % a estudiada sin porcentaje: se acepta y ya no tiene porcentaje.
- **Prueba manual:** No aplica: no hay interfaz de usuario y las pruebas automáticas cubren niveles y límites.

### [ ] TASK-011 Conocimiento: registro de pistas encontradas

- **Cubre:** REQ-004, REQ-023, REQ-024, REQ-025, DEC-002, DEC-004, DEC-010, ALT-002, ALT-007, ALT-008
- **Componente:** conocimiento | por definir (analista técnico)
- **Depende de:** TASK-009, TASK-010
- **Alcance:** registrar en el conocimiento las pistas encontradas de su especie, sin repetirlas y sin afectar al nivel ni al porcentaje.
- **Hecho cuando:** se cumplen los criterios de aceptación de REQ-023, REQ-024 y REQ-025.
- **Pruebas automáticas:**
  - Registrar dos pistas distintas en un conocimiento sin pistas: el registro contiene exactamente esas dos.
  - Registrar una pista en un conocimiento "en estudio" al 20 %: el nivel y el porcentaje no cambian.
  - Registrar de nuevo "p-1": se acepta sin efecto y el registro contiene una sola pista.
  - Registrar una pista de la especie B en el conocimiento de la especie A: se rechaza, identifica la pista y el registro no cambia.
- **Prueba manual:** No aplica: no hay interfaz de usuario y las pruebas automáticas cubren los criterios.

### [ ] TASK-012 Atributos del jugador

- **Cubre:** REQ-003, REQ-039, REQ-040, REQ-041, REQ-042, REQ-043, DEC-002, DEC-003, DEC-005, ALT-001
- **Componente:** atributos-jugador | por definir (analista técnico)
- **Depende de:** TASK-001
- **Alcance:** representar los ocho atributos del jugador, con sus límites, como un valor que se sustituye entero.
- **Hecho cuando:** se cumplen los criterios de aceptación de REQ-040 a REQ-043, los ocho valores de REQ-039 se exigen y se consultan sin cambios, y los atributos creados no pueden modificarse por partes.
- **Pruebas automáticas:**
  - Vida 80 de 100, resistencia 40 de 60, hambre 10, sed 20, cansancio 30 y fuerza 25: se aceptan y se consultan con esos valores.
  - Falta cada uno de los ocho atributos, uno por caso: se rechazan e identifican el que falta.
  - Vida máxima 0 o resistencia máxima 0: se rechazan e identifican ese dato; ambas en 1 con los demás datos válidos: se aceptan.
  - Vida máxima 100 con vida actual -1 o 101: se rechazan e identifican la vida actual.
  - Resistencia máxima 60 con resistencia actual -1 o 61: se rechazan e identifican la resistencia actual.
  - Ambos valores actuales en 0, o iguales a su máximo: se aceptan.
  - Hambre, sed o cansancio en -1 o 101, uno por caso: se rechazan e identifican cuál es.
  - Hambre, sed y cansancio en 0, o en 100: se aceptan.
  - Fuerza -1: se rechazan e identifican la fuerza; fuerza 0: se aceptan.
  - Dos grupos con los mismos valores: son iguales.
- **Prueba manual:** No aplica: no hay interfaz de usuario y las pruebas automáticas cubren los límites.

### [ ] TASK-013 Jugador: identidad y atributos

- **Cubre:** REQ-001, REQ-002, REQ-004, REQ-039, DEC-002, DEC-004, DEC-005, ALT-001, ALT-002
- **Componente:** jugador | por definir (analista técnico)
- **Depende de:** TASK-012
- **Alcance:** crear el jugador con identificador y atributos obligatorios, y permitir sustituir sus atributos por otros válidos.
- **Hecho cuando:** se cumplen los criterios de aceptación de REQ-039 y, para el jugador, los de REQ-001 y REQ-002, y un cambio de atributos rechazado conserva los previos.
- **Pruebas automáticas:**
  - Jugador con identificador y atributos válidos: se acepta y conserva sus atributos.
  - Identificador ausente, vacío o solo con espacios: se rechaza e identifica el identificador.
  - Atributos ausentes: se rechaza e identifica los atributos.
  - Dos jugadores con el mismo identificador y distintos atributos: son el mismo; con distinto identificador y los mismos atributos: son distintos.
  - Cambiar el hambre de 10 a 50: se acepta y los demás atributos no cambian.
  - Intentar cambiar el hambre de 10 a 101: se rechaza y el jugador conserva todos sus atributos previos.
- **Prueba manual:** No aplica: no hay interfaz de usuario y las pruebas automáticas cubren los criterios.

### [ ] TASK-014 Jugador: conocimientos por especie

- **Cubre:** REQ-030, REQ-031, DEC-004, DEC-009, ALT-009, ALT-010
- **Componente:** jugador | por definir (analista técnico)
- **Depende de:** TASK-011, TASK-013
- **Alcance:** mantener en el jugador como máximo un conocimiento por especie y responder a la consulta de cualquier especie, registrada o no.
- **Hecho cuando:** se cumplen los criterios de aceptación de REQ-030 y REQ-031, y consultar una especie no registrada no añade nada al jugador.
- **Pruebas automáticas:**
  - Añadir un conocimiento de la especie B a un jugador que tiene el de la especie A: tiene ambos.
  - Añadir otro conocimiento de la especie A: se rechaza, identifica el conocimiento y el existente se conserva sin cambios.
  - Consultar una especie registrada: devuelve su conocimiento con su nivel, porcentaje y pistas.
  - Consultar cualquier especie en un jugador recién creado: nivel desconocida y sin pistas, y el jugador sigue sin conocimientos registrados.
  - Añadir un conocimiento de la especie A después de haberla consultado sin registro: se acepta.
- **Prueba manual:** No aplica: no hay interfaz de usuario y las pruebas automáticas cubren los criterios.

### [ ] TASK-015 Vínculo

- **Cubre:** REQ-004, REQ-026, REQ-027, REQ-028, REQ-029, DEC-002, DEC-009, DEC-010, ALT-001, ALT-002
- **Componente:** vinculo | por definir (analista técnico)
- **Depende de:** TASK-007, TASK-013
- **Alcance:** relacionar un jugador con una criatura individual mediante un valor y un estado de domesticación que cambian por separado.
- **Hecho cuando:** se cumplen los criterios de aceptación de REQ-004, REQ-027, REQ-028 y REQ-029, y se rechaza el vínculo sin jugador o sin criatura.
- **Pruebas automáticas:**
  - Vínculo con jugador, criatura, valor y estado válidos: se acepta e identifica a ambos.
  - Jugador ausente o criatura ausente: se rechaza e identifica el que falta.
  - Valor 0 o 100: se acepta; valor -1 o 101: se rechaza e identifica el valor.
  - Estado salvaje o domesticada: se acepta; estado ausente o distinto: se rechaza e identifica el estado.
  - Vínculo salvaje cuyo valor pasa a 100: se acepta y sigue salvaje.
  - Vínculo nuevo con valor 0 y estado domesticada: se acepta.
  - Cambiar el estado de un vínculo con valor 40: el valor sigue siendo 40.
  - Intentar cambiar el valor de 40 a 101: se rechaza y sigue siendo 40.
- **Prueba manual:** No aplica: no hay interfaz de usuario y las pruebas automáticas cubren los criterios.

### [ ] TASK-016 Jugador: vínculos por criatura

- **Cubre:** REQ-026, REQ-032, DEC-004, DEC-009, ALT-009
- **Componente:** jugador | por definir (analista técnico)
- **Depende de:** TASK-015
- **Alcance:** mantener en el jugador como máximo un vínculo por criatura y admitir solo aquellos en los que él es el jugador vinculado.
- **Hecho cuando:** se cumplen los criterios de aceptación de REQ-026 y REQ-032, y se rechaza un vínculo de otro jugador.
- **Pruebas automáticas:**
  - Jugador recién creado: no tiene vínculos.
  - Añadir un vínculo con "c-2" a un jugador que tiene uno con "c-1": tiene ambos.
  - Añadir otro vínculo con "c-1": se rechaza, identifica el vínculo y el existente se conserva sin cambios.
  - Añadir un vínculo cuyo jugador es otro: se rechaza, identifica el dato inválido y los vínculos del jugador no cambian.
  - Cambiar el valor de uno de dos vínculos con criaturas de la misma especie: el otro no cambia.
- **Prueba manual:** No aplica: no hay interfaz de usuario y las pruebas automáticas cubren los criterios.

### [ ] TASK-017 Independencia del módulo completo

- **Cubre:** NFR-001, DEC-001
- **Componente:** game-core (módulo completo: requisito transversal a todos sus componentes) | por definir (analista técnico)
- **Depende de:** TASK-008, TASK-014, TASK-016
- **Alcance:** comprobar que el módulo terminado no depende del motor de render ni del NPC AI y que todos los criterios funcionales pueden ejecutarse sin ellos.
- **Hecho cuando:** se cumple el criterio de aceptación de NFR-001: en un entorno sin el motor de render ni el NPC AI se ejecuta el 100 % de las comprobaciones funcionales, con 0 dependencias de ambos.
- **Pruebas automáticas:**
  - Comprobar las dependencias del módulo: 0 del motor de render y 0 del NPC AI.
  - Ejecutar todas las pruebas de TASK-001 a TASK-016 en un entorno sin ninguno de los dos: se ejecutan todas, ninguna se omite y todas pasan.
- **Prueba manual:**
  1. Recorrer los criterios de aceptación de REQ-001 a REQ-043 y localizar la prueba de cada uno: todos tienen una, salvo lo que se verifica por revisión manual en su tarea.

## Cobertura

| Requisito | Tareas |
|---|---|
| REQ-001 | TASK-005, TASK-007, TASK-009, TASK-013 |
| REQ-002 | TASK-001, TASK-005, TASK-007, TASK-009, TASK-013 |
| REQ-003 | TASK-001, TASK-004, TASK-012 |
| REQ-004 | TASK-007, TASK-010, TASK-011, TASK-013, TASK-015 |
| REQ-005 | TASK-005, TASK-006 |
| REQ-006 | TASK-001, TASK-005 |
| REQ-007 | TASK-002, TASK-003, TASK-006 |
| REQ-008 | TASK-002 |
| REQ-009 | TASK-003, TASK-006 |
| REQ-010 | TASK-007, TASK-008 |
| REQ-011 | TASK-004 |
| REQ-012 | TASK-004 |
| REQ-013 | TASK-004 |
| REQ-014 | TASK-004 |
| REQ-015 | TASK-006 |
| REQ-016 | TASK-006 |
| REQ-017 | TASK-007 |
| REQ-018 | TASK-007 |
| REQ-019 | TASK-009 |
| REQ-020 | TASK-010 |
| REQ-021 | TASK-010 |
| REQ-022 | TASK-010 |
| REQ-023 | TASK-011 |
| REQ-024 | TASK-011 |
| REQ-025 | TASK-011 |
| REQ-026 | TASK-015, TASK-016 |
| REQ-027 | TASK-015 |
| REQ-028 | TASK-015 |
| REQ-029 | TASK-015 |
| REQ-030 | TASK-014 |
| REQ-031 | TASK-014 |
| REQ-032 | TASK-016 |
| REQ-033 | TASK-003, TASK-006 |
| REQ-034 | TASK-003 |
| REQ-035 | TASK-003, TASK-006 |
| REQ-036 | TASK-008 |
| REQ-037 | TASK-008 |
| REQ-038 | TASK-008 |
| REQ-039 | TASK-012, TASK-013 |
| REQ-040 | TASK-012 |
| REQ-041 | TASK-012 |
| REQ-042 | TASK-012 |
| REQ-043 | TASK-012 |
| NFR-001 | TASK-001, TASK-017 |
| NFR-002 | TASK-002, TASK-003, TASK-006 |
