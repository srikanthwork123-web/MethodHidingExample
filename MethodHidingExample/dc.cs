using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodHidingExample
{
    //If you remove inheritence here it will not throw any error in compiletime .
    //if you try to access by using child class object it will call the child class method only
    internal class dc : Abc
    {//To implement method hiding in child class "new" keyword is required.
        internal new void display()
        {
            Console.WriteLine("dc display is calling");
        }
    }
}
