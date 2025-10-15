using System.Reflection;

namespace OOP_Ass1
{
    iusing System;


    enum Permissions
    {
        None = 0,
        Read = 1,
        Write = 2,
        Delete = 4,
        Execute = 8
    }

    enum WeekDays { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }
    enum Season { Spring, Summer, Autumn, Winter }
    enum Colors { Red, Green, Blue, Yellow, Black }

    struct Person
    {
        public string Name;
        public int Age;
        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }

    struct Point
    {
        public double X;
        public double Y;
        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\nChoose Program:");
                Console.WriteLine("1 - WeekDays Enum");
                Console.WriteLine("2 - Persons Array");
                Console.WriteLine("3 - Seasons Enum");
                Console.WriteLine("4 - Permissions Enum");
                Console.WriteLine("5 - Colors Enum");
                Console.WriteLine("6 - Distance Between Points");
                Console.WriteLine("7 - Oldest Person");
                Console.WriteLine("0 - Exit");
                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
                            Console.WriteLine(day);
                        break;

                    case "2":
                        Person[] arr = new Person[3];
                        arr[0] = new Person("Ali", 20);
                        arr[1] = new Person("Sara", 25);
                        arr[2] = new Person("Omar", 30);
                        foreach (var p in arr)
                            Console.WriteLine($"Name: {p.Name}, Age: {p.Age}");
                        break;

                    case "3":
                        Console.Write("Enter season (Spring, Summer, Autumn, Winter): ");
                        string s = Console.ReadLine();
                        if (Enum.TryParse(s, true, out Season season))
                        {
                            switch (season)
                            {
                                case Season.Spring: Console.WriteLine("March to May"); break;
                                case Season.Summer: Console.WriteLine("June to August"); break;
                                case Season.Autumn: Console.WriteLine("September to November"); break;
                                case Season.Winter: Console.WriteLine("December to February"); break;
                            }
                        }
                        else Console.WriteLine("Invalid season");
                        break;

                    case "4":
                        Permissions user = Permissions.Read | Permissions.Write;
                        Console.WriteLine($"Current: {user}");
                        user |= Permissions.Delete;
                        Console.WriteLine($"After Add Delete: {user}");
                        user &= ~Permissions.Read;
                        Console.WriteLine($"After Remove Read: {user}");
                        Console.WriteLine(user.HasFlag(Permissions.Execute) ? "Execute exists" : "Execute not found");
                        break;

                    case "5":
                        Console.Write("Enter a color: ");
                        string c = Console.ReadLine();
                        if (Enum.TryParse(c, true, out Colors color))
                        {
                            if (color == Colors.Red || color == Colors.Green || color == Colors.Blue)
                                Console.WriteLine($"{color} is a primary color");
                            else
                                Console.WriteLine($"{color} is NOT a primary color");
                        }
                        else Console.WriteLine("Invalid color");
                        break;

                    case "6":
                        Console.Write("Enter X1: ");
                        double x1 = double.Parse(Console.ReadLine());
                        Console.Write("Enter Y1: ");
                        double y1 = double.Parse(Console.ReadLine());
                        Console.Write("Enter X2: ");
                        double x2 = double.Parse(Console.ReadLine());
                        Console.Write("Enter Y2: ");
                        double y2 = double.Parse(Console.ReadLine());
                        Point p1 = new Point(x1, y1);
                        Point p2 = new Point(x2, y2);
                        double d = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
                        Console.WriteLine($"Distance = {d}");
                        break;

                    case "7":
                        Person[] people = new Person[3];
                        for (int i = 0; i < 3; i++)
                        {
                            Console.Write($"Enter name of person {i + 1}: ");
                            string name = Console.ReadLine();
                            Console.Write($"Enter age of {name}: ");
                            int age = int.Parse(Console.ReadLine());
                            people[i] = new Person(name, age);
                        }
                        Person oldest = people[0];
                        foreach (var p in people)
                            if (p.Age > oldest.Age) oldest = p;
                        Console.WriteLine($"Oldest: {oldest.Name}, Age: {oldest.Age}");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }
    }

}
