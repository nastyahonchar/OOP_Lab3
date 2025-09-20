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

class Family
{
    private List<Person> members = new List<Person>();

    public void AddMember(Person member)
    {
        members.Add(member);
    }

    public Person GetOldestMember()
    {
        if (members.Count == 0)
            return null;

        Person oldest = members[0];
        for (int i = 1; i < members.Count; i++)
        {
            if (members[i].Age > oldest.Age)
                oldest = members[i];
        }
        return oldest;
    }
}

class Program
{
    static void Main()
    {
        Family family = new Family();

        Console.WriteLine("Enter number of family members: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Enter name and age of member {i + 1}: ");
            string[] input = Console.ReadLine().Split();
            string name = input[0];
            int age = int.Parse(input[1]);

            Person p = new Person(name, age);
            family.AddMember(p);
        }

        Person oldest = family.GetOldestMember();
        Console.WriteLine($"The oldest one: {oldest.Name}, {oldest.Age}");
    }
}