using System;

namespace Fase4
{
    /// <summary>Guarda un registro de datos: un Id, un nombre y un monto.</summary>
    public struct RegistroDatos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Monto { get; set; }

        public RegistroDatos(int id, string nombre, decimal monto)
        {
            Id = id;
            Nombre = nombre;
            Monto = monto;
        }
    }

    /// <summary>Un nodo individual de la lista enlazada. Vive en el Heap porque es una clase.</summary>
    public class NodoRegistro
    {
        public RegistroDatos Dato { get; set; }
        public NodoRegistro? Siguiente { get; set; }

        public NodoRegistro(RegistroDatos dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }

    /// <summary>La lista enlazada completa. Solo guarda la cabeza y un contador.</summary>
    public class TablaDinamica
    {
        private NodoRegistro? cabeza;
        private int contadorRegistros;

        public TablaDinamica()
        {
            cabeza = null;
            contadorRegistros = 0;
        }

        public int Cantidad => contadorRegistros;

        /// <summary>Agrega un nuevo nodo al frente. O(1).</summary>
        public void InsertarInicio(RegistroDatos nuevoRegistro)
        {
            NodoRegistro nuevoNodo = new NodoRegistro(nuevoRegistro);
            nuevoNodo.Siguiente = cabeza;
            cabeza = nuevoNodo;
            contadorRegistros++;
        }

        /// <summary>Agrega un nuevo nodo al final, recorriendo toda la cadena. O(n).</summary>
        public void InsertarFinal(RegistroDatos nuevoRegistro)
        {
            NodoRegistro nuevoNodo = new NodoRegistro(nuevoRegistro);

            if (cabeza == null)
            {
                cabeza = nuevoNodo;
            }
            else
            {
                NodoRegistro actual = cabeza;
                while (actual.Siguiente != null)
                    actual = actual.Siguiente;

                actual.Siguiente = nuevoNodo;
            }

            contadorRegistros++;
        }

        /// <summary>Busca un registro por Id y lo quita, reconectando los punteros. O(n).</summary>
        /// <returns>True si lo encontró y eliminó, false si no existía.</returns>
        public bool EliminarPorId(int idTarget)
        {
            if (cabeza == null) return false;

            if (cabeza.Dato.Id == idTarget)
            {
                cabeza = cabeza.Siguiente;
                contadorRegistros--;
                return true;
            }

            NodoRegistro anterior = cabeza;
            NodoRegistro? actual = cabeza.Siguiente;

            while (actual != null)
            {
                if (actual.Dato.Id == idTarget)
                {
                    anterior.Siguiente = actual.Siguiente;
                    contadorRegistros--;
                    return true;
                }

                anterior = actual;
                actual = actual.Siguiente;
            }

            return false;
        }

        /// <summary>Convierte la lista completa en un arreglo. O(n).</summary>
        public RegistroDatos[] ObtenerComoArreglo()
        {
            RegistroDatos[] resultado = new RegistroDatos[contadorRegistros];
            NodoRegistro? actual = cabeza;
            int i = 0;

            while (actual != null)
            {
                resultado[i] = actual.Dato;
                actual = actual.Siguiente;
                i++;
            }

            return resultado;
        }

        /// <summary>Imprime todos los registros en consola, de cabeza a cola.</summary>
        public void MostrarTodos()
        {
            if (cabeza == null)
            {
                Console.WriteLine("La lista está vacía. No hay registros para mostrar.");
                return;
            }

            NodoRegistro? actual = cabeza;
            while (actual != null)
            {
                Console.WriteLine($"  Id: {actual.Dato.Id} | Nombre: {actual.Dato.Nombre} | Monto: {actual.Dato.Monto:C}");
                actual = actual.Siguiente;
            }
        }
    }

    public static class Program
    {
        // Cache del arreglo ordenado, para que la búsqueda binaria no reordene cada vez.
        private static RegistroDatos[]? arregloOrdenado = null;

        /// <summary>Reordena el subarreglo alrededor de un pivote (esquema de Lomuto).</summary>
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
        public static void QuickSort(RegistroDatos[] arr, int bajo, int alto)
        {
            if (bajo < alto)
            {
                int indicePivote = Particionar(arr, bajo, alto);
                QuickSort(arr, bajo, indicePivote - 1);
                QuickSort(arr, indicePivote + 1, alto);
            }
        }

        /// <summary>Busca un registro por Id en un arreglo ya ordenado, usando búsqueda binaria.</summary>
        /// <param name="arrOrdenado">Arreglo ordenado ascendentemente por Id.</param>
        /// <param name="idBuscado">El Id a buscar.</param>
        /// <returns>El registro encontrado (o null) y el número de comparaciones realizadas.</returns>
        public static (RegistroDatos? registro, int comparaciones) BuscarRegistroIndexado(RegistroDatos[] arrOrdenado, int idBuscado)
        {
            if (arrOrdenado == null || arrOrdenado.Length == 0)
                return (null, 0);

            int izq = 0;
            int der = arrOrdenado.Length - 1;
            int comparaciones = 0;

            while (izq <= der)
            {
                int medio = izq + (der - izq) / 2;
                comparaciones++;

                if (arrOrdenado[medio].Id == idBuscado)
                    return (arrOrdenado[medio], comparaciones);
                else if (arrOrdenado[medio].Id < idBuscado)
                    izq = medio + 1;
                else
                    der = medio - 1;
            }

            return (null, comparaciones);
        }

        // ---- Opciones del Menú Maestro ----

        private static void EjecutarInsercion(TablaDinamica dataCore)
        {
            Console.Write("Id: ");
            if (!int.TryParse(Console.ReadLine() ?? "", out int id))
            {
                Console.WriteLine("ERROR: el Id debe ser un número entero.");
                return;
            }

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? "";

            Console.Write("Monto: ");
            if (!decimal.TryParse(Console.ReadLine() ?? "", out decimal monto))
            {
                Console.WriteLine("ERROR: el monto debe ser un número válido.");
                return;
            }

            dataCore.InsertarFinal(new RegistroDatos(id, nombre, monto));
            arregloOrdenado = null; // el índice quedó desactualizado, hay que reconstruirlo
            Console.WriteLine($"Registro {id} insertado correctamente.");
        }

        private static void EjecutarEliminacion(TablaDinamica dataCore)
        {
            Console.Write("Id a eliminar: ");
            if (!int.TryParse(Console.ReadLine() ?? "", out int id))
            {
                Console.WriteLine("ERROR: el Id debe ser un número entero.");
                return;
            }

            bool eliminado = dataCore.EliminarPorId(id);
            arregloOrdenado = null;

            Console.WriteLine(eliminado
                ? $"Registro {id} eliminado correctamente."
                : $"No se encontró ningún registro con Id {id}.");
        }

        private static void EjecutarMostrar(TablaDinamica dataCore)
        {
            Console.WriteLine($"\n--- Registros actuales ({dataCore.Cantidad}) ---");
            dataCore.MostrarTodos();
        }

        private static void EjecutarIndexado(TablaDinamica dataCore)
        {
            arregloOrdenado = dataCore.ObtenerComoArreglo();

            if (arregloOrdenado.Length == 0)
            {
                Console.WriteLine("La lista está vacía, no hay nada que indexar.");
                return;
            }

            QuickSort(arregloOrdenado, 0, arregloOrdenado.Length - 1);
            Console.WriteLine($"Índice construido y ordenado: {arregloOrdenado.Length} registros listos para búsqueda binaria.");
        }

        private static void EjecutarBusqueda()
        {
            if (arregloOrdenado == null)
            {
                Console.WriteLine("Primero debes indexar y ordenar (opción 4) antes de buscar.");
                return;
            }

            Console.Write("Id a buscar: ");
            if (!int.TryParse(Console.ReadLine() ?? "", out int id))
            {
                Console.WriteLine("ERROR: el Id debe ser un número entero.");
                return;
            }

            var (registro, comparaciones) = BuscarRegistroIndexado(arregloOrdenado, id);

            if (registro != null)
            {
                Console.WriteLine($"Encontrado -> Id: {registro.Value.Id} | Nombre: {registro.Value.Nombre} | Monto: {registro.Value.Monto:C}");
                Console.WriteLine($"Comparaciones realizadas: {comparaciones}");
            }
            else
            {
                Console.WriteLine($"Id {id} no encontrado. Comparaciones realizadas: {comparaciones}");
            }
        }

        private static void MostrarMenu(int cantidadActual)
        {
            Console.WriteLine("\n===========================================");
            Console.WriteLine(" DATACORE v4.0 — MENÚ MAESTRO");
            Console.WriteLine($" Registros actuales en memoria: {cantidadActual}");
            Console.WriteLine("===========================================");
            Console.WriteLine(" [1] Insertar nuevo registro");
            Console.WriteLine(" [2] Eliminar registro por Id");
            Console.WriteLine(" [3] Mostrar todos los registros");
            Console.WriteLine(" [4] Indexar y ordenar (QuickSort)");
            Console.WriteLine(" [5] Búsqueda binaria indexada (O(log n))");
            Console.WriteLine(" [0] Salir del sistema");
            Console.WriteLine("===========================================");
            Console.Write("Seleccione una opción: ");
        }

        public static void Main()
        {
            TablaDinamica dataCore = new TablaDinamica();
            int opcion = -1; // valor distinto de 0 para que el bucle no termine por accidente

            do
            {
                MostrarMenu(dataCore.Cantidad);
                string entrada = Console.ReadLine() ?? "";

                try
                {
                    if (!int.TryParse(entrada, out opcion))
                    {
                        Console.WriteLine("ERROR: ingresa un número válido.");
                        opcion = -1; // TryParse deja opcion en 0 al fallar; lo corregimos para no salir del bucle
                        continue;
                    }

                    switch (opcion)
                    {
                        case 1: EjecutarInsercion(dataCore); break;
                        case 2: EjecutarEliminacion(dataCore); break;
                        case 3: EjecutarMostrar(dataCore); break;
                        case 4: EjecutarIndexado(dataCore); break;
                        case 5: EjecutarBusqueda(); break;
                        case 0: Console.WriteLine("Saliendo del sistema. Hasta luego."); break;
                        default: Console.WriteLine("Opción inválida, intenta de nuevo."); break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("ERROR: formato de entrada inválido.");
                    opcion = -1;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inesperado: {ex.Message}");
                    opcion = -1;
                }

            } while (opcion != 0);
        }
    }
}