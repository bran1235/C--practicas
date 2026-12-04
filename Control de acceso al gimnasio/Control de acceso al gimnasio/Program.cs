string nombre;
int membresia, edad, adeudos;

//Obtenemos datos
Console.WriteLine("¿cual es su nombre?");
nombre =Console.ReadLine();

Console.WriteLine("¿cuantos anios tiene?");
edad=int.Parse(Console.ReadLine());

Console.WriteLine("¿su membresia esta activa (1), inactiva (0)?");
membresia = int.Parse(Console.ReadLine());

Console.WriteLine("¿tiene adeudos? si (1), no (0)");
adeudos = int.Parse(Console.ReadLine());

/*
 La persona debe tener al menos 18 años.
Debe tener una membresía activa.
No debe tener adeudos.
Si cumple todos los requisitos y tiene 60 años o más, recibe acceso preferencial.
Si cumple todos los requisitos y tiene menos de 60 años, recibe acceso normal.
Si no cumple los requisitos, se le niega el acceso.
 */

if (edad < 18 || membresia == 1 || adeudos == 0)
{
    Console.WriteLine($"hola, {nombre} tu es acceso denegado");
}
else if (edad >= 60 )
{
    Console.WriteLine($"hola, {nombre} tu acceso es preferencial");
}
else
{
    Console.WriteLine($"hola, {nombre} tu acceso es normal");
}

