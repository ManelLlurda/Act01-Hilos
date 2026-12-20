using System.Threading;

// Cola circular monitorizada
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
            Monitor.PulseAll(cerrojo); // (1) avisa a los consumidores de que ya hay un dato
        }
    }

    public int Extraer()
    {
        lock (cerrojo)
        {
            while (ocupados == 0) // (2) si la cola esta vacia el consumidor espera
                Monitor.Wait(cerrojo);
            int x = datos[sigSal];
            sigSal = (sigSal + 1) % datos.Length; // (3) avanza a la siguiente posicion de forma circular
            ocupados--; // (4) hay un dato menos en la cola
            Monitor.PulseAll(cerrojo);
            return x;
        }
    }
}
