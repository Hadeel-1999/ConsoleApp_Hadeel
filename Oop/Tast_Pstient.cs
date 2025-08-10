using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Hadeel.Oop
{
    internal class Tast_Pstient
    {
        static void Main()
        {
            Pstient H2 = new Pstient("Hadeel", 1.50, 100);
            double BmibodyStatus = H2.GetBMI();
            string BMIbodyStatus = H2.GetbodyStatus();


            Console.WriteLine(H2.name);
            Console.WriteLine(H2.height);
            Console.WriteLine(H2.weight);
            Console.WriteLine(H2.GetBMI());
            Console.WriteLine(H2.GetbodyStatus());


        }



    }
}
