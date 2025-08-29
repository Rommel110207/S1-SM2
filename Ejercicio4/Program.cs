// Desarrolle un programa que calcule el volumen total en metros cúbicos de agua recolectada en un tanque en una finca de Masaya, utilizando como entradas la longitud, el ancho y la altura del tanque, todos proporcionados por el usuario.

int longitud;
int ancho;
int altura;

double volumen;

Console.WriteLine("Ingrese la longitud del tanque en metros:");

longitud= int.Parse(Console.ReadLine());

Console.WriteLine("Ingrese el ancho del tanque en metros:");
ancho = int.Parse(Console.ReadLine());

Console.WriteLine("Ingrese la altura del tanque en metros:");
altura = int.Parse(Console.ReadLine());

volumen = longitud * ancho * altura;

Console.WriteLine("El volumen total de agua recolectada es: " + volumen + " m³.");
