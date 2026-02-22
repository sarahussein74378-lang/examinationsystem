// See https://aka.ms/new-console-template for more information

using examinationsystem;

Console.WriteLine("welcome to examination systems");
Console.WriteLine("1.doctor mode");
Console.WriteLine("2.student mode");
string choice = Console.ReadLine();
Console.WriteLine("How many question you want ");
int count = Convert.ToInt32(Console.ReadLine());
for (int i = 0; i < count; i++)
   {
       Console.WriteLine("Type of question ");
       Console.WriteLine("1.truefalse question");
       Console.WriteLine("2.choice one question");
       Console.WriteLine("3.multiple question");
       Console.WriteLine("Choose between numbers (1-2-3)");
       string Type = Console.ReadLine();
       Console.WriteLine("Enter the question level");
       string Level = Console.ReadLine();
       Console.WriteLine("enter the question");
       string Question = Console.ReadLine();
       Console.WriteLine("question mark");
       int grade = Convert.ToInt32(Console.ReadLine()); 

        Exam exam = new Exam
        {
            Title = " Exam"
        };

    exam.Questions.Add(new TrueFalse("yyyyy")
        {
            Body = "hhhhhhhh?",
            Mark = 5,
            CorrectAnswer = true 
        });
    exam.Questions.Add( new choice("jjjjjj")
        {
            Body = "rrrrrrrrrrr?",
            Mark = 5,
            Options = { "Class", "Int", "String" },
            CorrectIndex = 1
        });

        ExamManager manager = new ExamManager();

        while (true)
        {
            Console.WriteLine("1. Start Exam");
            Console.WriteLine("2. Show All Results");
            Console.WriteLine("3. Show Top Student");
            Console.WriteLine("4. Exit");

            int Shoose  = int.Parse(Console.ReadLine());

            if (Shoose == 1)
            {
                Console.Write("Enter ID: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Enter Name: ");
                string name = Console.ReadLine();

                Student student = new Student
                {
                    Id = id,
                    Name = name
                };

                StudentExamSession session = new StudentExamSession(exam);
                session.Start(student);

                manager.AddStudent(student);
            }
            else if (Shoose == 2)
                manager.ShowAllResults();
            else if (Shoose == 3)
                manager.ShowTopStudent();
            else
                break;
        }
    }





   