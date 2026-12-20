using System.Threading;

// cola circular monitorizada
class Cola
{
    private readonly int[] datos;
    private int sigEnt, sigSal, ocupados;
    private readonly object cerrojo = new object();

    public Cola(int tam)
    {
        datos = new int[tam];
    }

    public void Almacenar(int x)
    {
        lock (cerrojo)
        {
            while (ocupados == datos.Length)
                Monitor.Wait(cerrojo);
            datos[sigEnt] = x;
            sigEnt = (sigEnt + 1) % datos.Length;
            ocupados++;
            Monitor.PulseAll(cerrojo); // hueco 1: avisa de que ya hay un dato
        }
    }

    public int Extraer()
    {
        lock (cerrojo)
        {
            while (ocupados == 0) // hueco 2: si esta vacia espera
                Monitor.Wait(cerrojo);
            int x = datos[sigSal];
            sigSal = (sigSal + 1) % datos.Length; // hueco 3: avanza una posicion
            ocupados--; // hueco 4: hay uno menos
            Monitor.PulseAll(cerrojo);
            return x;
        }
    }
}
