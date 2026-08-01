using System;

namespace Fase3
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
        /// <summary>El dato que este nodo guarda.</summary>
        public RegistroDatos Dato { get; set; }

        /// <summary>Referencia al siguiente nodo. Es null si este es el ultimo de la cadena.</summary>
        public NodoRegistro? Siguiente { get; set; }

        public NodoRegistro(RegistroDatos dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }

    /// <summary>La lista enlazada completa. Solo guarda la cabeza y un contador, todo lo demas se llega recorriendo.</summary>
    public class TablaDinamica
    {
        private NodoRegistro? cabeza;
        private int contadorRegistros;

        public TablaDinamica()
        {
            cabeza = null;
            contadorRegistros = 0;
        }

        /// <summary>Cuantos registros hay actualmente en la lista.</summary>
        public int Cantidad => contadorRegistros;

        /// <summary>Agrega un nuevo nodo al frente de la lista. No recorre nada, por eso es O(1).</summary>
        /// <param name="nuevoRegistro">El dato a insertar.</param>
        public void InsertarInicio(RegistroDatos nuevoRegistro)
        {
            NodoRegistro nuevoNodo = new NodoRegistro(nuevoRegistro);
            nuevoNodo.Siguiente = cabeza;
            cabeza = nuevoNodo;
            contadorRegistros++;
        }

        /// <summary>Agrega un nuevo nodo al final de la lista. Recorre toda la cadena, por eso es O(n).</summary>
        /// <param name="nuevoRegistro">El dato a insertar.</param>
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

        /// <summary>Busca un registro por Id y lo quita de la lista, reconectando los punteros.</summary>
        /// <param name="idTarget">El Id del registro a eliminar.</param>
        public void EliminarPorId(int idTarget)
        {
            if (cabeza == null) return;

            // Caso especial: el nodo a eliminar es la cabeza
            if (cabeza.Dato.Id == idTarget)
            {
                cabeza = cabeza.Siguiente;
                contadorRegistros--;
                return;
            }

            NodoRegistro anterior = cabeza;
            NodoRegistro? actual = cabeza.Siguiente;

            while (actual != null)
            {
                if (actual.Dato.Id == idTarget)
                {
                    anterior.Siguiente = actual.Siguiente;
                    contadorRegistros--;
                    return;
                }

                anterior = actual;
                actual = actual.Siguiente;
            }
        }

        /// <summary>Convierte la lista completa en un arreglo, para poder usarla con QuickSort.</summary>
        /// <returns>Un arreglo con todos los registros de la lista, en orden.</returns>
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
    }

    public static class Program
    {
        /// <summary>Reordena el subarreglo alrededor de un pivote (esquema de Lomuto), heredado de la Fase 2.</summary>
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

        /// <summary>Ordena el arreglo de forma recursiva usando QuickSort, heredado de la Fase 2.</summary>
        public static void QuickSort(RegistroDatos[] arr, int bajo, int alto)
        {
            if (bajo < alto)
            {
                int indicePivote = Particionar(arr, bajo, alto);
                QuickSort(arr, bajo, indicePivote - 1);
                QuickSort(arr, indicePivote + 1, alto);
            }
        }

        public static void Main()
        {
            TablaDinamica dataCore = new TablaDinamica();

            // Paso 1: Insertar 15 registros dinámicos
            for (int i = 1; i <= 15; i++)
            {
                RegistroDatos reg = new RegistroDatos(i, $"Transacción-{i}", i * 100.0m);
                dataCore.InsertarFinal(reg);
                Console.WriteLine($"[INSERT] Registro {i} añadido a la cadena.");
            }

            // Paso 2: Eliminar 2 registros específicos
            Console.WriteLine("\n--- Eliminando registros con Id 5 y Id 11 ---");
            dataCore.EliminarPorId(5);
            dataCore.EliminarPorId(11);
            Console.WriteLine("Cadena reestructurada exitosamente. Sin NullReferenceException.");

            // Paso 3: Convertir a arreglo y ordenar con QuickSort (Fase 2)
            RegistroDatos[] arreglo = dataCore.ObtenerComoArreglo();
            Console.WriteLine($"\nRegistros en arreglo: {arreglo.Length} (esperado: 13)");

            QuickSort(arreglo, 0, arreglo.Length - 1);

            Console.WriteLine("\n--- Arreglo ordenado por Id (QuickSort) ---");
            foreach (var r in arreglo)
                Console.WriteLine($"  Id: {r.Id} | Nombre: {r.Nombre} | Monto: {r.Monto:C}");
        }
    }
}
