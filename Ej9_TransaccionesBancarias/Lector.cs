using System;

// hilo lector: genera las transferencias y las mete en el buffer
class Lector
{
    public const int NUM_TRANSFERENCIAS = 200;

    private readonly BufferTransacciones buffer;
    private readonly int numTrabajadores;

    public Lector(BufferTransacciones buffer, int numTrabajadores)
    {
        this.buffer = buffer;
        this.numTrabajadores = numTrabajadores;
    }

    public void Run()
    {
        Random rnd = new Random();
        for (int i = 0; i < NUM_TRANSFERENCIAS; i++)
        {
            int origen = rnd.Next(Banco.NUM_CUENTAS);
            int destino = rnd.Next(Banco.NUM_CUENTAS);
            while (destino == origen)
                destino = rnd.Next(Banco.NUM_CUENTAS);
            int cantidad = rnd.Next(1, 601); // de 1 a 600
            buffer.Almacenar(new Transaccion(origen, destino, cantidad));
        }

        // un FIN para cada trabajador
        for (int i = 0; i < numTrabajadores; i++)
            buffer.Almacenar(Transaccion.FIN);
    }
}
