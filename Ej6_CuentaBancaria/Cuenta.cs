using System;
using System.Threading;

// Parte A - cuenta original sin proteger
class Cuenta
{
    private int saldo;

    public Cuenta(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo { get { return saldo; } }

    public void Ingresar(int cantidad)
    {
        saldo += cantidad;
    }

    public void Retirar(int cantidad)
    {
        saldo -= cantidad;
    }
}

// Parte A - cuenta segura con lock
class CuentaSegura
{
    private int saldo;
    private readonly object cerrojo = new object();

    public CuentaSegura(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo
    {
        get { lock (cerrojo) { return saldo; } }
    }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo -= cantidad;
        }
    }
}

// Parte B - si no hay saldo el hilo que retira espera hasta que alguien ingrese
class CuentaEspera
{
    private int saldo;
    private readonly object cerrojo = new object();

    public CuentaEspera(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo
    {
        get { lock (cerrojo) { return saldo; } }
    }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
            Console.WriteLine($"[{Thread.CurrentThread.Name}] Ingresa {cantidad}. Saldo: {saldo}");
            // avisamos a los que esperan para que vuelvan a mirar el saldo
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            // while y no if, al despertar hay que volver a comprobar el saldo
            while (saldo < cantidad)
            {
                Console.WriteLine($"[{Thread.CurrentThread.Name}] Quiere retirar {cantidad} pero hay {saldo}. Espera...");
                Monitor.Wait(cerrojo);
            }
            saldo -= cantidad;
            Console.WriteLine($"[{Thread.CurrentThread.Name}] Retira {cantidad}. Saldo: {saldo}");
        }
    }
}
