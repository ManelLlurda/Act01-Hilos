// Guarda el saldo de una cuenta y cuantas operaciones ha tenido
// No lleva lock propio porque el Banco ya bloquea la transferencia entera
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
