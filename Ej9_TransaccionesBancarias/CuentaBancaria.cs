// saldo de una cuenta
// el lock lo hace el banco
class CuentaBancaria
{
    public int Saldo { get; private set; }
    public int NumTrans { get; private set; }

    public CuentaBancaria(int saldoInicial)
    {
        Saldo = saldoInicial;
    }

    public void Ingreso(int cant)
    {
        Saldo += cant;
        NumTrans++;
    }

    public void Reintegro(int cant)
    {
        Saldo -= cant;
        NumTrans++;
    }
}
