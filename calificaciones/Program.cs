
/* SECCIÓN 1 
For y Foreach*/


int[] calificaciones = { 72, 85, 91, 60, 43, 78, 95, 55, 88, 67 };

Console.WriteLine("=== REGISTRO DE CALIFICACIONES ===");

for (int i = 0; i < calificaciones.Length; i++)
{
    Console.WriteLine("Estudiante " + (i + 1) + ": " + calificaciones[i]);
}

Console.WriteLine("\n=== ORDEN DESCENDENTE ===");

for (int i = calificaciones.Length - 1; i >= 0; i--)
{
    Console.WriteLine("Estudiante " + (i + 1) + ": " + calificaciones[i]);
}

Console.WriteLine("\n=== PROMEDIO DEL GRUPO ===");

int suma = 0;

foreach (int nota in calificaciones)
{
    suma += nota;
}

double promedio = (double)suma / calificaciones.Length;

Console.WriteLine("Suma total: " + suma);
Console.WriteLine("Promedio: " + promedio);

Console.WriteLine("\n=== POSICIONES PARES ===");

for (int i = 0; i < calificaciones.Length; i += 2)
{
    Console.WriteLine("Posición par: " + calificaciones[i]);
}


