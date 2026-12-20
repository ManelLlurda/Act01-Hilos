using System;
using System.Threading;

// ejercicio 7 - Productor y consumidor
class Ej7
{
    static void Main()
    {
        Cola buffer = new Cola(3);
        long[] suma = new long[2];

        Thread prod = new Thread(() =>
        {
            for (int v = 0; v < 20; v++)
                buffer.Almacenar(v);
        });

        Thread[] cons = new Thread[2];
        for (int k = 0; k < 2; k++)
        {
            int id = k;
            cons[k] = new Thread(() =>
            {
                for (int n = 0; n < 10; n++)
                    suma[id] += buffer.Extraer();
            });
        }

        prod.Start();
        foreach (Thread c in cons)
            c.Start();

        prod.Join();
        foreach (Thread c in cons)
            c.Join();

        Console.WriteLine($"Consumidor 0: {suma[0]} Consumidor 1: {suma[1]} Total: {suma[0] + suma[1]}");
    }
}
