using System;
using System.Threading;

// Ejercicio 5 - Condiciones de carrera
// Se lanzan las tres versiones 5 veces cada una para comparar resultados
class Ej5
{
    const int HILOS = 4, VUELTAS = 100000;

    // Lanza los hilos con la accion de incrementar que le pasemos
    static void Lanzar(Action incrementar)
    {
        Thread[] t = new Thread[HILOS];
        for (int i = 0; i < HILOS; i++)
        {
            t[i] = new Thread(() =>
            {
                for (int j = 0; j < VUELTAS; j++)
                    incrementar();
            });
            t[i].Start();
        }
        foreach (Thread h in t)
            h.Join();
    }

    static void Main()
    {
        Console.WriteLine("--- Sin proteccion ---");
        for (int k = 1; k <= 5; k++)
        {
            Contador c = new Contador();
            Lanzar(c.Incrementar);
            Console.WriteLine($"Ejecucion {k}: Esperado: {HILOS * VUELTAS} Obtenido: {c.Valor}");
        }

        Console.WriteLine("--- Con lock ---");
        for (int k = 1; k <= 5; k++)
        {
            ContadorLock c = new ContadorLock();
            Lanzar(c.Incrementar);
            Console.WriteLine($"Ejecucion {k}: Esperado: {HILOS * VUELTAS} Obtenido: {c.Valor}");
        }

        Console.WriteLine("--- Con Interlocked ---");
        for (int k = 1; k <= 5; k++)
        {
            ContadorInterlocked c = new ContadorInterlocked();
            Lanzar(c.Incrementar);
            Console.WriteLine($"Ejecucion {k}: Esperado: {HILOS * VUELTAS} Obtenido: {c.Valor}");
        }
    }
}
