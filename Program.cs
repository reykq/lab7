using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("enter the array size: ");
        int N = int.Parse(Console.ReadLine());

        int[] array = new int[N];
        Random rand = new Random();

        for (int i = 0; i < N; i++)
        {
            array[i] = rand.Next(-250, 251);
        }

        Console.WriteLine("array elements:");
        foreach (int num in array)
        {
            Console.WriteLine(num + " ");
        }

        int sum = 0;
        foreach (int num in array)
        {
            if (num > 5)
                sum += num;
        }

        Console.WriteLine("sum of array elements greater than 5: " + sum);
    }
}
