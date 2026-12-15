using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class Dog<T> where T: Animal 
    {
        public  void speak()
        {
            Console.WriteLine("hwhw");
        }
    }
}
