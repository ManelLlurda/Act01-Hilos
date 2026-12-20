using System;
using System.Threading;

// Ejercicio 9 - Proyecto: transacciones bancarias
// Uso: dotnet run               -> genera 200 transferencias aleatorias
//      dotnet run -- archivo.txt -> lee las transferencias del archivo
class Program
{
    const int NUM_TRABAJADORES = 3;
    const int TAM_BUFFER = 10;

    static void Main(string[] args)
    {
        string archivo = args.Length > 0 ? args[0] : null;

        Banco banco = new Banco();
        BufferTransacciones buffer = new BufferTransacciones(TAM_BUFFER);

        Lector lector = new Lector(buffer, NUM_TRABAJADORES, archivo);
        Thread hiloLector = new Thread(lector.Run);
        hiloLector.Name = "Lector";

        Trabajador[] trabajadores = new Trabajador[NUM_TRABAJADORES];
        Thread[] hilosTrabajadores = new Thread[NUM_TRABAJADORES];
        for (int i = 0; i < NUM_TRABAJADORES; i++)
        {
            trabajadores[i] = new Trabajador(buffer, banco);
            hilosTrabajadores[i] = new Thread(trabajadores[i].Run);
            hilosTrabajadores[i].Name = "Trabajador " + (i + 1);
        }

        hiloLector.Start();
        foreach (Thread t in hilosTrabajadores)
            t.Start();

        hiloLector.Join();
        foreach (Thread t in hilosTrabajadores)
            t.Join();

        Console.WriteLine("===== SALDOS FINALES =====");
        banco.MostrarSaldos();

        Console.WriteLine();
        for (int i = 0; i < NUM_TRABAJADORES; i++)
        {
            Console.WriteLine($"Trabajador {i + 1} ha procesado {trabajadores[i].Procesadas} transferencias");
        }

        Console.WriteLine();
        Console.WriteLine($"Suma de saldos: {banco.SaldoTotal()} (debe ser {Banco.NUM_CUENTAS * Banco.SALDO_INICIAL})");
        Console.WriteLine($"Aplicadas: {banco.Aplicadas}  Rechazadas: {banco.Rechazadas}  Total: {banco.Aplicadas + banco.Rechazadas} (debe ser {lector.Generadas})");
    }
}
