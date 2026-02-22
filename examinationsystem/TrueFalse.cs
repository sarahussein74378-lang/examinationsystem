using System;
using System.Collections.Generic;
using System.Text;

namespace examinationsystem
{
    public class TrueFalse(string boody) : Question(boody)
    {
        public string Body { get; set; }
        public int mark { get; set; }
        public bool CorrectAnswer { get; set; }
        public override void Display()
        {
            Console.WriteLine("body");
            Console.WriteLine("true");
            Console.WriteLine("false");
        }
        public override bool CheckAnswered(object answer)
        {
            return CorrectAnswer == (bool)answer;


        }

    }

}