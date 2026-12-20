using System;
using System.IO;

// Hilo lector: genera las transferencias y las mete en el buffer
// Si se le pasa un archivo las lee de ahi (parte opcional)
class Lector
{
    public const int NUM_TRANSFERENCIAS = 200;

    private readonly BufferTransacciones buffer;
    private readonly int numTrabajadores;
    private readonly string archivo;

    public int Generadas { get; private set; }

    public Lector(BufferTransacciones buffer, int numTrabajadores, string archivo)
    {
        this.buffer = buffer;
        this.numTrabajadores = numTrabajadores;
        this.archivo = archivo;
    }

    public void Run()
    {
        if (archivo == null)
            Generar();
        else
            LeerArchivo();

        // Un FIN para cada trabajador, cada uno se lleva uno y termina
        for (int i = 0; i < numTrabajadores; i++)
        {
            buffer.Almacenar(Transaccion.FIN);
        }
    }

    private void Generar()
    {
        Random rnd = new Random();
        for (int i = 0; i < NUM_TRANSFERENCIAS; i++)
        {
            int origen = rnd.Next(Banco.NUM_CUENTAS);
            int destino = rnd.Next(Banco.NUM_CUENTAS);
            while (destino == origen)
            {
                destino = rnd.Next(Banco.NUM_CUENTAS);
            }
            int cantidad = rnd.Next(1, 601); // entre 1 y 600
            buffer.Almacenar(new Transaccion(origen, destino, cantidad));
            Generadas++;
        }
    }

    // Formato de cada linea: origen;destino;cantidad
    private void LeerArchivo()
    {
        foreach (string linea in File.ReadAllLines(archivo))
        {
            if (linea.Trim() == "") continue;
            string[] partes = linea.Split(';');
            int origen = int.Parse(partes[0]);
            int destino = int.Parse(partes[1]);
            int cantidad = int.Parse(partes[2]);
            buffer.Almacenar(new Transaccion(origen, destino, cantidad));
            Generadas++;
        }
    }
}
