using System;
using System.Threading;

// Error D corregido: PulseAll solo se puede llamar teniendo el cerrojo, por eso va dentro de un lock
class AvisoD
{
    private readonly object cerrojo = new object();
    private bool listo;

    public void Avisar()
    {
        lock (cerrojo)
        {
            listo = true;
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Esperar()
    {
        lock (cerrojo)
        {
            while (!listo)
                Monitor.Wait(cerrojo);
        }
    }
}

class CorreccionD
{
    public static void Ejecutar()
    {
        AvisoD a = new AvisoD();
        Thread esperando = new Thread(() =>
        {
            a.Esperar();
            Console.WriteLine("El hilo ha recibido el aviso");
        });
        esperando.Start();
        Thread.Sleep(100);
        a.Avisar();
        esperando.Join();
        Console.WriteLine("Sin SynchronizationLockException");
    }
}
