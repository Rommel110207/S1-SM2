//Desarrolle un programa que calcule el tiempo total en horas de un viaje en bus desde Managua a Granada, donde el usuario ingresa la velocidad promedio en kilómetros por hora como entrada, asumiendo una distancia fija de 40 kilómetros.


int vel;

int dist = 40;

int tiempo;

Console.WriteLine("Ingrese la velocidad promedio en km/h:");
vel = int.Parse(Console.ReadLine());

tiempo = dist / vel;

Console.WriteLine("El tiempo total del viaje es: " + tiempo + " horas.");