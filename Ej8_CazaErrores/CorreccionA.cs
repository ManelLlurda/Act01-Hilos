using System;
using System.Threading;

// error A corregido: se crean hilos y se llama a Start en vez de a Run
class CorreccionA
{
    public static void Ejecutar()
    {
        Hilo uno = new Hilo("Jamaica");
        Hilo dos = new Hilo("Fiji");

        Thread t1 = new Thread(uno.Run);
        Thread t2 = new Thread(dos.Run);
        t1.Start();
        t2.Start();
        t1.Join();
        t2.Join();

        Console.WriteLine("Los dos hilos han trabajado a la vez");
    }
}
