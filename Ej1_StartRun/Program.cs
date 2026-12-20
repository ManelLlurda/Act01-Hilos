using System;
using System.Threading;

// ejercicio 1 - Start y Run
class Saludo
{
    private readonly string nombre;

    public Saludo(string nombre)
    {
        this.nombre = nombre;
    }

    public void Run()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"{nombre}: {i}");
            Thread.Sleep(100);
        }
    }
}

class Ej1
{
    static void Main()
    {
        Saludo a = new Saludo("Ana");
        Saludo b = new Saludo("Beto");

        // version original, sin hilos
        // a.Run();
        // b.Run();

        // version con hilos
        Thread hiloA = new Thread(a.Run);
        Thread hiloB = new Thread(b.Run);

        hiloA.Start();
        hiloB.Start();

        // esperar a los dos para que Fin de Main salga el ultimo
        hiloA.Join();
        hiloB.Join();

        Console.WriteLine("Fin de Main");
    }
}
