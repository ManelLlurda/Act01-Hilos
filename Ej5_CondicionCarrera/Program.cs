using System;
using System.Threading;

// ejercicio 5 - condiciones de carrera
// lo ejecuto 5 veces con cada version para ver los resultados
class Ej5
{
    const int HILOS = 4, VUELTAS = 100000;

    static void Main()
    {
        Console.WriteLine("--- Sin proteccion ---");
        for (int k = 1; k <= 5; k++)
        {
            Contador c = new Contador();
            Thread[] t = new Thread[HILOS];
            for (int i = 0; i < HILOS; i++)
            {
                t[i] = new Thread(() =>
                {
                    for (int j = 0; j < VUELTAS; j++)
                        c.Incrementar();
                });
                t[i].Start();
            }
            foreach (Thread h in t)
                h.Join();
            Console.WriteLine($"Ejecucion {k}: Esperado: {HILOS * VUELTAS} Obtenido: {c.Valor}");
        }

        Console.WriteLine("--- Con lock ---");
        for (int k = 1; k <= 5; k++)
        {
            ContadorLock c = new ContadorLock();
            Thread[] t = new Thread[HILOS];
            for (int i = 0; i < HILOS; i++)
            {
                t[i] = new Thread(() =>
                {
                    for (int j = 0; j < VUELTAS; j++)
                        c.Incrementar();
                });
                t[i].Start();
            }
            foreach (Thread h in t)
                h.Join();
            Console.WriteLine($"Ejecucion {k}: Esperado: {HILOS * VUELTAS} Obtenido: {c.Valor}");
        }

        Console.WriteLine("--- Con Interlocked ---");
        for (int k = 1; k <= 5; k++)
        {
            ContadorInterlocked c = new ContadorInterlocked();
            Thread[] t = new Thread[HILOS];
            for (int i = 0; i < HILOS; i++)
            {
                t[i] = new Thread(() =>
                {
                    for (int j = 0; j < VUELTAS; j++)
                        c.Incrementar();
                });
                t[i].Start();
            }
            foreach (Thread h in t)
                h.Join();
            Console.WriteLine($"Ejecucion {k}: Esperado: {HILOS * VUELTAS} Obtenido: {c.Valor}");
        }
    }
}
