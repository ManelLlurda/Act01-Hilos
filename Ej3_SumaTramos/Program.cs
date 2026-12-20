using System;
using System.Threading;

// Ejercicio 3 - Suma por tramos
class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin; // tramo [ini, fin)

    public long Resultado { get; private set; }

    public Sumador(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }

    public void Run()
    {
        long suma = 0;
        for (int i = ini; i < fin; i++)
        {
            suma += datos[i];
        }
        Resultado = suma;
    }
}

class Ej3
{
    const int N = 1000;
    const int HILOS = 4; // probado tambien con 8

    static void Main()
    {
        int[] datos = new int[N];
        for (int i = 0; i < N; i++)
        {
            datos[i] = i + 1;
        }

        Sumador[] sumadores = new Sumador[HILOS];
        Thread[] hilos = new Thread[HILOS];
        int tam = N / HILOS;

        for (int i = 0; i < HILOS; i++)
        {
            int ini = i * tam;
            int fin = ini + tam;
            // el ultimo tramo llega hasta el final por si N no es divisible entre HILOS
            if (i == HILOS - 1)
            {
                fin = N;
            }
            sumadores[i] = new Sumador(datos, ini, fin);
            hilos[i] = new Thread(sumadores[i].Run);
        }

        foreach (Thread h in hilos)
        {
            h.Start();
        }

        // Esperamos a que todos acaben antes de sumar los parciales
        foreach (Thread h in hilos)
        {
            h.Join();
        }

        long total = 0;
        for (int i = 0; i < HILOS; i++)
        {
            Console.WriteLine($"Hilo {i}: {sumadores[i].Resultado}");
            total += sumadores[i].Resultado;
        }

        Console.WriteLine($"Total: {total} (esperado 500500)");
    }
}
