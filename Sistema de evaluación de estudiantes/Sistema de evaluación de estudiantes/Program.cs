string nombreEstudiante;
float mate, progra, circuito,promedio;

// ingresamos datos del estudihambre jajaja
Console.WriteLine("ingrese el nombre del estudiante: ");
nombreEstudiante=Console.ReadLine();
Console.WriteLine("ingrese la calificacion de matematicas: ");
mate=float.Parse(Console.ReadLine());
Console.WriteLine("ingrese la calificacion de programacion: ");
progra = float.Parse(Console.ReadLine());
Console.WriteLine("ingrese la calificacion de circuitos logicos: ");
circuito = float.Parse(Console.ReadLine());

//calcular promedio 
promedio = (mate + progra + circuito) / 3;
Console.WriteLine($"{nombreEstudiante} tiene un promedio de {promedio:F2}");

//mostrar resultados
if (promedio < 0 || promedio > 10)
{
    Console.WriteLine("fuera de rango");
}
else if (promedio < 7)
{
    Console.WriteLine("Reprobaste");
}
else if (promedio < 9)
{
    Console.WriteLine("Aprobaste");
}
else
{
    Console.WriteLine("Excelente");
}