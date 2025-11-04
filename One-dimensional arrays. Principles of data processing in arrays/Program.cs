using System;

class Program
{
    static void Main()
    {
        double[] array = new double[14];
        Random random = new Random();
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = random.Next(-25, 26);
        }
        int count = 0;
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] > array[i - 1])
            {
                count++;
            }
        }
        Console.WriteLine("Масив:");
        for (int i = 0; i < array.Length; i++)
        {
            Console.Write(array[i] + (i < array.Length - 1 ? ", " : ""));
        }
        Console.WriteLine($"Кількість елементів, більших за попередній: {count}");
    }
}