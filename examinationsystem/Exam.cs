using System;
using System.Collections.Generic;
using System.Text;

namespace examinationsystem
{
public class Exam
    {
        public string Title { get; set; }
        public List<Iquestion> Questions { get; } = new List<Iquestion>();

        public int TotalMarks()
        {
            return Questions.Sum(q => q.Mark);
        }

        public void ShowResult(Student student)
        {
            Console.WriteLine("\n===== Exam Result =====");
            Console.WriteLine($"Student: {student.Name}");
            Console.WriteLine($"Score: {student.Score} / {TotalMarks()}");
            Console.WriteLine($"Percentage: {student.Percentage}%");
            Console.WriteLine($"Grade: {student.Grade}");
            Console.WriteLine("========================\n");
        }
    }




}

