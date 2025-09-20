using System;

class Person
{
    private string name;
    private int age;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set { age = value; }
    }

    public Person() : this("No name", 1) { }

    public Person(int age) : this("No name", age) { }

    public Person(string name, int age)
    {
        this.name = name;
        this.age = age;
    }
}

class Program
{
    static void Main()
    {
        Person p1 = new Person();
        Person p2 = new Person(18);
        Person p3 = new Person("Stamat", 43);

        Console.WriteLine($"Name: {p1.Name}, Age: {p1.Age}");
        Console.WriteLine($"Name: {p2.Name}, Age: {p2.Age}");
        Console.WriteLine($"Name: {p3.Name}, Age: {p3.Age}");
    }  
}