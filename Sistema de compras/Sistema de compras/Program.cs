string nombreCliente, nombreProducto;
float precio, subtotal, descuento1, descuento2,descuento3;
int cantidad;

Console.WriteLine("¿cual es su nombre?");
nombreCliente=Console.ReadLine();

Console.WriteLine("Escriba el nombre del producto: ");
nombreProducto=Console.ReadLine();

Console.WriteLine("¿cual es el precio del producto?");
precio=float.Parse(Console.ReadLine());

Console.WriteLine("cantidad:");
cantidad=int.Parse(Console.ReadLine());

subtotal = precio * cantidad;
descuento1 = subtotal-(subtotal * 0.05f);
descuento2 = subtotal-(subtotal * 0.10f);
descuento3 = subtotal-(subtotal * 0.15f);

if (subtotal < 500)
{
    Console.WriteLine($"Su total a pagar es: ${subtotal}");
}
else if (subtotal >= 500 && subtotal < 999.99f) 
{
    Console.WriteLine($"Su total a pagar es: ${descuento1}");
}
else if (subtotal >= 1000  && subtotal < 1999.99f)
{
    Console.WriteLine($"Su total a pagar es: ${descuento2}");
}
else if(subtotal < 999999999)
{
    Console.WriteLine($"Su total a pagar es: ${descuento3}");
}