# Ejemplos: game-core-types - game-core

## DomainValidationException

**Ruta:** `src/game-core/Validation/DomainValidationException.cs`
**Para qué sirve:** Es el rechazo común del core. Indica en `InvalidData` qué dato no es válido.

```csharp
using System;
using GameCore.Validation;

try
{
    Guard.RequiredText("   ", "nombre");
}
catch (DomainValidationException error)
{
    Console.WriteLine(error.InvalidData); // nombre
    Console.WriteLine(error.Message);
}
```

**Notas:** Cada rechazo identifica un solo dato: el primero que se detecta.

## Guard

**Ruta:** `src/game-core/Validation/Guard.cs`
**Para qué sirve:** Comprueba textos obligatorios, datos presentes e intervalos numéricos. Devuelve el valor si es válido.

```csharp
using GameCore.Validation;

string nombre = Guard.RequiredText("Lobo", "nombre");

int? entrada = 8;
int defensa = Guard.Required(entrada, "defensa");

int hambre = Guard.InRange(10, "hambre", min: 0, max: 100);
int ataque = Guard.InRange(12, "ataque", min: 0); // sin máximo
```

**Notas:** Lanza `DomainValidationException` si la comprobación falla. Los límites del intervalo están incluidos.

## ElementType

**Ruta:** `src/game-core/Elements/ElementType.cs`
**Para qué sirve:** Representa un tipo elemental: su nombre y si es especial. Dos tipos con los mismos datos son iguales.

```csharp
using GameCore.Elements;

var tipo = new ElementType("Prueba"); // no especial

Console.WriteLine(tipo.Name);      // Prueba
Console.WriteLine(tipo.IsSpecial); // False
```

**Notas:** Lanza `DomainValidationException` (`nombre`) si el nombre falta o está en blanco. Los tipos del juego ya están definidos en `ElementTypeSet`.

## ElementTypeSet

**Ruta:** `src/game-core/Elements/ElementTypeSet.cs`
**Para qué sirve:** Es el conjunto de tipos elementales. Permite saber si un tipo pertenece a él y si es especial.

```csharp
using System.Linq;
using GameCore.Elements;

ElementTypeSet juego = ElementTypeSet.Game; // Fuego, Agua, Planta, Hielo, Veneno y Caos

bool pertenece = juego.Contains(ElementTypeSet.Fire);  // true
bool especial = juego.IsSpecial(ElementTypeSet.Chaos); // true

// Un conjunto ampliado no altera el del juego.
var ampliado = new ElementTypeSet(juego.Types.Append(new ElementType("Prueba")));
```

**Notas:** El conjunto no se puede modificar una vez creado y descarta tipos repetidos. Un tipo ajeno no pertenece ni consta como especial.

## ElementTypeCombination

**Ruta:** `src/game-core/Elements/ElementTypeCombination.cs`
**Para qué sirve:** Representa los tipos elementales de algo: uno o dos tipos distintos de un conjunto. El orden no importa al compararlas.

```csharp
using GameCore.Elements;

var juego = ElementTypeSet.Game;

var hielo = new ElementTypeCombination(juego, ElementTypeSet.Ice);
var fuegoAgua = new ElementTypeCombination(juego, ElementTypeSet.Fire, ElementTypeSet.Water);
var aguaFuego = new ElementTypeCombination(juego, ElementTypeSet.Water, ElementTypeSet.Fire);

bool iguales = fuegoAgua == aguaFuego;    // true
int cuantos = fuegoAgua.Types.Count;      // 2
```

**Notas:** Lanza `DomainValidationException` (`tipos elementales`) si no hay tipos, hay más de dos, se repiten, alguno es ajeno al conjunto o un tipo especial (Caos) va acompañado.

## CombatAttributes

**Ruta:** `src/game-core/Combat/CombatAttributes.cs`
**Para qué sirve:** Agrupa la vida actual, la vida máxima, el ataque, la defensa y la velocidad. Para cambiar un valor se crea un grupo nuevo completo.

```csharp
using GameCore.Combat;

var atributos = new CombatAttributes(currentHealth: 30, maxHealth: 50, attack: 12, defense: 8, speed: 10);

// Cambiar la vida actual: se sustituye el grupo entero.
var heridos = new CombatAttributes(20, atributos.MaxHealth, atributos.Attack, atributos.Defense, atributos.Speed);

bool iguales = atributos == heridos; // False
```

**Notas:** Lanza `DomainValidationException` si falta un valor, la vida máxima es menor que 1, la vida actual no está entre 0 y la máxima, o el ataque, la defensa o la velocidad son negativos. `InvalidData` indica uno de ellos: `vida actual`, `vida máxima`, `ataque`, `defensa` o `velocidad`.

## Species

**Ruta:** `src/game-core/SpeciesModel/Species.cs`
**Para qué sirve:** Representa una especie con identificador, nombre y categoría (`SpeciesCategory.Fauna` o `SpeciesCategory.Flora`). La fauna tiene además tipos elementales y valores base. Dos especies con el mismo identificador son la misma.

```csharp
using GameCore.Elements;
using GameCore.SpeciesModel;

var tipos = new ElementTypeCombination(ElementTypeSet.Game, ElementTypeSet.Ice);
var valores = new BaseValues(maxHealth: 50, attack: 12, defense: 8, speed: 10);
var lobo = new Species("e-2", "Lobo", SpeciesCategory.Fauna, tipos, valores);

int ataqueBase = lobo.BaseValues!.Attack; // 12

var helecho = new Species("e-1", "Helecho", SpeciesCategory.Flora); // sin tipos ni valores base
var otroNombre = new Species("e-1", "Helecho real", SpeciesCategory.Flora);

bool misma = helecho == otroNombre; // True
```

**Notas:** Lanza `DomainValidationException` si el identificador o el nombre faltan o están en blanco (`identificador`, `nombre`), si la categoría falta o no es fauna ni flora (`categoría`), si a la fauna le faltan los tipos o los valores base, o si la flora incluye alguno (`tipos elementales`, `valores base`). En la flora, `ElementTypes` y `BaseValues` son nulos.

## BaseValues

**Ruta:** `src/game-core/SpeciesModel/BaseValues.cs`
**Para qué sirve:** Agrupa los valores base de combate de una especie de fauna: vida máxima, ataque, defensa y velocidad. Dos grupos con los mismos valores son iguales.

```csharp
using GameCore.SpeciesModel;

var valores = new BaseValues(maxHealth: 50, attack: 12, defense: 8, speed: 10);
```

**Notas:** Tiene los mismos límites que `CombatAttributes`: lanza `DomainValidationException` si falta un valor, la vida máxima es menor que 1, o el ataque, la defensa o la velocidad son negativos. `InvalidData` indica uno de ellos: `vida máxima`, `ataque`, `defensa` o `velocidad`.

## Creature

**Ruta:** `src/game-core/Creatures/Creature.cs`
**Para qué sirve:** Representa un individuo de una especie de fauna, con atributos de combate propios. Las de especies de Caos tienen además un tipo concreto. Dos criaturas con el mismo identificador son la misma.

```csharp
using GameCore.Combat;
using GameCore.Creatures;
using GameCore.Elements;
using GameCore.SpeciesModel;

var lobo = new Species(
    "e-2", "Lobo", SpeciesCategory.Fauna,
    new ElementTypeCombination(ElementTypeSet.Game, ElementTypeSet.Ice),
    new BaseValues(maxHealth: 50, attack: 12, defense: 8, speed: 10));

var criatura = new Creature("c-1", lobo, new CombatAttributes(50, 50, 14, 8, 9));

ElementTypeCombination tipos = criatura.ElementTypes; // los de la especie: Hielo

// Cambiar un valor: se sustituye el grupo entero.
var actuales = criatura.Attributes;
criatura.ChangeAttributes(new CombatAttributes(
    20, actuales.MaxHealth, actuales.Attack, actuales.Defense, actuales.Speed));

// Especie de Caos: el tipo concreto es obligatorio y no se puede cambiar después.
var sombra = new Species(
    "e-3", "Sombra", SpeciesCategory.Fauna,
    new ElementTypeCombination(ElementTypeSet.Game, ElementTypeSet.Chaos),
    new BaseValues(maxHealth: 50, attack: 12, defense: 8, speed: 10));

var deCaos = new Creature("c-2", sombra, new CombatAttributes(50, 50, 12, 8, 10), ElementTypeSet.Fire);

ElementType? concreto = deCaos.ConcreteType;        // Fuego
ElementTypeCombination deCaosTipos = deCaos.ElementTypes; // solo Caos
```

**Notas:** Lanza `DomainValidationException` si el identificador falta o está en blanco (`identificador`), si la especie falta o es de flora (`especie`) o si faltan los atributos (`atributos de combate`). Lanza `tipo concreto` si una especie de Caos no lo recibe, o recibe Caos o un tipo ajeno al conjunto, y si otra especie recibe alguno; en ellas `ConcreteType` es nulo. El conjunto es el del juego salvo que se pase otro como quinto argumento (`typeSet`). Un grupo de atributos con valores no válidos se rechaza al crearlo, así que la criatura conserva los anteriores. Los atributos no tienen que coincidir con los valores base de la especie.

## Clue

**Ruta:** `src/game-core/Clues/Clue.cs`
**Para qué sirve:** Representa una pista de una especie, sea de fauna o de flora. Dos pistas con el mismo identificador son la misma.

```csharp
using GameCore.Clues;
using GameCore.SpeciesModel;

var helecho = new Species("e-1", "Helecho", SpeciesCategory.Flora);

var pista = new Clue("p-1", helecho);
var otra = new Clue("p-2", helecho);

Species especie = pista.Species;  // Helecho
bool misma = pista == otra;       // False
```

**Notas:** Lanza `DomainValidationException` si el identificador falta o está en blanco (`identificador`) o si falta la especie (`especie`).

## Knowledge

**Ruta:** `src/game-core/KnowledgeModel/Knowledge.cs`
**Para qué sirve:** Guarda lo que se sabe de una especie: su nivel (`Unknown`, `Sighted`, `Studying` o `Studied`, de menor a mayor), el porcentaje de estudio (solo en estudio) y las pistas encontradas. Nivel y porcentaje cambian a la vez; las pistas no les afectan.

```csharp
using GameCore.Clues;
using GameCore.KnowledgeModel;
using GameCore.SpeciesModel;

var helecho = new Species("e-1", "Helecho", SpeciesCategory.Flora);

var conocimiento = new Knowledge(helecho, KnowledgeLevel.Sighted);

conocimiento.ChangeStudy(KnowledgeLevel.Studying, 20); // en estudio al 20 %
conocimiento.ChangeStudy(KnowledgeLevel.Studied);      // StudyPercentage pasa a ser nulo

bool avanzado = conocimiento.Level > KnowledgeLevel.Sighted; // True

conocimiento.RegisterClue(new Clue("p-1", helecho));
conocimiento.RegisterClue(new Clue("p-1", helecho)); // repetida: sin efecto

int pistas = conocimiento.Clues.Count; // 1
```

**Notas:** Lanza `DomainValidationException` si falta la especie (`especie`), si el nivel falta o no es uno de los cuatro (`nivel`), o si el porcentaje de estudio falta o no está entre 0 y 100 en `Studying`, o se indica en otro nivel (`porcentaje de estudio`). Un cambio rechazado conserva el nivel y el porcentaje previos. Llegar a 100 no cambia el nivel. `RegisterClue` lanza `DomainValidationException` (`pista`) si falta la pista o es de otra especie, y el registro no cambia. `Clues` es de solo lectura y se puede consultar con cualquier nivel.

## PlayerAttributes

**Ruta:** `src/game-core/Players/PlayerAttributes.cs`
**Para qué sirve:** Agrupa los ocho atributos del jugador: vida y resistencia (actual y máxima), hambre, sed, cansancio y fuerza (peso total que puede llevar). Para cambiar un valor se crea un grupo nuevo completo.

```csharp
using GameCore.Players;

var atributos = new PlayerAttributes(
    currentHealth: 80, maxHealth: 100,
    currentStamina: 40, maxStamina: 60,
    hunger: 10, thirst: 20, fatigue: 30,
    strength: 25);

// Cambiar el hambre: se sustituye el grupo entero.
var hambriento = new PlayerAttributes(
    atributos.CurrentHealth, atributos.MaxHealth,
    atributos.CurrentStamina, atributos.MaxStamina,
    50, atributos.Thirst, atributos.Fatigue,
    atributos.Strength);

bool iguales = atributos == hambriento; // False
```

**Notas:** Lanza `DomainValidationException` si falta un valor, la vida o la resistencia máxima son menores que 1, un valor actual no está entre 0 y su máximo, el hambre, la sed o el cansancio no están entre 0 y 100, o la fuerza es negativa. `InvalidData` indica uno de ellos: `vida actual`, `vida máxima`, `resistencia actual`, `resistencia máxima`, `hambre`, `sed`, `cansancio` o `fuerza`.

## Player

**Ruta:** `src/game-core/Players/Player.cs`
**Para qué sirve:** Representa a quien juega, con su identificador, sus atributos, lo que sabe de cada especie (como máximo un conocimiento por especie) y sus vínculos (como máximo uno por criatura). Dos jugadores con el mismo identificador son el mismo.

```csharp
using GameCore.Bonds;
using GameCore.Combat;
using GameCore.Creatures;
using GameCore.Elements;
using GameCore.KnowledgeModel;
using GameCore.Players;
using GameCore.SpeciesModel;

var jugador = new Player("j-1", new PlayerAttributes(80, 100, 40, 60, 10, 20, 30, 25));

// Cambiar el hambre: se sustituye el grupo entero.
var actuales = jugador.Attributes;
jugador.ChangeAttributes(new PlayerAttributes(
    actuales.CurrentHealth, actuales.MaxHealth,
    actuales.CurrentStamina, actuales.MaxStamina,
    50, actuales.Thirst, actuales.Fatigue,
    actuales.Strength));

int hambre = jugador.Attributes.Hunger; // 50

var helecho = new Species("e-1", "Helecho", SpeciesCategory.Flora);

// Sin registro: desconocida y sin pistas. La consulta no añade nada.
var antes = jugador.GetKnowledge(helecho);
KnowledgeLevel nivel = antes.Level;                  // Unknown
int registrados = jugador.RegisteredKnowledge.Count; // 0

jugador.AddKnowledge(new Knowledge(helecho, KnowledgeLevel.Sighted));

// Registrado: los cambios sobre él se conservan.
jugador.GetKnowledge(helecho).ChangeStudy(KnowledgeLevel.Studying, 20);
int? porcentaje = jugador.GetKnowledge(helecho).StudyPercentage; // 20

// Vínculos: el jugador del vínculo debe ser este.
var lobo = new Species(
    "e-2", "Lobo", SpeciesCategory.Fauna,
    new ElementTypeCombination(ElementTypeSet.Game, ElementTypeSet.Ice),
    new BaseValues(maxHealth: 50, attack: 12, defense: 8, speed: 10));
var criatura = new Creature("c-1", lobo, new CombatAttributes(50, 50, 12, 8, 10));

jugador.AddBond(new Bond(jugador, criatura, 40, DomesticationState.Wild));
int vinculos = jugador.RegisteredBonds.Count; // 1
```

**Notas:** Lanza `DomainValidationException` si el identificador falta o está en blanco (`identificador`) o si faltan los atributos (`atributos del jugador`). Un grupo de atributos con valores no válidos se rechaza al crearlo, así que el jugador conserva los anteriores. `AddKnowledge` lanza `conocimiento` si falta o si ya hay uno de esa especie, y conserva el existente. `GetKnowledge` lanza `especie` si falta la especie. Para una especie sin registro devuelve un objeto nuevo en cada consulta: los cambios o pistas que se le apliquen no se guardan si no se añade con `AddKnowledge`. `AddBond` lanza `vínculo` si falta o si ya hay uno con esa criatura (conserva el existente), y `jugador` si el vínculo es de otro jugador. `RegisteredBonds` es de solo lectura.

## Bond

**Ruta:** `src/game-core/Bonds/Bond.cs`
**Para qué sirve:** Representa el vínculo entre un jugador y una criatura concreta, con un valor de 0 a 100 y un estado de domesticación (`DomesticationState.Wild`, salvaje, o `DomesticationState.Domesticated`, domesticada). Valor y estado cambian por separado.

```csharp
using GameCore.Bonds;
using GameCore.Combat;
using GameCore.Creatures;
using GameCore.Elements;
using GameCore.Players;
using GameCore.SpeciesModel;

var jugador = new Player("j-1", new PlayerAttributes(80, 100, 40, 60, 10, 20, 30, 25));
var lobo = new Species(
    "e-2", "Lobo", SpeciesCategory.Fauna,
    new ElementTypeCombination(ElementTypeSet.Game, ElementTypeSet.Ice),
    new BaseValues(maxHealth: 50, attack: 12, defense: 8, speed: 10));
var criatura = new Creature("c-1", lobo, new CombatAttributes(50, 50, 12, 8, 10));

var vinculo = new Bond(jugador, criatura, 40, DomesticationState.Wild);

vinculo.ChangeValue(100);                               // sigue salvaje
vinculo.ChangeState(DomesticationState.Domesticated);   // el valor sigue en 100
```

**Notas:** Lanza `DomainValidationException` si falta el jugador (`jugador`) o la criatura (`criatura`), si el valor falta o no está entre 0 y 100 (`valor`), o si el estado falta o no es uno de los dos (`estado`). Un cambio rechazado conserva el dato previo. Crear un vínculo no lo añade al jugador.
