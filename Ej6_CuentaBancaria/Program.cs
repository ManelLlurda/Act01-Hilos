using System;
using System.Threading;

// ejercicio 6 - Cuenta bancaria
class Ej6
{
    static void Main()
    {
        Console.WriteLine("===== PARTE A: cuenta sin proteger =====");
        for (int k = 1; k <= 3; k++)
        {
            Cuenta c = new Cuenta(10000);
            Thread ing = new Thread(() => { for (int i = 0; i < 500000; i++) c.Ingresar(10); });
            Thread ret = new Thread(() => { for (int i = 0; i < 500000; i++) c.Retirar(10); });
            ing.Start();
            ret.Start();
            ing.Join();
            ret.Join();
            Console.WriteLine($"Ejecucion {k} - Saldo final: {c.Saldo} (esperado 10000)");
        }

        Console.WriteLine("===== PARTE A: cuenta segura con lock =====");
        for (int k = 1; k <= 3; k++)
        {
            CuentaSegura c = new CuentaSegura(10000);
            Thread ing = new Thread(() => { for (int i = 0; i < 500000; i++) c.Ingresar(10); });
            Thread ret = new Thread(() => { for (int i = 0; i < 500000; i++) c.Retirar(10); });
            ing.Start();
            ret.Start();
            ing.Join();
            ret.Join();
            Console.WriteLine($"Ejecucion {k} - Saldo final: {c.Saldo} (esperado 10000)");
        }

        Console.WriteLine("===== PARTE B: retirar sin saldo =====");
        CuentaEspera cuenta = new CuentaEspera(0);

        Thread retirador = new Thread(() => cuenta.Retirar(50));
        retirador.Name = "Retirador";

        Thread ingresador = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                Thread.Sleep(100);
                cuenta.Ingresar(10);
            }
        });
        ingresador.Name = "Ingresador";

        retirador.Start();
        ingresador.Start();
        retirador.Join();
        ingresador.Join();

        Console.WriteLine($"Saldo final: {cuenta.Saldo} (esperado 0)");
    }
}
