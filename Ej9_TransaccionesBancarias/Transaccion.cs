// datos de una transferencia
class Transaccion
{
    public int Origen { get; }
    public int Destino { get; }
    public int Cantidad { get; }

    public Transaccion(int origen, int destino, int cantidad)
    {
        Origen = origen;
        Destino = destino;
        Cantidad = cantidad;
    }

    // valor especial para decirle a un trabajador que ya no hay mas
    public static readonly Transaccion FIN = new Transaccion(-1, -1, 0);

    public bool EsFin()
    {
        return this == FIN;
    }
}
