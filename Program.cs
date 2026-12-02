using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("стандартная цена:");
        int normPrice = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("скидка в Duty Free");
        int salePrice = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("стоимость отпуска");
        int holidayPrice = Convert.ToInt32(Console.ReadLine());
        int discount = normPrice * salePrice / 100;

        int result = holidayPrice / discount;
        Console.WriteLine($"кол-во бутылок фактически закрывающее отпуск: {result}");
    }
}