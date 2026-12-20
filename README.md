# Act01 - Funcionamiento de los hilos en C#

Programacion de Servicios y Procesos - DAM2 - Manel Llurda

Cada ejercicio es un proyecto de consola distinto dentro de la solucion `Act01-Hilos.sln`.

| Carpeta | Ejercicio |
|---|---|
| Ej1_StartRun | Start y Run |
| Ej2_ParesImpares | Pares e impares |
| Ej3_SumaTramos | Suma por tramos con Join |
| Ej4_EstadosHilo | Estados de un hilo |
| Ej5_CondicionCarrera | Condicion de carrera con lock e Interlocked |
| Ej6_CuentaBancaria | Cuenta bancaria con lock, Wait y PulseAll |
| Ej7_ProductorConsumidor | Productor y consumidor con cola monitorizada |
| Ej8_CazaErrores | Versiones corregidas de los errores A a E |
| Ej9_TransaccionesBancarias | Proyecto final de transacciones bancarias |

## Como ejecutar

Abrir la solucion en Visual Studio y elegir el proyecto de inicio, o desde consola:

```
dotnet run --project Ej1_StartRun
```

En el ejercicio 9 se pueden leer las transferencias de un archivo:

```
dotnet run --project Ej9_TransaccionesBancarias -- transferencias.txt
```
