using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AndronacheD_tema08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Start!");
            Window3D window = new Window3D();
            window.Run(30, 30);
        }
    }
}
