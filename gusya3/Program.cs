using System;

class Program
{
    static void Main()
    {
        Student s = new Student("Oleg", 3);
        Console.WriteLine($"{s.Name}, курс {s.Course}");
    }
}

class Student
{
    public string Name { get; set; }
    public int Course { get; set; }

    public Student(string name, int course)
    {
        Name = name;
        Course = course;
    }
}
