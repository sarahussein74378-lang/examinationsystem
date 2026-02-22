using System;
using System.Collections.Generic;
using System.Text;

namespace examinationsystem
{
    public class choice(string Body) : Question(Body)
    {
        public string Body { get; set; }
        public int mark { get; set; }
        public List<string> Options { get; set; }
        public int CorrectIndex { get; set; }
        public override void Display()
        {
            Console.WriteLine("boody");
            for (int i = 1; i < CorrectIndex; i++)
            {
                Console.WriteLine(Options[i]);

            }

        }
        public override bool CheckAnswered(object answer)
        {

            return CorrectIndex == (int)answer;
        }



    }
}
