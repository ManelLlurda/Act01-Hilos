using System;
using System.Threading;

// ejercicio 4 - Estados de un hilo
class Ej4
{
    static void Main()
    {
        Thread t = new Thread(() => Thread.Sleep(500));

        Console.WriteLine("IsAlive antes de Start: " + t.IsAlive); // pregunta 3
        Console.WriteLine(t.ThreadState); // (1)

        t.Start();
        Console.WriteLine(t.ThreadState); // (2)

        Thread.Sleep(100);
        Console.WriteLine(t.ThreadState); // (3)

        t.Join();
        Console.WriteLine(t.ThreadState); // (4)
        Console.WriteLine(t.IsAlive);     // (5)
    }
}
