using System;

class QuickSortTarea
{
    static void Main()
    {
        int[] data = { 329, 457, 657, 839, 436, 720, 355, 912, 246, 501 };
        QuickSort(data, 0, data.Length - 1);

        Console.WriteLine("Sorted data:");
        foreach (int d in data)
            Console.Write(d + " ");
    }

    static void QuickSort(int[] arr, int left, int right)
    {
        if (left < right)
        {
            int pivotIndex = Partition(arr, left, right);
            QuickSort(arr, left, pivotIndex - 1);
            QuickSort(arr, pivotIndex + 1, right);
        }
    }

    static int Partition(int[] arr, int left, int right)
    {
        int pivot = arr[right];
        int i = left - 1;

        for (int j = left; j < right; j++)
        {
            if (arr[j] < pivot)
            {
                i++;
                int temp = arr[i];
                arr[i] = arr[j];
                arr[j] = temp;
            }
        }

        int aux = arr[i + 1];
        arr[i + 1] = arr[right];
        arr[right] = aux;

        return i + 1;
    }
}
