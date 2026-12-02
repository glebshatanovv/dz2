using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите строку: ");
        string text = Console.ReadLine();
        Console.Write("Введите подстроку: ");
        string sub = Console.ReadLine();
        int count = 0;
        int index = 0;

        while ((index = text.IndexOf(sub, index)) != -1)
        {
            count++;
            index += sub.Length;
        }

        Console.WriteLine("Количество вхождений: " + count);
    }
}