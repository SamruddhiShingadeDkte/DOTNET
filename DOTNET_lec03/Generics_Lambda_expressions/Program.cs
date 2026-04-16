using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics_Lambda_expressions
{
    class myclass <T>
    {
        public T Data;
        public void fun()
        {
            Console.WriteLine(Data);
        }
    }
    internal class Program
    {
        
        static void Main(string[] args)
        {
            ArrayList list = new ArrayList();
            //here no type safety because diff type of data storing inside array therefore need to type casting 
            list.Add(10); //adding number inside the list 
            list.Add("Samruddhi");

            //generics example :
            List<int> number = new List<int>();
            //now here we can only give the values of same datatype 
            number.Add(10);
            // number.Add("Samruddhi");
            number.Add(20);

            myclass<int> obj1 = new myclass<int>();
            obj1.Data = 10;
            obj1.fun();

            myclass<String> obj2 = new myclass<String>();
            obj2.Data = "samruddhi";
            obj2.fun();

            //lambda expression with list 
            List<int> list1 = new List<int>() { 1,2,3,4,5};
            var even = list1.Where(n=>n%2 ==0);
            foreach(var item in even)
            {
                Console.WriteLine(item);
            }

        }
    }
}

/* Generics allows us to define classes methods and collection with a placeholder for a datatype so they works with any type while maintaining type safety 
      therefore generics mainly used for types safety means gives error at the compile time type checking  and no need to require type casting .not earlier like run time checking     
        used for clean code 
    Activity : write a code with 2 examples with generics , where we use generics in company level. 
 */

/*
    Lambda Expressions in c# : a lambda expression is a shorter way of writing annonymous methods using the arrow operater (=>) 
    syntax : (parameters ) => expressions 
    Activity : write 2 examples with lambda expression , where we are using lambda expressions in the companies . 
                create a generic class to store 2 values
                what is generics , why generics is better than array list ? what is constraint in generics , what is lambda expression , difference between deligates and lambda . 
 */
