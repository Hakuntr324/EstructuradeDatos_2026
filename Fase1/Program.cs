using System;
using System.Diagnostics;

namespace Fase1
{
    /// <summary>Guarda un registro de datos. Es un struct para que no se pueda cambiar una vez creado.</summary>
    public readonly struct RegistroDatos
    {
        /// <summary>Numero con el que se va a ordenar.</summary>
        public int Id { get; }

        /// <summary>Un codigo que simula un checksum, no se usa para ordenar.</summary>
        public long HashValidacion { get; }

        /// <summary>Cuanto pesa el registro en bytes, tiene que ser mayor a 0.</summary>
        public int PesoBytes { get; }

        /// <summary>Crea el registro y checa que PesoBytes no sea 0 o negativo.</summary>
        /// <param name="id">Numero de identificacion.</param>
        /// <param name="hash">Codigo de verificacion.</param>
        /// <param name="pesoBytes">Peso en bytes, debe ser mayor a 0.</param>
        /// <exception cref="ArgumentException">Se lanza si pesoBytes es 0 o negativo.</exception>
        public RegistroDatos(int id, long hash, int pesoBytes)
        {
            if (pesoBytes <= 0)
                throw new ArgumentException(
                    "PesoBytes debe ser mayor a 0. Un registro no puede tener tamaño nulo o negativo.",
                    nameof(pesoBytes));

            Id = id;
            HashValidacion = hash;
            PesoBytes = pesoBytes;
        }

        /// <summary>Muestra el registro en un formato facil de leer.</summary>
        public override string ToString()
        {
            return $"Id: {Id,4} | Hash: {HashValidacion,20} | Peso: {PesoBytes} bytes";
        }
    }

    /// <summary>Guarda los resultados del ordenamiento: cuantas comparaciones, cuantos swaps y el tiempo.</summary>
    public class MetricasOrdenacion
    {
        /// <summary>Cuantas veces se comparo un elemento con otro.</summary>
        public int TotalComparaciones { get; set; }

        /// <summary>Cuantas veces se intercambiaron dos elementos.</summary>
        public int TotalIntercambios { get; set; }

        /// <summary>Cuanto tiempo tardo en ordenar, en milisegundos.</summary>
        public double TiempoMs { get; set; }
    }

    public static class Program
    {
        /// <summary>Ordena el arreglo de menor a mayor usando Selection Sort y va contando comparaciones y swaps.</summary>
        /// <param name="arr">El arreglo que se va a ordenar.</param>
        /// <returns>Un objeto con las metricas del ordenamiento.</returns>
        public static MetricasOrdenacion OrdenarPorSeleccion(RegistroDatos[] arr)
        {
            int comparaciones = 0;
            int intercambios = 0;

            Stopwatch cronometro = Stopwatch.StartNew();

            for (int i = 0; i < arr.Length - 1; i++)
            {
                int indiceMinimo = i;

                for (int j = i + 1; j < arr.Length; j++)
                {
                    comparaciones++;
                    if (arr[j].Id < arr[indiceMinimo].Id)
                        indiceMinimo = j;
                }

                if (indiceMinimo != i)
                {
                    (arr[i], arr[indiceMinimo]) = (arr[indiceMinimo], arr[i]);
                    intercambios++;
                }
            }

            cronometro.Stop();

            return new MetricasOrdenacion
            {
                TotalComparaciones = comparaciones,
                TotalIntercambios = intercambios,
                TiempoMs = cronometro.Elapsed.TotalMilliseconds
            };
        }

        /// <summary>Punto de entrada: crea 40 registros, los ordena y muestra todo en consola.</summary>
        public static void Main()
        {
            var rng = new Random();
            var arreglo = new RegistroDatos[40];

            try
            {
                for (int i = 0; i < arreglo.Length; i++)
                {
                    arreglo[i] = new RegistroDatos(
                        id: rng.Next(1, 1001),
                        hash: rng.NextInt64(),
                        pesoBytes: rng.Next(10, 5001));
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error al crear registro: {ex.Message}");
                return;
            }

            Console.WriteLine("=== ESTADO INICIAL ===");
            foreach (var r in arreglo)
                Console.WriteLine(r);

            MetricasOrdenacion metricas = OrdenarPorSeleccion(arreglo);

            Console.WriteLine("\n=== ESTADO FINAL ORDENADO ===");
            foreach (var r in arreglo)
                Console.WriteLine(r);

            Console.WriteLine("\n=== METRICAS DE ORDENAMIENTO ===");
            Console.WriteLine($"Comparaciones realizadas : {metricas.TotalComparaciones}");
            Console.WriteLine($"Intercambios reales       : {metricas.TotalIntercambios}");
            Console.WriteLine($"Tiempo de ejecucion (ms)  : {metricas.TiempoMs:F4}");
        }
    }
}