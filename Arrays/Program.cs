using System;

namespace Arrays
{
    class Program
    {
        static void Main(string[] args)
        {


            Console.WriteLine("=== SYSTEM MANAGEMENT STUDENTS ===\n");

            Console.WriteLine("LIST OF SIGNED STUDENTS");
            DisplayStudents();
            Console.WriteLine();


            Console.WriteLine("LIST OF GRADES");
            DisplayGrades();
            Console.WriteLine();

            Console.WriteLine("AVG SUMMARY OF GRADES");
            DisplayGradeAvg();
            Console.WriteLine();

            Console.WriteLine("BEST STUDENT");
            DisplayBestStudent();
            Console.WriteLine();

            Console.WriteLine("LIST OF STUDENTS WHO PASSED");
            DisplayStudentsPass();

            Console.WriteLine();
            Console.ReadKey();

        }

        public static void DisplayStudents()
        {
            string[] students = { "John", "Jason", "Mary" };
            foreach (string student in students)
            {
                Console.WriteLine($"{student}");
            }
        }

        public static void DisplayGrades()
        {
            int[] grades = { 50, 20, 30 };
            foreach (int grd in grades)
            {
                Console.WriteLine($"{grd}");
            }
        }

        public static void DisplayGradeAvg()
        {
            int[] grades = { 50, 20, 30 };

            int avgSum = 0;

            for (int i = 0; i < grades.Length; i++)
            {
                avgSum += grades[i];
            }

            int average = avgSum / grades.Length;
            Console.WriteLine($"AVERAGE SUMMARY OF THE GRADES IS: {average}");
        }

        public static void DisplayBestStudent()
        {
            string[] students = { "John", "Jason", "Mary" };
            int[] grades = { 50, 20, 30 };

            int bestGrade = 0;

            foreach (var std in students)
            {
                if (grades[Array.IndexOf(students, std)] > bestGrade)
                {
                    bestGrade = grades[Array.IndexOf(students, std)];
                }
            }

            Console.WriteLine($"The best student is {students[Array.IndexOf(grades, bestGrade)]} with a grade of {bestGrade}");

        }


        public static void DisplayStudentsPass()
        {
            string [] students = { "John", "Jason", "Mary" };
            int [] grades = { 50, 20, 30 };

            for (int i = 0; i < students.Length; i++)
            {
                if (grades[i] >= 40)
                {
                    Console.WriteLine($"{students[i]} has passed.");
                }
            }
        }
    }
}