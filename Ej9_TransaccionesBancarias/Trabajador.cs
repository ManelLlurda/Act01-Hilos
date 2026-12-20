using System.Threading;

// hilo trabajador: saca transferencias del buffer y las pasa al banco
class Trabajador
{
    private readonly BufferTransacciones buffer;
    private readonly Banco banco;

    public int Procesadas { get; private set; }

    public Trabajador(BufferTransacciones buffer, Banco banco)
    {
        this.buffer = buffer;
        this.banco = banco;
    }

    public void Run()
    {
        while (true)
        {
            Transaccion t = buffer.Extraer();
            if (t.EsFin())
                break; // no quedan transferencias, el trabajador termina solo
            banco.Transferir(t);
            Procesadas++;
        }
    }
}
