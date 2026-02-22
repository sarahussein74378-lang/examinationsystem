using System;
using System.Collections.Generic;
using System.Text;

namespace examinationsystem
{
public class StudentExamSession
    {
        private Exam exam;

        public StudentExamSession(Exam exam)
        {
            this.exam = exam;
        }

        public void Start(Student student)
        {
            int score = 0;

            Console.WriteLine($"\nWelcome {student.Name}");
            Console.WriteLine($"Exam: {exam.Title}");
            Console.WriteLine("Exam Started...\n");

            foreach (var q in exam.Questions)
            {
                q.Display();
                Console.Write("Your Answer: ");
                string input = Console.ReadLine();

                object answer;

                if (q is TrueFalse)
                    answer = input == "1";
                else
                    answer = int.Parse(input) - 1;
                if (q.CheckAnswered(answer))
                    score += q.Mark;

                Console.WriteLine("--------------------");
            }

            Console.WriteLine("Submitting Exam...\n");

            student.Score = score;
            student.Percentage = (double)score / exam.TotalMarks() * 100;
            student.Grade = CalculateGrade(student.Percentage);

            exam.ShowResult(student);
        }

        private string CalculateGrade(double percentage)
        {
            if (percentage >= 85) return "Excellent";
            if (percentage >= 75) return "Very Good";
            if (percentage >= 65) return "Good";
            if (percentage >= 50) return "Pass";
            return "Fail";
        }
    }

}

