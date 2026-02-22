using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodHidingExample
{
    internal class Program
    {
        static void Main(string[] args)
        {//Created object for child class and accessing the methos.
            dc d = new dc();
            d.display();
            Console.ReadLine();
        }
    }
}
