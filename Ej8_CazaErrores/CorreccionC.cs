using System;
using System.Threading;

// error C corregido: la espera va dentro de un while y no de un if
class CuentaC
{
    private int saldo;
    private readonly object cerrojo = new object();

    public int Saldo { get { lock (cerrojo) { return saldo; } } }

    public void Ingresar(int c)
    {
        lock (cerrojo)
        {
            saldo += c;
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Retirar(int c)
    {
        lock (cerrojo)
        {
            while (saldo < c) // antes era if
                Monitor.Wait(cerrojo);
            saldo -= c;
        }
    }
}

class CorreccionC
{
    public static void Ejecutar()
    {
        CuentaC cuenta = new CuentaC();

        // 3 hilos retiran 30 cada uno y otro hilo hace 9 ingresos de 10
        Thread[] retiradores = new Thread[3];
        for (int i = 0; i < 3; i++)
        {
            retiradores[i] = new Thread(() => cuenta.Retirar(30));
            retiradores[i].Start();
        }

        Thread ingresador = new Thread(() =>
        {
            for (int i = 0; i < 9; i++)
            {
                Thread.Sleep(20);
                cuenta.Ingresar(10);
            }
        });
        ingresador.Start();

        ingresador.Join();
        foreach (Thread t in retiradores) t.Join();

        Console.WriteLine($"Saldo final: {cuenta.Saldo} (esperado 0, nunca negativo)");
    }
}
