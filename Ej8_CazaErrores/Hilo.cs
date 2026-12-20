using System;
using System.Threading;

// clase Hilo de los apuntes
class Hilo
{
    private readonly string nombre;

    public Hilo(string nombre)
    {
        this.nombre = nombre;
    }

    public void Run() // la tarea concurrente
    {
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine($"{i} {nombre}");
            Thread.Sleep(Random.Shared.Next(1000)); // duerme
        }
        Console.WriteLine($"FIN! {nombre}");
    }
}
