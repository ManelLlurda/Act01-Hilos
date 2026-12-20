using System;
using System.Threading;

// error E corregido: el lock tiene que ser siempre sobre el mismo objeto
class ContadorE
{
    private readonly object cerrojo = new object();
    public int Valor;

    public void Incrementar()
    {
        lock (cerrojo) // antes era lock (new object())
        {
            Valor++;
        }
    }
}

class CorreccionE
{
    public static void Ejecutar()
    {
        ContadorE c = new ContadorE();
        Thread[] t = new Thread[4];
        for (int i = 0; i < 4; i++)
        {
            t[i] = new Thread(() => { for (int j = 0; j < 100000; j++) c.Incrementar(); });
            t[i].Start();
        }
        foreach (Thread h in t) h.Join();
        Console.WriteLine($"Esperado: 400000 Obtenido: {c.Valor}");
    }
}
