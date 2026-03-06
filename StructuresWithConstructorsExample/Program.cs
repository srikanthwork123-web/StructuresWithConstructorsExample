using System;

namespace StructuresWithConstructorsExample
{
    //creating a structure
    struct Student
    {
        //data members or instance variables in structure
        public int studentid;
        public string studentname;
        public int marks;
        public string grade;

        //parameterized constructor in structure
        public Student(int value1, string value2, int value3)
        {
            studentid = value1;
            studentname = value2;
            marks = value3;
            grade = "none";
        }
        //public Student()
        //{

        //}

        //method in structure
        public void CalculateGrade()
        {
            if (marks >= 80 && marks <= 100)
                grade = "A grade";
            else if (marks >= 60 && marks < 80)
                grade = "B grade";
            else if (marks >= 50 && marks < 60)
                grade = "C grade";
            else if (marks >= 35 && marks < 50)
                grade = "D grade";
            else if (marks < 35)
                grade = "Fail";
        }

    }

    class Program
    {
        static void Main()
        {
            //create structure variable (instance)
            Student s;

            //call the constructor
            s = new Student(1, "Scott", 75);
            //memorry will be allocated for struct is at stack memory.struct is value type.
            //get data from data members of structure variable
            Console.WriteLine("Student ID: " + s.studentid);
            Console.WriteLine("Student name: " + s.studentname);
            Console.WriteLine("Marks: " + s.marks);

            //call method
            s.CalculateGrade();
            Console.WriteLine("Grade: " + s.grade);

            Console.ReadKey();
        }
    }
}

