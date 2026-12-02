using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите имя:");
        string name = Console.ReadLine();
        Console.WriteLine("Введите город:");
        string city = Console.ReadLine();
        Console.WriteLine("Введите возраст:");
        int age = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите PIN-код:");
        string pin = Console.ReadLine();
        Console.WriteLine("\nИнформация о пользователе:");
        Console.WriteLine("Имя: " + name);
        Console.WriteLine("Город: " + city);
        Console.WriteLine("Возраст: " + age);
        Console.WriteLine("PIN-код: " + pin);
    }
}