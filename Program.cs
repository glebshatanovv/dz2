
using System;

struct Drink
{
    public string Name;
    public double AlcoholPercent;

    public Drink(string name, double alcoholPercent)
    {
        Name = name;
        AlcoholPercent = alcoholPercent;
    }
}

struct Student
{
    public string Surname;
    public string Name;
    public int Id;
    public DateTime BirthDate;
    public char Category;
    public Drink Drink;
    public double Volume;

    public Student(string surname, string name, int id,
        DateTime birthDate, char category, Drink drink, double volume)
    {
        Surname = surname;
        Name = name;
        Id = id;
        BirthDate = birthDate;
        Category = category;
        Drink = drink;
        Volume = volume;
    }
}

class Program
{
    static void Main()
    {
        Student[] students = new Student[5];

        students[0] = new Student("Иванов", "Иван", 1,
            new DateTime(2005, 3, 12), 'a',
            new Drink("Пиво", 5), 500);

        students[1] = new Student("Петров", "Пётр", 2,
            new DateTime(2004, 7, 20), 'b',
            new Drink("Вино", 12), 300);

        students[2] = new Student("Сидоров", "Алексей", 3,
            new DateTime(2005, 1, 15), 'c',
            new Drink("Сидр", 6), 400);

        students[3] = new Student("Смирнов", "Дмитрий", 4,
            new DateTime(2004, 9, 8), 'd',
            new Drink("Квас", 0), 250);

        students[4] = new Student("Кузнецов", "Андрей", 5,
            new DateTime(2005, 5, 25), 'b',
            new Drink("Пиво", 5), 600);

        double totalVolume = 0;
        double totalAlcohol = 0;

        // Считаем общий объём жидкости и спирта
        foreach (Student student in students)
        {
            totalVolume += student.Volume;

            totalAlcohol += student.Volume *
                student.Drink.AlcoholPercent / 100;
        }

        Console.WriteLine("Общий объём жидкости: " + totalVolume + " мл");
        Console.WriteLine("Общий объём спирта: " + totalAlcohol + " мл");

        Console.WriteLine("\nИнформация о студентах:");

        foreach (Student student in students)
        {
            double alcohol = student.Volume *
                student.Drink.AlcoholPercent / 100;

            double liquidPercent = student.Volume /
                totalVolume * 100;

            double alcoholPercent = totalAlcohol == 0 ? 0 :
                alcohol / totalAlcohol * 100;

            Console.WriteLine("\n" + student.Surname + " " + student.Name);

            Console.WriteLine("ID: " + student.Id);
            Console.WriteLine("Дата рождения: " +
                student.BirthDate.ToShortDateString());

            Console.WriteLine("Категория: " + student.Category);
            Console.WriteLine("Напиток: " + student.Drink.Name);

            Console.WriteLine("Объём жидкости: " +
                student.Volume + " мл");

            Console.WriteLine("Объём спирта: " +
                alcohol + " мл");

            Console.WriteLine("Процент жидкости от общего: " +
                liquidPercent.ToString("F2") + "%");

            Console.WriteLine("Процент спирта от общего: " +
                alcoholPercent.ToString("F2") + "%");
        }
    }
}
