namespace SortingAlgorithms
{
    internal class InsertionSort
    {
        /// <summary>
        /// Método que implementa el algoritmo de ordenamiento Insertion Sort para ordenar un arreglo de tiempos de llegada de corredores.
        /// </summary>
        internal static void InsertionSortAlgorithm()
        {
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.WriteLine("║  Ejercicio 3 — Insertion sort: Tiempos de Llegada    ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════╝\n");

            int[] times = { 58, 54, 60, 52, 57, 56, 59 };
            int n = times.Length;

            Console.WriteLine(" Tiempos de llegada registrados (en segundos):");
            Console.Write("   Entrada: [");
            Console.WriteLine(string.Join(", ", times) + "]\n");

            int comparisons = 0;
            int shifts = 0;

            // El algoritmo Insertion Sort construye la lista ordenada de izquierda a derecha, tomando cada elemento y colocándolo en su posición correcta dentro de la parte ya ordenada.
            for (int i = 1; i < n; i++)
            {
                int key = times[i];
                int j = i - 1;

                Console.WriteLine($" Paso {i}: insertar clave = {key}s");

                // Desplazar hacia la derecha todos los elementos mayores que clave
                while (j >= 0 && times[j] > key)
                {
                    comparisons++;
                    times[j + 1] = times[j];
                    j--;
                    shifts++;
                }

                // También contar la comparación que rompe el while (si llega a haber)
                if (j >= 0) comparisons++;

                times[j + 1] = key;   // insertar en la posición correcta

                Console.Write($"   Estado : [");
                for (int k = 0; k < n; k++)
                {
                    if (k == j + 1)
                        Console.Write($"→{times[k]}←");
                    else
                        Console.Write(times[k].ToString());

                    if (k < n - 1) Console.Write(", ");
                }
                Console.WriteLine("]");
            }

            Console.WriteLine($"\n Resultados:");
            Console.WriteLine($"   Comparaciones  : {comparisons}");
            Console.WriteLine($"   Desplazamientos: {shifts}");
            Console.WriteLine("\n Lista de tiempos ordenada en tiempo real.\n");
        }
    }
}
