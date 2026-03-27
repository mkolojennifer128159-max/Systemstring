using System;

class Program
{
    static void Main()
    {
        string name1 = "Hello";          // keyword
        String name2 = "World";          // class

        Console.WriteLine(name1);
        Console.WriteLine(name2);

        Console.WriteLine(name1.GetType());
        Console.WriteLine(name2.GetType());
    }
}