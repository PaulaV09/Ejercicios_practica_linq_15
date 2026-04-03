# Ejercicios prácticos de LINQ en C#

Proyecto de consola para practicar **LINQ** (`Where`, `Select`, `OrderBy`, `Count`, `Any`, `FirstOrDefault`, `GroupBy`, etc.) con listas de videojuegos, estudiantes y equipos.

## Requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) compatible con el proyecto (actualmente **.NET 10** según el `.csproj`).

## Cómo ejecutar

En la carpeta del proyecto:

```bash
dotnet run
```

Para compilar sin ejecutar:

```bash
dotnet build
```

Al ejecutar, primero se muestra la sección **Antes de empezar** (niveles guiados) y después el **taller de 15 ejercicios**.

## Estructura del proyecto

| Archivo | Contenido |
|--------|-----------|
| `Program.cs` | Punto de entrada: llama a la práctica guiada y al taller. |
| `Videojuego.cs`, `Estudiante.cs`, `Equipo.cs` | Clases modelo (una por archivo). |
| `DatosTaller.cs` | Listas de datos de ejemplo usadas en toda la práctica. |
| `PracticaAntesDeEmpezar.cs` | Pasos del material “Antes de empezar” (niveles 1–5 y reto final). |
| `TallerEjercicios.cs` | Los 15 ejercicios del taller, agrupados en 5 bloques. |

Las listas están en `DatosTaller` para no mezclar datos de prueba con la definición de cada clase.

## Contenido que se practica

- **Práctica guiada:** filtrar, proyectar, ordenar, contar, comprobar existencia, primer elemento y agrupar.
- **Taller:** los mismos conceptos aplicados en enunciados tipo examen (filtrar, transformar, ordenar, consultas rápidas, agrupar y un reto combinando varios operadores).

---

Material pensado para un curso introductorio de C# y LINQ.
