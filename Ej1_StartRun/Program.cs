using System;
using System.Threading;

// Ejercicio 1 - Start() y Run()
// Ana y Beto escriben a la vez usando hilos y Main espera con Join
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

        // Version original, se ejecuta todo en el hilo de Main uno detras de otro
        // a.Run();
        // b.Run();

        // Version con hilos, cada saludo va en su propio hilo
        Thread hiloA = new Thread(a.Run);
        Thread hiloB = new Thread(b.Run);

        hiloA.Start();
        hiloB.Start();

        // Main espera a que acaben los dos hilos para que el mensaje salga el ultimo
        hiloA.Join();
        hiloB.Join();

        Console.WriteLine("Fin de Main");
    }
}
