// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

string opcion;
Console.WriteLine("Selector");
Console.WriteLine("1= medicina, 2= Ingieneria, 3= No estudies");
opcion = Console.ReadLine();
switch (opcion)
{
    case "1":
        Console.WriteLine("Estudias medicina");
        break;
    case "2":
        Console.WriteLine("Sos ingeniero");
        break;
    case "3":
        Console.WriteLine("No estudies");
        break;
    default:
        Console.WriteLine("Opcion no valida");
        break;
}