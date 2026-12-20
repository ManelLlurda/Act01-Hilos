using System;
using System.Threading;

// Error B corregido: hay que esperar al hilo con Join antes de leer el resultado
class CorreccionB
{
    public static void Ejecutar()
    {
        int[] datos = new int[5000000];
        for (int i = 0; i < datos.Length; i++)
            datos[i] = 1;

        Sumador s = new Sumador(datos, 0, datos.Length);
        Thread t = new Thread(s.Run);
        t.Start();
        t.Join(); // linea que faltaba

        Console.WriteLine($"Suma: {s.Resultado} (esperado 5000000)");
    }
}
