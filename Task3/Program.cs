using System;

namespace Task3;

public delegate string Formatter(string text);

public static class Program
{
    public static string Prefix(string text) => $"[LOG] {text}";
    public static string ToUpper(string text) => text.ToUpperInvariant();
    public static string WithLength(string text) => $"{text} ({text.Length})";

    public static string[] RunAll(Formatter pipeline, string text)
    {
        if (pipeline is null)
        {
            return Array.Empty<string>();
        }

        Delegate[] subscribers = pipeline.GetInvocationList();
        List<string> results = new List<string>(subscribers.Length);

        foreach (Delegate item in subscribers)
        {
            Formatter formatter = (Formatter)item;
            results.Add(formatter(text));
        }

        return results.ToArray();
    }

    public static void Main()
    {
        Formatter pipeline = Prefix;
        pipeline += ToUpper;
        pipeline += WithLength;

        Console.WriteLine($"Прямой вызов: {pipeline("delegates")}");

        Console.WriteLine("RunAll:");
        foreach (string item in RunAll(pipeline, "delegates"))
        {
            Console.WriteLine(item);
        }

        pipeline -= ToUpper;

        Console.WriteLine("После удаления ToUpper:");
        foreach (string item in RunAll(pipeline, "delegates"))
        {
            Console.WriteLine(item);
        }
    }
}