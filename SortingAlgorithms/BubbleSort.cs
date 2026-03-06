namespace SortingAlgorithms
{
    internal class BubbleSort
    {
        //Estructura para representar un libro con su id, título y autor
        struct Book(int id, string title, string author)
        {
            public int Id { get; set; } = id;
            public string Title { get; set; } = title;
            public string Author { get; set; } = author;

            public override string ToString() =>
                $"[{Id:D2}] \"{Title}\" - {Author}";
        }

        /// <summary>
        /// Método que implementa el algoritmo de ordenamiento Bubble Sort para ordenar un arreglo de libros por su título.
        /// </summary>
        internal static void BubbleSortAlgorithm()
        {
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            Console.WriteLine("║  Ejercicio 1 - Bubble sort: Libros por Título        ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════╝\n");

            Book[] books =
                   {
                        new(1, "El Principito", "Antoine de Saint-Exupéry"),
                        new(2, "Cien Años de Soledad", "Gabriel García Márquez"),
                        new(3, "Don Quijote de la Mancha", "Miguel de Cervantes"),
                        new(4, "1984", "George Orwell"),
                        new(5, "Brave New World", "Aldous Huxley"),
                        new(6, "Fahrenheit 451", "Ray Bradbury"),
                        new(7, "Ana Karenina", "León Tolstói"),
                   };

            Console.WriteLine("Array sin ordenar:");
            ShowBooks(books);

            int n = books.Length;
            int comparisons = 0;
            int swaps = 0;

            // El algoritmo Bubble Sort compara cada par de elementos adyacentes y los intercambia si están en el orden incorrecto.
            for (int i = 1; i <= n - 1; i++)
            {
                bool hasChange = false;

                for (int j = 0; j < n - i; j++)
                {
                    comparisons++;
                    if (string.Compare(books[j].Title, books[j + 1].Title, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        Book tempBook = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = tempBook;
                        swaps++;
                        hasChange = true;
                    }
                }

                Console.WriteLine($"\n i {i}:");
                ShowBooks(books);

                //Si el arreglo ya está ordenado, detenemos el algoritmo antes de completar todas las iteraciones
                if (!hasChange)
                {
                    Console.WriteLine("  El arreglo ya esta ordenado");
                    break;
                }
            }

            Console.WriteLine($"\n   Resultados:");
            Console.WriteLine($"   Comparaciones : {comparisons}");
            Console.WriteLine($"   Intercambios  : {swaps}");
            Console.WriteLine("\n   Libros ordenados alfabéticamente.\n");
        }

        // Método auxiliar para mostrar el contenido del arreglo de libros
        static void ShowBooks(Book[] books)
        {
            for (int i = 0; i < books.Length; i++)
                Console.WriteLine($"   {i + 1}. {books[i]}");
        }
    }
}
