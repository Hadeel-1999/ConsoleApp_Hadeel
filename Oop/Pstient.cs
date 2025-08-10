using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Hadeel.Oop
{
    internal class Pstient
    {
        public String name;
        public double height;
        public double weight;
        public Pstient(string N, double H, double W)
        {

            name = N;
            height = H;
            weight = W;

        }
        public double GetBMI()
        {
            return weight / (height * height)

        public string GetGrade()
        {
            return $"name: name\n  height: {height} \n weight: {weight} \nBMI: {GetBMI()}";
        }
        public string GetbodyStatus()
        {
            double BMI = GetBMI();
            if (BMI < 18.5)

                return ("underweight");

            else if

                 (BMI < 25)

                return ("normal weight");

            else if (BMI < 30)

                return ("Overweight");

            else
                return
                ("Obese");

        }
    }
}
