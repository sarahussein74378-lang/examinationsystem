using System;
using System.Collections.Generic;
using System.Text;

namespace examinationsystem
{

public class ExamManager
    {
        public List<Student> Students { get; } = new List<Student>();

        public void AddStudent(Student student)
        {
            Students.Add(student);
        }

        public void ShowAllResults()
        {
            foreach (var s in Students)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Score} - {s.Grade}");
        }

        public void ShowTopStudent()
        {
            var top = Students.OrderByDescending(s => s.Score).FirstOrDefault();

            if (top != null)
                Console.WriteLine($"Top Student: {top.Name} - {top.Score}");
        }
    }


}

