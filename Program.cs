namespace C__Advanced_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Quetion01
            // generic class is container for any type of data and use it to resue code 
            //and reduce code redundances
            //Questio02
            Container<int> intValue = new Container<int>();
            intValue.Add(20);
            intValue.Get();
            //Quetion03
            //multiple type parameters its a multiple different types
            Pair<int, string>(25, "Abdelrahman");
            // Quetion04
            // its amethod that can take any data type with same signature
            // Quetion05
            Console.WriteLine(  FindMax<int>(7,8));
            // Quetion06
            // generic interface thats can implementit with different Types

    //Quetion07
    // struct constraint it force the data type must be struct
    // internal struct Container<T> where T:struct



    //Quetion08
    // class constraint it force the data type must be class
    //internal class Container<T> where T : class

    //Quetion09
    //new() constraint it force the object that created with new keyword
    //public class Container<T> where T : new()

    //Quetion10
    // Interface constraint it force the data type must be Interface
    // internal interface Container<T> where T:interface

    //Quetion11
    //base class constraint that must the inhert class  is base class انا بحدد ال T فى chile class  على اساس ال base class
    //Quetion12
    // Apply two or more Constriant
    // ex:public class Container<T> 
   // where T : Animal, IComparable<T>, new ()

            //Quetion13
            //default' keyword in generics that return defualt value without Care of T



        }
        //Quetion03
        public static void Pair<T, U>(T Key, U Value)
        { Console.WriteLine($"key:{Key} - Value {Value} "); }
        //Quetion04
        public static void Swap< T>(ref T a, ref T b) 
        {
            T temp = a;
            b = a;
            b = temp;

        }
        // Quetion05
        public static T FindMax<T>(T a, T b) where T : IComparable<T>
        {
            if (a.CompareTo (b)>0) 
                return a;
            return b;
        }
    }

}