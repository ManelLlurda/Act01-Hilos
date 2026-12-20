using System.Threading;

// version original, sin proteccion. Pierde incrementos
class Contador
{
    public int Valor;

    public void Incrementar()
    {
        Valor++;
    }
}

// version corregida con lock sobre un objeto privado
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

// version con Interlocked, Valor tiene que ser un campo para usar ref
class ContadorInterlocked
{
    public int Valor;

    public void Incrementar()
    {
        Interlocked.Increment(ref Valor);
    }
}
