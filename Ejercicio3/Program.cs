//Desarrolle un programa que calcule la distancia total recorrida en kilómetros por un ciclista en el malecón de San Juan del Sur, utilizando como entradas la velocidad promedio en kilómetros por hora y el tiempo recorrido, ambos proporcionados por el usuario.

int velocidad;
int tiempo;

double distancia;

Console.WriteLine("Ingrese la velocidad promedio en km/h:");
velocidad = int.Parse(Console.ReadLine());

Console.WriteLine("Ingrese el tiempo recorrido en horas:");
tiempo = int.Parse(Console.ReadLine());

distancia = velocidad * tiempo;

Console.WriteLine("La distancia total recorrida es: " + distancia + " km.");
