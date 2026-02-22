using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodHidingExample
{
    internal class Abc//Abc is a parent class
    {
        //here i am not used any virtual keyword.
        //To implement Method hiding it doesn't depend on method return type. always it will see the methodname is same or not.
        internal int display()
        {
            Console.WriteLine("bc display is calling:");
            return 1;
        }
    }
}
