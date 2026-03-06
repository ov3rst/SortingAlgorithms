namespace SortingAlgorithms
{
    internal class SelectionSort
    {
        /// <summary>
        /// Método que implementa el algoritmo de ordenamiento Selection Sort para ordenar un arreglo de precios de inventario.
        /// </summary>
        internal static void SelectionSortAlgorithm()
        {
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.WriteLine("║  Ejercicio 2 - Selection sort: Inventario por Precio ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════╝\n");

            int[] prices = { 250, 120, 75, 300, 100, 180, 90, 220 };
            int n = prices.Length;

            Console.WriteLine(" Precios iniciales (en RD$):");
            ShowArray(prices);

            int comparisons = 0;
            int swaps = 0;

            // El algoritmo Selection Sort divide el arreglo en una parte ordenada y otra no ordenada. En cada iteración, encuentra el elemento mínimo de la parte no ordenada y lo intercambia con el primer elemento de esa parte.
            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;

                for (int j = i + 1; j < n; j++)
                {
                    comparisons++;
                    if (prices[j] < prices[minIdx])
                        minIdx = j;
                }

                Console.WriteLine($"\n Iteración {i + 1}: índice mínimo encontrado = {minIdx} (valor RD${prices[minIdx]})");

                if (minIdx != i)
                {
                    int temp = prices[i];
                    prices[i] = prices[minIdx];
                    prices[minIdx] = temp;
                    swaps++;
                }
                else
                {
                    Console.WriteLine("   (sin intercambios)");
                }

                ShowArray(prices, i + 1);
            }

            Console.WriteLine($"\n Resultados:");
            Console.WriteLine($"   Comparaciones : {comparisons}");
            Console.WriteLine($"   Intercambios  : {swaps}");
            Console.WriteLine("\n Inventario ordenado por precio de manera ascendente.\n");
        }

        // Método auxiliar para mostrar el arreglo de precios, indicando hasta qué índice está ordenado.
        static void ShowArray(int[] arr, int sortedUntil = 0)
        {
            Console.Write("   [");
            for (int i = 0; i < arr.Length; i++)
            {
                if (i < sortedUntil)
                    Console.Write($"{arr[i]}");
                else
                    Console.Write(arr[i].ToString());

                if (i < arr.Length - 1) Console.Write(", ");
            }
            Console.WriteLine("]");
        }
    }
}
