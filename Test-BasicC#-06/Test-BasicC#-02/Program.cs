using System;

namespace ExampleDatatype
{
    // สร้างคลาส Student เพื่องแสดงชนิดข้อมูล
    public class Student
    {
        public int ID;  // จำนวนเต็ม
        public string Name; // ข้อความ
        public double GPA; // จำนวนทศนิยม
        public bool Ispassed; // ค่าบูลีน
        public char Grade; // ตัวอักษร

        public DateTime Brithdata;  // วันที่และเวลา
        public string[] Subjects;   // อาเรย์ของข้อความ

        public Student(int id, string name, double gpa, bool ispassed, char grade, DateTime brithdata, string[] subjects)
        {
            ID = id;
            Name = name;
            GPA = gpa;
            Ispassed = ispassed;
            Grade = grade;
            Brithdata = brithdata;
            Subjects = subjects;
        }

        public void DisplayInfo()
        {
            Console.WriteLine("Student Information:");
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"GPA: {GPA}");
            Console.WriteLine($"Is Passed: {Ispassed}");
            Console.WriteLine($"Grade: {Grade}");
            Console.WriteLine($"Birthdate: {Brithdata.ToShortDateString()}");
            Console.WriteLine("Subjects: ");
            foreach (var subject in Subjects)
            {
                Console.WriteLine($"- {subject}");
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            // สร้างออบเจ็กต์ Student
            Student stu1 = new Student(
               101,
               "niwat",
               3.75,
               true,
               'A',
               new DateTime(2003, 5, 10),
               new string[] { "Programming", "Mathematics", "Database" }
            );
            // แสดงข้อมูลของนักเรียน
            stu1.DisplayInfo();

            Console.ReadLine();
        }
    }
}
