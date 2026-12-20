using System;
using System.Threading;

// ejercicio 9 - transacciones bancarias
class Program
{
    const int NUM_TRABAJADORES = 3;

    static void Main()
    {
        Banco banco = new Banco();
        BufferTransacciones buffer = new BufferTransacciones(10);

        Lector lector = new Lector(buffer, NUM_TRABAJADORES);
        Thread hiloLector = new Thread(lector.Run);

        Trabajador[] trabajadores = new Trabajador[NUM_TRABAJADORES];
        Thread[] hilos = new Thread[NUM_TRABAJADORES];
        for (int i = 0; i < NUM_TRABAJADORES; i++)
        {
            trabajadores[i] = new Trabajador(buffer, banco);
            hilos[i] = new Thread(trabajadores[i].Run);
        }

        hiloLector.Start();
        foreach (Thread t in hilos)
            t.Start();

        hiloLector.Join();
        foreach (Thread t in hilos)
            t.Join();

        Console.WriteLine("===== SALDOS FINALES =====");
        banco.MostrarSaldos();

        Console.WriteLine();
        for (int i = 0; i < NUM_TRABAJADORES; i++)
            Console.WriteLine($"Trabajador {i + 1} ha procesado {trabajadores[i].Procesadas} transferencias");

        Console.WriteLine();
        Console.WriteLine($"Suma de saldos: {banco.SaldoTotal()} (debe ser 5000)");
        Console.WriteLine($"Aplicadas: {banco.Aplicadas}  Rechazadas: {banco.Rechazadas}  Total: {banco.Aplicadas + banco.Rechazadas} (debe ser 200)");
    }
}
