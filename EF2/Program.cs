using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            int[] calificaciones = new int[100];
            Random rng = new Random();

            for (int i = 0; i < calificaciones.Length; i++)
            {
                calificaciones[i] = rng.Next(0, 101);
            }

            Console.WriteLine("=== Estado inicial: calificaciones desordenadas ===");
            ImprimirArreglo(calificaciones);

            int[] calificacionesTradicional = (int[])calificaciones.Clone();
            int[] calificacionesOptimizado = (int[])calificaciones.Clone();

            Console.WriteLine("\n[Ejecutando Bubble Sort Tradicional...]");
            OrdenarPorBurbuja(calificacionesTradicional);

            Console.WriteLine("\n[Ejecutando Bubble Sort Optimizado...]");
            OrdenarPorBurbujaOptimizado(calificacionesOptimizado);

            Console.WriteLine("\n=== Estado final: calificaciones ordenadas (menor a mayor) ===");
            ImprimirArreglo(calificacionesOptimizado);
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine($"\n[ERROR] Índice fuera de rango detectado: {ex.Message}");
            Console.WriteLine("Revisa los límites de tus ciclos for anidados.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ERROR inesperado]: {ex.Message}");
        }
    }

    static void ImprimirArreglo(int[] arr)
    {
        Console.WriteLine(string.Join(", ", arr));
    }

    static void OrdenarPorBurbuja(int[] arr)
    {
        int n = arr.Length;
        int contadorIntercambios = 0;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    contadorIntercambios++;
                }
            }
        }
        Console.WriteLine($"Total de intercambios realizados (Tradicional): {contadorIntercambios}");
    }

    static void OrdenarPorBurbujaOptimizado(int[] arr)
    {
        int n = arr.Length;
        int contadorIntercambios = 0;
        bool swapped;

        for (int i = 0; i < n - 1; i++)
        {
            swapped = false;
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    contadorIntercambios++;
                    swapped = true;
                }
            }
            if (!swapped)
                break;
        }
        Console.WriteLine($"Total de intercambios realizados (Optimizado): {contadorIntercambios}");
    }
}
