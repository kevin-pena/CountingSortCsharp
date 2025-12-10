using System;
using System.Linq;

public static class CountSort
{
    public static int[] CountSortArray(int[] arr)
    {
        int n = arr.Length;

        // 1. Inicializar el array de salida (output) con el mismo tamaño que el array de entrada.
        int[] output = new int[n];

        // 2. Inicializar el array de conteo (count). 
        //    El tamaño es 10 porque asumimos que los números están en el rango de 0 a 9.
        int[] count = new int[10];

        // 3. Almacenar el conteo de cada elemento (Frecuencia).
        //    count[i] contendrá el número de veces que aparece el valor i en arr.
        foreach (int element in arr)
        {
            count[element]++;
        }

        // 4. Cambiar count[i] para que contenga la posición real de este elemento
        //    en el array de salida (índices acumulados).
        //    count[i] ahora contendrá la suma del conteo de todos los elementos menores o iguales a i.
        for (int i = 1; i < 10; i++)
        {
            count[i] += count[i - 1];
        }

        // 5. Construir el array de salida.
        //    Iteramos el array de entrada (arr) de **derecha a izquierda** para asegurar la estabilidad.
        for (int i = n - 1; i >= 0; i--)
        {
            // El valor arr[i] se coloca en la posición (count[arr[i]] - 1) del array de salida.
            output[count[arr[i]] - 1] = arr[i];

            // Decrementamos count[arr[i]] para mover el índice al siguiente espacio para el mismo número.
            count[arr[i]]--;
        }

        return output;
    }
}

public class Program
{
    public static void Main()
    {
        int[] arr = new int[] { 1, 4, 1, 2, 7, 5, 2 };

        // Llamar al método de ordenamiento
        int[] ans = CountSort.CountSortArray(arr);

        Console.WriteLine($"Array Original: [{string.Join(", ", arr)}]");
        Console.WriteLine($"Array Ordenado: [{string.Join(", ", ans)}]");
    }
}