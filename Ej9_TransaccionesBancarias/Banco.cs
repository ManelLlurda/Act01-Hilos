using System;

// banco con 5 cuentas de 1000 euros
class Banco
{
    public const int NUM_CUENTAS = 5;
    public const int SALDO_INICIAL = 1000;

    private readonly CuentaBancaria[] cuentas = new CuentaBancaria[NUM_CUENTAS];
    private readonly object cerrojo = new object();

    public int Aplicadas { get; private set; }
    public int Rechazadas { get; private set; }

    public Banco()
    {
        for (int i = 0; i < NUM_CUENTAS; i++)
        {
            cuentas[i] = new CuentaBancaria(SALDO_INICIAL);
        }
    }

    // toda la transferencia dentro del lock para que no se pueda partir
    // uso un solo cerrojo para todo el banco asi no hay interbloqueos
    public void Transferir(Transaccion t)
    {
        lock (cerrojo)
        {
            CuentaBancaria origen = cuentas[t.Origen];
            CuentaBancaria destino = cuentas[t.Destino];

            if (origen.Saldo < t.Cantidad)
            {
                Rechazadas++;
                return;
            }

            origen.Reintegro(t.Cantidad);
            destino.Ingreso(t.Cantidad);
            Aplicadas++;
        }
    }

    public int SaldoTotal()
    {
        lock (cerrojo)
        {
            int total = 0;
            foreach (CuentaBancaria c in cuentas)
                total += c.Saldo;
            return total;
        }
    }

    public void MostrarSaldos()
    {
        lock (cerrojo)
        {
            for (int i = 0; i < NUM_CUENTAS; i++)
            {
                Console.WriteLine($"Cuenta {i}: {cuentas[i].Saldo} euros ({cuentas[i].NumTrans} movimientos)");
            }
        }
    }
}
