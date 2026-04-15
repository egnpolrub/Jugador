Proyecto Player
===============

Descripción
-----------
Proyecto de ejemplo que contiene la clase `Jugador` (lógica de un jugador) y pruebas unitarias en el proyecto `TestJugador`.

Estructura
---------
- `Player.cs`          : Implementación de la clase `Jugador` (namespace `Player`).
- `TestJugador/`       : Proyecto de pruebas con `UnitTest1.cs` que valida el comportamiento de `Jugador`.

Requisitos
---------
- Visual Studio (recomendado) — versión compatible con .NET Framework 4.7.2
- .NET Framework 4.7.2
- C# 7.3

Cómo compilar
------------
1. Abre la solución en Visual Studio.
2. Build -> Rebuild Solution.

Cómo ejecutar las pruebas
------------------------
- Abre el Test Explorer en Visual Studio y ejecuta las pruebas.
- Alternativa en CI / scripts: usa `vstest.console.exe` apuntando al ensamblado de pruebas compilado.

Notas importantes
-----------------
- El test `UnitTest1.cs` espera una clase pública llamada `Jugador` dentro del namespace `Player` con las siguientes APIs públicas (entre otras):
  - Constructor `Jugador(string nombre)` que lanza `ArgumentNullException` si `nombre` es `null`.
  - Propiedades: `Nombre`, `Oro`, `Vida`, `Npc`, `Resistencia`.
  - Métodos: `AyadirOro(int)`, `QuitarOro(int)`, `QuitarVida(int)`, `AsignarNPC()`, `EliminarNPC()`, `AumentarResistencia()`, `QuitarResistencia()`.
- Asegúrate de que el proyecto de tests referencia el proyecto que contiene `Player.cs`.
- Los nombres con acentos (por ejemplo `AyadirOro`) requieren que los archivos estén en UTF-8 para evitar problemas de codificación entre proyectos.

