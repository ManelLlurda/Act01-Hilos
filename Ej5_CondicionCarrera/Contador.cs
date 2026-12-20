using System.Threading;

// Version original, sin proteccion. Pierde incrementos
class Contador
{
    public int Valor;

    public void Incrementar()
    {
        Valor++;
    }
}

// Version corregida con lock sobre un objeto privado
class ContadorLock
{
    private readonly object cerrojo = new object();
    public int Valor;

    public void Incrementar()
    {
        lock (cerrojo)
        {
            Valor++;
        }
    }
}

// Version corregida con Interlocked. Valor es un campo para poder pasarlo con ref
class ContadorInterlocked
{
    public int Valor;

    public void Incrementar()
    {
        Interlocked.Increment(ref Valor);
    }
}
