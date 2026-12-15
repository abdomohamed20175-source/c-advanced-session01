using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class Container<T>
    {// Question02
        private T Item;
        public void Add(T Item) { this.Item = Item; }
        public T Get() { return Item; }

    }
}
