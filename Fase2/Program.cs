using System;
using System.Diagnostics;

namespace Fase2
{
    /// <summary>Guarda un registro de datos. Es un struct para que no se pueda cambiar una vez creado.</summary>
    public struct RegistroDatos
    {
        /// <summary>Numero con el que se va a ordenar.</summary>
        public int Id { get; }

        /// <summary>Texto que simula una firma de integridad (hash).</summary>
        public string HashValidacion { get; }

        /// <summary>Simula el tamaño del registro en bytes, tiene que ser mayor a 0.</summary>
        public double PesoBytes { get; }

        /// <summary>Crea el registro validando los tres campos.</summary>
        /// <param name="id">Identificador, debe ser mayor a 0.</param>
        /// <param name="hashValidacion">Texto de validacion, no puede estar vacio.</param>
        /// <param name="pesoBytes">Peso en bytes, debe ser mayor a 0.</param>
        /// <exception cref="ArgumentException">Si el id es 0 o negativo.</exception>
        /// <exception cref="ArgumentNullException">Si el hash es nulo o vacio.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Si el peso es 0 o negativo.</exception>
        public RegistroDatos(int id, string hashValidacion, double pesoBytes)
        {
            if (id <= 0)
                throw new ArgumentException("El Id debe ser mayor a 0.", nameof(id));

            if (string.IsNullOrEmpty(hashValidacion))
                throw new ArgumentNullException(nameof(hashValidacion), "HashValidacion no puede ser nulo ni vacío.");

            if (pesoBytes <= 0.0)
                throw new ArgumentOutOfRangeException(nameof(pesoBytes), "PesoBytes debe ser mayor a 0.");

            Id = id;
            HashValidacion = hashValidacion;
            PesoBytes = pesoBytes;
        }

        /// <summary>Muestra el registro en un formato facil de leer.</summary>
        public override string ToString()
        {
            return $"Id: {Id,6} | Hash: {HashValidacion.Substring(0, 8)}... | Peso: {PesoBytes:F2} bytes";
        }
    }

    public static class Program
    {
        // Contadores globales para medir cada algoritmo por separado.
        private static int contadorComparaciones = 0;
        private static int contadorIntercambios = 0;
        private static int contadorLlamadas = 0;

        /// <summary>Genera un arreglo de registros aleatorios usando una semilla fija para que sea reproducible.</summary>
        /// <param name="cantidad">Cuantos registros generar.</param>
        /// <returns>El arreglo de registros generados.</returns>
        public static RegistroDatos[] GenerarArregloAleatorio(int cantidad)
        {
            Random rnd = new Random(42); // Semilla fija: siempre genera los mismos datos
            RegistroDatos[] arreglo = new RegistroDatos[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                arreglo[i] = new RegistroDatos(
                    id: rnd.Next(1, 100_001),
                    hashValidacion: Guid.NewGuid().ToString(),
                    pesoBytes: 1.0 + rnd.NextDouble() * 9999);
            }

            return arreglo;
        }

        /// <summary>Ordena por Selection Sort (de la Fase 1, adaptado a este struct) y cuenta operaciones.</summary>
        /// <param name="arr">Arreglo a ordenar.</param>
        public static void OrdenarPorSeleccion(RegistroDatos[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int indiceMinimo = i;

                for (int j = i + 1; j < arr.Length; j++)
                {
                    contadorComparaciones++;
                    if (arr[j].Id < arr[indiceMinimo].Id)
                        indiceMinimo = j;
                }

                if (indiceMinimo != i)
                {
                    (arr[i], arr[indiceMinimo]) = (arr[indiceMinimo], arr[i]);
                    contadorIntercambios++;
                }
            }
        }

        /// <summary>Reordena el subarreglo alrededor de un pivote (esquema de Lomuto, pivote = ultimo elemento).</summary>
        /// <param name="arr">Arreglo sobre el que se trabaja.</param>
        /// <param name="bajo">Indice inicial del rango.</param>
        /// <param name="alto">Indice final del rango (aqui esta el pivote).</param>
        /// <returns>El indice final donde quedo el pivote.</returns>
        private static int Particionar(RegistroDatos[] arr, int bajo, int alto)
        {
            RegistroDatos pivote = arr[alto];
            int i = bajo - 1;

            for (int j = bajo; j < alto; j++)
            {
                if (arr[j].Id <= pivote.Id)
                {
                    i++;
                    (arr[i], arr[j]) = (arr[j], arr[i]);
                }
            }

            (arr[i + 1], arr[alto]) = (arr[alto], arr[i + 1]);
            return i + 1;
        }

        /// <summary>Ordena el arreglo de forma recursiva usando QuickSort.</summary>
        /// <param name="arr">Arreglo a ordenar.</param>
        /// <param name="bajo">Indice inicial del rango a ordenar.</param>
        /// <param name="alto">Indice final del rango a ordenar.</param>
        public static void QuickSort(RegistroDatos[] arr, int bajo, int alto)
        {
            contadorLlamadas++;

            if (bajo < alto)
            {
                int indicePivote = Particionar(arr, bajo, alto);
                QuickSort(arr, bajo, indicePivote - 1);
                QuickSort(arr, indicePivote + 1, alto);
            }
        }

        /// <summary>Revisa que el arreglo quedo ordenado ascendentemente por Id.</summary>
        /// <param name="arr">Arreglo a verificar.</param>
        /// <returns>True si esta bien ordenado.</returns>
        private static bool EstaOrdenado(RegistroDatos[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
                if (arr[i].Id > arr[i + 1].Id)
                    return false;
            return true;
        }

        public static void Main()
        {
            const int tamano = 10_000;
            RegistroDatos[] arregloOriginal = GenerarArregloAleatorio(tamano);

            // Clonamos para que ambos algoritmos ordenen exactamente los mismos datos
            RegistroDatos[] copiaSeleccion = (RegistroDatos[])arregloOriginal.Clone();
            RegistroDatos[] copiaQuickSort = (RegistroDatos[])arregloOriginal.Clone();

            // --- Benchmark 1: Selection Sort ---
            contadorComparaciones = 0;
            contadorIntercambios = 0;
            Stopwatch swSeleccion = Stopwatch.StartNew();
            OrdenarPorSeleccion(copiaSeleccion);
            swSeleccion.Stop();

            // --- Benchmark 2: QuickSort ---
            contadorLlamadas = 0;
            Stopwatch swQuickSort = Stopwatch.StartNew();
            QuickSort(copiaQuickSort, 0, copiaQuickSort.Length - 1);
            swQuickSort.Stop();

            // --- Verificacion de correctitud ---
            bool seleccionOk = EstaOrdenado(copiaSeleccion);
            bool quickSortOk = EstaOrdenado(copiaQuickSort);

            // --- Reporte comparativo ---
            Console.WriteLine("============================================================");
            Console.WriteLine($"   REPORTE COMPARATIVO DE ORDENAMIENTO (n = {tamano:N0})");
            Console.WriteLine("============================================================");
            Console.WriteLine("Algoritmo             : Selection Sort");
            Console.WriteLine($"Comparaciones         : {contadorComparaciones:N0}");
            Console.WriteLine($"Intercambios          : {contadorIntercambios:N0}");
            Console.WriteLine($"Tiempo de ejecucion   : {swSeleccion.Elapsed.TotalMilliseconds:F3} ms");
            Console.WriteLine($"Ordenado correctamente: {seleccionOk}");
            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine("Algoritmo             : QuickSort");
            Console.WriteLine($"Llamadas recursivas   : {contadorLlamadas:N0}");
            Console.WriteLine($"Tiempo de ejecucion   : {swQuickSort.Elapsed.TotalMilliseconds:F3} ms");
            Console.WriteLine($"Ordenado correctamente: {quickSortOk}");
            Console.WriteLine("------------------------------------------------------------");

            double ratio = swSeleccion.Elapsed.TotalMilliseconds / swQuickSort.Elapsed.TotalMilliseconds;
            Console.WriteLine($"Ratio de velocidad    : QuickSort fue {ratio:F1}x mas rapido");
            Console.WriteLine("============================================================");
        }
    }
}
