namespace Ejercicios_practica_linq_15;

public static class TallerEjercicios
{
    public static void Ejecutar()
    {
        var videojuegos = DatosTaller.Videojuegos;
        var estudiantes = DatosTaller.Estudiantes;
        var equipos = DatosTaller.Equipos;

        Console.WriteLine("\n========== TALLER: 15 EJERCICIOS ==========\n");

        Console.WriteLine("--- Bloque 1 ---\n");

        Console.WriteLine("1) Nombres de videojuegos multijugador");
        var ej1 = videojuegos
            .Where(v => v.EsMultijugador)
            .Select(v => v.Nombre);
        foreach (var nombre in ej1)
        {
            Console.WriteLine(nombre);
        }
        Console.WriteLine();

        Console.WriteLine("2) Estudiantes aprobados (nota >= 3.0)");
        var ej2 = estudiantes.Where(e => e.Nota >= 3.0);
        foreach (var e in ej2)
        {
            Console.WriteLine($"{e.Nombre} - Nota: {e.Nota}");
        }
        Console.WriteLine();

        Console.WriteLine("3) Equipos con más de 10 goles a favor");
        var ej3 = equipos.Where(e => e.GolesFavor > 10);
        foreach (var e in ej3)
        {
            Console.WriteLine($"{e.Nombre} - GF: {e.GolesFavor}");
        }
        Console.WriteLine();

        Console.WriteLine("--- Bloque 2 ---\n");

        Console.WriteLine("4) Solo nombres de todos los videojuegos");
        var ej4 = videojuegos.Select(v => v.Nombre);
        foreach (var n in ej4)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine();

        Console.WriteLine("5) Formato Nombre - Curso");
        var ej5 = estudiantes.Select(e => $"{e.Nombre} - {e.Curso}");
        foreach (var linea in ej5)
        {
            Console.WriteLine(linea);
        }
        Console.WriteLine();

        Console.WriteLine("6) Nombre - DiferenciaDeGol");
        var ej6 = equipos.Select(e =>
            $"{e.Nombre} - {e.GolesFavor - e.GolesContra}");
        foreach (var linea in ej6)
        {
            Console.WriteLine(linea);
        }
        Console.WriteLine();

        Console.WriteLine("--- Bloque 3 ---\n");

        Console.WriteLine("7) Videojuegos de mayor a menor por puntos");
        var ej7 = videojuegos.OrderByDescending(v => v.Puntos);
        foreach (var v in ej7)
        {
            Console.WriteLine($"{v.Nombre} - {v.Puntos}");
        }
        Console.WriteLine();

        Console.WriteLine("8) Estudiantes de mayor a menor por nota");
        var ej8 = estudiantes.OrderByDescending(e => e.Nota);
        foreach (var e in ej8)
        {
            Console.WriteLine($"{e.Nombre} - {e.Nota}");
        }
        Console.WriteLine();

        Console.WriteLine("9) Tabla: puntos (desc), si empatan por goles a favor (desc)");
        var ej9 = equipos
            .OrderByDescending(e => e.Puntos)
            .ThenByDescending(e => e.GolesFavor);
        foreach (var e in ej9)
        {
            Console.WriteLine($"{e.Nombre} - {e.Puntos} pts, GF: {e.GolesFavor}");
        }
        Console.WriteLine();

        Console.WriteLine("--- Bloque 4 ---\n");

        Console.WriteLine("10) Cuántos videojuegos tienen más de 90 puntos");
        int ej10 = videojuegos.Count(v => v.Puntos > 90);
        Console.WriteLine(ej10);
        Console.WriteLine();

        Console.WriteLine("11) ¿Existe algún estudiante con nota menor a 3.0?");
        bool ej11 = estudiantes.Any(e => e.Nota < 3.0);
        Console.WriteLine(ej11);
        Console.WriteLine();

        Console.WriteLine("12) Primer equipo de la tabla de posiciones (por puntos)");
        var ej12 = equipos
            .OrderByDescending(e => e.Puntos)
            .FirstOrDefault();
        if (ej12 != null)
        {
            Console.WriteLine($"{ej12.Nombre} - {ej12.Puntos} pts");
        }
        Console.WriteLine();

        Console.WriteLine("--- Bloque 5 ---\n");

        Console.WriteLine("13) Estudiantes agrupados por curso");
        var ej13 = estudiantes.GroupBy(e => e.Curso);
        foreach (var grupo in ej13)
        {
            Console.WriteLine($"Curso: {grupo.Key}");
            foreach (var est in grupo)
            {
                Console.WriteLine($" - {est.Nombre}");
            }
        }
        Console.WriteLine();

        Console.WriteLine("14) Videojuegos por género (cuántos hay en cada uno)");
        var ej14 = videojuegos.GroupBy(v => v.Genero);
        foreach (var grupo in ej14)
        {
            int cuantos = grupo.Count();
            Console.WriteLine($"{grupo.Key}: {cuantos}");
        }
        Console.WriteLine();

        Console.WriteLine("15) Reto: diff. gol positiva, orden por puntos, Nombre / Puntos / DiferenciaGol");
        var ej15 = equipos
            .Where(e => e.GolesFavor > e.GolesContra)
            .OrderByDescending(e => e.Puntos)
            .Select(e => new
            {
                e.Nombre,
                e.Puntos,
                DiferenciaGol = e.GolesFavor - e.GolesContra
            });
        foreach (var x in ej15)
        {
            Console.WriteLine($"{x.Nombre} - Puntos: {x.Puntos}, DG: {x.DiferenciaGol}");
        }
    }
}
