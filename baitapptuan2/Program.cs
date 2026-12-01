
using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    private int id;
    private string name;
    private int age;
    public int Id
    {
        get { return id; }
        set { id = value; }
    }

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
    public Student()
    {
    }

    public Student(int id, string name, int age)
    {
        this.id = id;
        this.name = name;
        this.age = age;
    }
    public void Input()
    {
        Console.Write("Nhap ma hoc sinh: ");
        Id = int.Parse(Console.ReadLine());

        Console.Write("Nhap ten hoc sinh: ");
        Name = Console.ReadLine();

        Console.Write("Nhap tuoi hoc sinh: ");
        Age = int.Parse(Console.ReadLine());
    }
    public void Show()
    {
        Console.WriteLine("Ma HS: {0} - Ho Ten: {1} - Tuoi: {2}",
            Id, Name, Age);
    }
}
class Program
{
    static void Main(string[] args)
    {
        List<Student> studentList = new List<Student>();

        studentList.Add(new Student(1, "An", 15));
        studentList.Add(new Student(2, "Binh", 17));
        studentList.Add(new Student(3, "Cuong", 14));
        studentList.Add(new Student(4, "Anh", 18));
        studentList.Add(new Student(5, "Dung", 16));

        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n========== MENU ==========");
            Console.WriteLine("1. Cau a - Xuat danh sach");
            Console.WriteLine("2. Cau b - Tim hoc sinh tu 15 den 18 tuoi");
            Console.WriteLine("3. Cau c - Tim ten bat dau bang A");
            Console.WriteLine("4. Cau d - Tinh tong tuoi");
            Console.WriteLine("5. Cau e - Tim hoc sinh tuoi lon nhat");
            Console.WriteLine("6. Cau f - Sap xep tuoi tang dan");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    DisplayStudentList(studentList);
                    break;

                case "2":
                    DisplayStudentsByAge(studentList);
                    break;

                case "3":
                    DisplayStudentsByName(studentList);
                    break;

                case "4":
                    CalculateTotalAge(studentList);
                    break;

                case "5":
                    DisplayOldestStudent(studentList);
                    break;

                case "6":
                    SortStudentsByAge(studentList);
                    break;

                case "0":
                    exit = true;
                    Console.WriteLine("Ket thuc chuong trinh.");
                    break;

                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    break;
            }
        }
    }

    // a
    static void DisplayStudentList(List<Student> studentList)
    {
        Console.WriteLine("\n=== CAU A: DANH SACH HOC SINH ===");

        foreach (Student student in studentList)
        {
            student.Show();
        }
    }
    // b
    static void DisplayStudentsByAge(List<Student> studentList)
    {
        Console.WriteLine("\n=== CAU B: HOC SINH TU 15 DEN 18 TUOI ===");

        var students = studentList
            .Where(s => s.Age >= 15 && s.Age <= 18)
            .ToList();

        foreach (Student student in students)
        {
            student.Show();
        }
    }
    // c
    static void DisplayStudentsByName(List<Student> studentList)
    {
        Console.WriteLine("\n=== CAU C: TEN BAT DAU BANG A ===");

        var students = studentList
            .Where(s => s.Name.StartsWith("A"))
            .ToList();

        foreach (Student student in students)
        {
            student.Show();
        }
    }
    // d
    static void CalculateTotalAge(List<Student> studentList)
    {
        Console.WriteLine("\n=== CAU D: TONG TUOI HOC SINH ===");

        int totalAge = studentList.Sum(s => s.Age);

        Console.WriteLine("Tong tuoi: " + totalAge);
    }
    // e
    static void DisplayOldestStudent(List<Student> studentList)
    {
        Console.WriteLine("\n");

        int maxAge = studentList.Max(s => s.Age);

        var students = studentList
            .Where(s => s.Age == maxAge)
            .ToList();

        foreach (Student student in students)
        {
            student.Show();
        }
    }
    // f
    static void SortStudentsByAge(List<Student> studentList)
    {
        Console.WriteLine("\n");

        var sortedStudents = studentList
            .OrderBy(s => s.Age)
            .ToList();

        foreach (Student student in sortedStudents)
        {
            student.Show();
        }
    }
}
