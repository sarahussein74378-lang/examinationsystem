using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace examinationsystem
{
    public abstract class Question : Iquestion
    {
        public  string Boody { get; set; }

        protected Question(string boody)
        {
            Boody = boody;
        }

        public  int Mark { get; set; }
        public abstract bool CheckAnswered(object answer);
        public abstract void Display();




    }
}
