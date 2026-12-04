string nombreEmpleado;
float horas,pagoHora,salario,horasExtras,salarioTotal;

//solicitamos datos
Console.WriteLine("escriba su nombre: ");
nombreEmpleado=Console.ReadLine();
Console.WriteLine("¿cuantas horas trabajo?");
horas=float.Parse(Console.ReadLine());
Console.WriteLine("¿cuanto gana por hora?");
pagoHora=float.Parse(Console.ReadLine());

salario = 40 * pagoHora;
horasExtras = horas - 40;
salarioTotal = salario + (horasExtras * pagoHora * 2);
if (horas == 40)
{
    Console.WriteLine($"Salario total= ${salario}");
}
else if (horas > 40)
{
    Console.WriteLine($"Salario total= ${salarioTotal}");
}
else if (horas < 40)
{
    Console.WriteLine($"Salario total= ${salario}");
}