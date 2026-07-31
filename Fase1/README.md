# DataCore — Fase 1: Modelado Arquitectónico y Selection Sort Instrumentado

Proyecto final de Estructura de Datos — UNITEC.
Autor: Ricardo Perez Valencia

## Descripción

Este módulo implementa la primera fase del motor **DataCore**:

- `RegistroDatos`: `readonly struct` inmutable con `Id` (int), `HashValidacion` (long) y `PesoBytes` (int), validado en el constructor.
- `OrdenarPorSeleccion`: algoritmo Selection Sort instrumentado que reporta comparaciones, intercambios y tiempo de ejecución real (`Stopwatch`).
- `Main`: genera 40 registros aleatorios, imprime el estado inicial, ordena y muestra el estado final junto con las métricas.

## Cómo compilar y ejecutar

```bash
cd Fase1
dotnet build
dotnet run
```

Se debe ver en consola el arreglo de 40 registros antes de ordenar, el arreglo ordenado por `Id` ascendente, y las métricas de comparaciones, intercambios y tiempo.

## IA Utilizada (Prompt Engineering)

**Prompt usado:**

> "Estoy en el laboratorio de la UNITEC desarrollando la Fase 1 de mi proyecto final de Estructura de Datos en C#. Necesito intercambiar la posición de dos elementos de tipo struct dentro de un arreglo en mi algoritmo Selection Sort. Muéstrame cómo hacerlo de forma elegante utilizando la sintaxis de asignación de tuplas de C# moderno sin usar variables temporales."

**Resultado obtenido:**

```csharp
(arr[i], arr[indiceMinimo]) = (arr[indiceMinimo], arr[i]);
```

**Análisis crítico:** la respuesta me sirvió porque explicó bien cómo funciona el swap con tuplas, que básicamente evalúa los dos lados antes de asignar, entonces no necesitas una variable temp como se hacía antes. Lo probé en mi código con el `readonly struct` y compiló sin problemas, no tuve que usar `ref` ni nada raro, solo se reordenan las posiciones dentro del arreglo. Comparé el resultado con la forma clásica (usando una variable temp) y hace lo mismo pero en una sola línea, así que sí es más limpio. Lo metí directo en `OrdenarPorSeleccion`, justo donde ya tenía el `if` que evita hacer swap si el elemento ya estaba en su lugar.

## Decisiones técnicas

- `RegistroDatos` es `readonly struct` para garantizar inmutabilidad y evitar mutaciones accidentales al pasarlo por valor.
- El swap se realiza fuera del bucle interno para minimizar escrituras en memoria, aprovechando que Selection Sort garantiza como máximo `n-1` intercambios.
- El tiempo se mide con `Stopwatch` (alta resolución) en lugar de `DateTime.Now`, para evitar errores de medición en arreglos pequeños.