using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace firstproject
{
    internal class Program
    {
        public int Add()
        {
            int a = 10;
            int b = 20;
            int c = a + b;
            return c;
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            p.Add();
        }
    }
}
