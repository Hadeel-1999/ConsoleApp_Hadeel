//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Xml.Linq;

//namespace ConsoleApp_Hadeel.Oop
//{
//    internal class Student
//    {

//        public String _name;
//        private double _Mark;
//        public double _FullMark;
//        public double mark
//        {
//            set
//            {
//                if (value <= 0) _Mark = value;
//                else
//                    Console.WriteLine("invalid");

//            }


//            get
//            {
//                return _Mark;
//            }
//        }







//        //public void SetMark(double M)
//        //{
//        //    if (M >= 50) Mark = M;
//        //    else
//        //        Console.WriteLine("Failed");


//        //}
//        public Student(string N, double M, int F)
//        {
//            _name = N;
//            _Mark = M;
//            _FullMark = F;
//        }
//        public double GetPercentage()
//        {
//            return _Mark / _FullMark * 100;
//        }
//        public string GetGrade()
//        {
//            double Percentage = GetPercentage();
//            if (Percentage >= 85)
//                return ("Excellent");


//            else if (Percentage >= 75)
//                return ("Very Good");


//            else if (Percentage >= 65)
//                return (" Good");


//            else if (Percentage >= 50)
//                return ("pass");
//            else
//                return
//                    ("Failed");

//        }




//    }
//}
