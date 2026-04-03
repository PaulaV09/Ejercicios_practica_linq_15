using System;
using System.Linq;
using DatosTaller = Ejercicios_practica_linq_15.DatosTaller;

namespace Ejercicios_practica_linq_15;

public static class PracticaAntesDeEmpezar
{
    public static void Ejecutar()
    {
        var videojuegos = DatosTaller.Videojuegos;
        var estudiantes = DatosTaller.Estudiantes;
        var equipos = DatosTaller.Equipos;

        Console.WriteLine("=== ANTES DE EMPEZAR ===\n");

        Console.WriteLine("Nivel 1 - 1) Videojuegos multijugador");
        var multijugador = videojuegos.Where(v => v.EsMultijugador);
        foreach (var juego in multijugador)
        {
            Console.WriteLine(juego.Nombre);
        }
        Console.WriteLine();

        Console.WriteLine("Nivel 1 - 2) Estudiantes aprobados (nota >= 3.0)");
        var aprobados = estudiantes.Where(e => e.Nota >= 3.0);
        foreach (var estudiante in aprobados)
        {
            Console.WriteLine($"{estudiante.Nombre} - {estudiante.Nota}");
        }
        Console.WriteLine();

        Console.WriteLine("Nivel 2 - 3) Nombres de videojuegos");
        var nombres = videojuegos.Select(v => v.Nombre);
        foreach (var nombre in nombres)
        {
            Console.WriteLine(nombre);
        }
        Console.WriteLine();

        Console.WriteLine("Nivel 2 - 4) Nombre - Curso");
        var resumen = estudiantes.Select(e => $"{e.Nombre} - {e.Curso}");
        foreach (var item in resumen)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine();

        Console.WriteLine("Nivel 3 - 5) Equipos por puntos (mayor a menor)");
        var tabla = equipos.OrderByDescending(e => e.Puntos);
        foreach (var equipo in tabla)
        {
            Console.WriteLine($"{equipo.Nombre} - {equipo.Puntos} pts");
        }
        Console.WriteLine();

        Console.WriteLine("Nivel 3 - 6) Estudiantes por nota y luego por nombre");
        var ranking = estudiantes
            .OrderByDescending(e => e.Nota)
            .ThenBy(e => e.Nombre);
        foreach (var estudiante in ranking)
        {
            Console.WriteLine($"{estudiante.Nombre} - {estudiante.Nota}");
        }
        Console.WriteLine();

        Console.WriteLine("Nivel 4 - 7) Cantidad de videojuegos con más de 90 puntos");
        int cantidad = videojuegos.Count(v => v.Puntos > 90);
        Console.WriteLine(cantidad);
        Console.WriteLine();

        Console.WriteLine("Nivel 4 - 8) ¿Hay algún equipo con menos de 10 puntos?");
        bool existe = equipos.Any(e => e.Puntos < 10);
        Console.WriteLine(existe);
        Console.WriteLine();

        Console.WriteLine("Nivel 5 - 9) Mejor estudiante");
        var mejor = estudiantes
            .OrderByDescending(e => e.Nota)
            .FirstOrDefault();
        if (mejor != null)
        {
            Console.WriteLine($"{mejor.Nombre} - {mejor.Nota}");
        }
        Console.WriteLine();

        Console.WriteLine("Nivel 5 - 10) Estudiantes agrupados por curso");
        var grupos = estudiantes.GroupBy(e => e.Curso);
        foreach (var grupo in grupos)
        {
            Console.WriteLine($"Curso: {grupo.Key}");
            foreach (var estudiante in grupo)
            {
                Console.WriteLine($" - {estudiante.Nombre}");
            }
        }
        Console.WriteLine();

        Console.WriteLine("Reto final - Equipos con más goles a favor que en contra");
        var resultadoReto = equipos
            .Where(e => e.GolesFavor > e.GolesContra)
            .OrderByDescending(e => e.Puntos)
            .Select(e => new
            {
                e.Nombre,
                DiferenciaGol = e.GolesFavor - e.GolesContra
            });
        foreach (var item in resultadoReto)
        {
            Console.WriteLine($"{item.Nombre} - DG: {item.DiferenciaGol}");
        }
    }
}
