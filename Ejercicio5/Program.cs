// Desarrolle un programa que calcule la cantidad total de baldes de leche producida en un día en una lechería de Estelí, utilizando como entradas el volumen promedio por vaca en litros y el número total de vacas ordeñadas, ambos proporcionados por el usuario (1 balde = 20 litros).


int volumenpromedioPorvaca;
int nvacas;

double totalbaldes;

double litrosTotales;

Console.WriteLine("Ingrese el volumen promedio por vaca en litros:");
volumenpromedioPorvaca = int.Parse(Console.ReadLine());

Console.WriteLine("Ingrese el número total de vacas ordeñadas:");
nvacas = int.Parse(Console.ReadLine());

litrosTotales = volumenpromedioPorvaca * nvacas;
totalbaldes = litrosTotales / 20;

Console.WriteLine("La cantidad total de baldes de leche producida es: " + totalbaldes + " baldes.");