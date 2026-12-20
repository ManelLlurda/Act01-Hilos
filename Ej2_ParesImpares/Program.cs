using System;
using System.Threading;

// Ejercicio 2 - Pares e impares
// Dos hilos usan el mismo metodo, solo cambia el numero por el que empiezan
class Ej2
{
    const int LIMITE = 10;
    const bool CON_SLEEP = true;

    // Metodo comun para los dos hilos, va de 2 en 2 desde el inicio
    static void Escribir(int inicio)
    {
        for (int n = inicio; n <= LIMITE; n += 2)
        {
            Console.WriteLine($"{Thread.CurrentThread.Name}: {n}");
            if (CON_SLEEP)
            {
                Thread.Sleep(100);
            }
        }
    }

    static void Main()
    {
        Thread pares = new Thread(() => Escribir(0));
        pares.Name = "pares";

        Thread impares = new Thread(() => Escribir(1));
        impares.Name = "impares";

        pares.Start();
        impares.Start();

        pares.Join();
        impares.Join();

        Console.WriteLine("Fin");
    }
}
