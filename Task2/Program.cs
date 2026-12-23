using System;
using System.Collections.Generic;

namespace Task2;

public static class Program
{
    private static int[] Filter(int[] source, Predicate<int> predicate)
    {
        List<int> result = new List<int>();
        foreach (int item in source)
        {
            if (predicate(item))
            {
                result.Add(item);
            }
        }

        return result.ToArray();
    }

    public static void Main()
    {
        int[] numbers = { -4, -1, 0, 3, 7, 8, 12 };
        var positive = Filter(numbers, x => x > 0);
        var even = Filter(numbers, x => x % 2 == 0);
        var greaterThanFive = Filter(numbers, x => x > 5);

        Console.WriteLine($"Положительные: {string.Join(", ", positive)}");
        Console.WriteLine($"Чётные: {string.Join(", ", even)}");
        Console.WriteLine($"Больше 5: {string.Join(", ", greaterThanFive)}");
    }
}