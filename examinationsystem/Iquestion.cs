using System;
using System.Collections.Generic;
using System.Text;

namespace examinationsystem
{
    public interface Iquestion
    {
        public int Mark {  get; set; }
        public void Display();
        public bool CheckAnswered(object Answer);
       

    }
}
