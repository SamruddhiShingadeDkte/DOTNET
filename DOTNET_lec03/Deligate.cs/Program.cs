using System;


namespace Deligate_demo
{
    internal class Program
    {
        public void function1()
        {
            Console.WriteLine("Function 1 called ");
        }
        public void function2()
        {
            Console.WriteLine("Function 2 called ");
        }
        public delegate void Mydelegate() ;
        static void Main(string[] args)
        {
            /*
             deligates is a type safe reference to a methode it means it is used to store the address of functions or methods 
             and call it later. OR deligates is a variable that points to a function 

            deligates is commonly used for event handling programs.
            if suppose we have a bigger function means it has very much long activity then we are calling that function multiple times in multiple files then it decreases the performance so that we are using deligates 
            deligates does not make any kind of changes in function only holds address .
            therefore deligate is a mediator between the object and methode 
            
            two types of deligate : singe cast and multi cast 
            single cast deligate :- example : -
             */
            //multi cast example 
            Program obj = new Program();
            Mydelegate del= new Mydelegate(obj.function1);
            del();
            Console.ReadLine();
        }
    }
}
