using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace StudyForExam
{
    internal class Program

    {
        static void Tesk1()
        {
            Console.WriteLine("Enter num");
            int num = int.Parse(Console.ReadLine());
            if (num > 0)
            {
                if (num % 2 == 0)
                {
                    Console.WriteLine("the num is odd");

                }
                else
                {
                    Console.WriteLine("tje num is even");

                }

            }
            else if (num < 0)
            {
                Console.WriteLine("the num is negtive");
            }
            else
            {
                Console.WriteLine("the num is zero");
            }


        }
        static void Tesk2()
        {
            Console.WriteLine("Enter usege electurcty ");
            int usege = int.Parse(Console.ReadLine());
            double price = 0;
            Console.WriteLine("ENTER bussins");
            bool bussins = bool.Parse(Console.ReadLine());

            if (usege < 301)
            {
                price = 0.5;
            }
            else if (usege < 601 && usege > 300)
            {
                price = 0.7;

            }
            else if (usege > 600)
            {
                price = 1;

            }
            double total = price * usege;


            if (bussins == true)
            {
                total *= 1.15;

            }
            else
            {
                total *= 1.05;
            }
            Console.WriteLine("THE total is : " + total);
        }
        static void Tesk3()
        {
            Console.WriteLine("Enter if it is a city ride");
            bool cityRide = bool.Parse(Console.ReadLine());
            Console.WriteLine("enter the passenger type");
            string passengerType = Console.ReadLine();
            double price = 0;
            if (cityRide == true)
            {
                price = 6;
                if (passengerType == "student")
                {
                    price -= price * 0.20;
                }
                else if (passengerType == "soldier")
                {
                    price -= price * 0.30;
                }
                else
                {
                    price = price;
                }
            }
            else
            {
                price = 12;
                if (passengerType == "student")
                {
                    price -= price * 0.20;
                }
                else if (passengerType == "soldier")
                {
                    price -= price * 0.30;
                }
                else
                {
                    price = price;
                }


            }
            Console.WriteLine("tje price is : " + price);
        }
        static void Tesk4()
        {
            Console.WriteLine("Enter age [number of years]: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter status [inSchool | solder | vip] :");
            string status = Console.ReadLine();
            int basePrice = 0;
            double total;
            if (age < 19)
            {
                basePrice = 120;
                total = basePrice;
                if (status == "inSchool")
                {
                    total = basePrice * 0.80;

                }
            }
            else if (age > 18 && age < 61)
            {
                basePrice = 180;
                total = basePrice;
                if (status == "vip")
                {
                    total = basePrice * 1.30;

                }
            }
            else
            {
                basePrice = 150;
                total = basePrice;
                if (status == "solder")
                {
                    total = basePrice * 0.75;
                }
            }
            Console.WriteLine("the total is : " + total);

        }
        static void Tesk5()
        {
            Console.WriteLine("ENTER if you want a regular room");
            bool room = bool.Parse(Console.ReadLine());
            double price;
            if (room == true)
            {
                price = 400;
                Console.WriteLine("enter if end of week");
                bool endOfWeek = bool.Parse(Console.ReadLine());
                if (endOfWeek == true)
                {
                    price += price * 0.10;
                }
            }
            else
            {
                price = 700;
                Console.WriteLine("enter if end of week");
                bool endOfWeek = bool.Parse(Console.ReadLine());
                if (endOfWeek == true)
                {
                    price += price * 0.10;
                }

            }
            Console.WriteLine("enter if you have a membrship");
            bool mem = bool.Parse(Console.ReadLine());
            if (mem == true)
            {
                price -= price * 0.15;

            }
            Console.WriteLine("the total is " + price);


        }
        static void Tesk6()
        {
            Console.WriteLine("Enter your age ");
            int age = int.Parse(Console.ReadLine());
            double price = 0;
            if (age < 13)
            {
                price = 50;
                Console.WriteLine("Enter if it is Sturday");
                bool day = bool.Parse(Console.ReadLine());
                if (day == true)
                {
                    price += 10;
                }
            }
            else if (age < 18 && age > 12)
            {
                price = 70;
                Console.WriteLine("iF YOU ARE A member");
                bool member = bool.Parse(Console.ReadLine());
                if (member == true)
                {
                    price -= price * 0.20;
                }
            }
            else
            {
                price = 100;
                Console.WriteLine("IF you are a vip");
                bool vip = bool.Parse(Console.ReadLine());
                if (vip == true)
                {
                    price += price * 0.15;
                }
            }
            Console.WriteLine("The total is" + price);
        }
        static void Task7()
        {
            Console.WriteLine(" Enter age");
            int age=int.Parse(Console.ReadLine());
            int total;
            if (age < 24)
            {
                total = 600;
                Console.WriteLine("Enter if this is a car sport ");
                bool isSport = bool.Parse(Console.ReadLine());
                if (isSport == true)
                { 
                    total += total * 25/100;
                }
                
                

            }
            else if (age <51 && age>24)
            {
                total = 450;
                Console.WriteLine(" Enter  accidentlestyear  ");
                bool accidentlestyear = bool.Parse(Console.ReadLine());
                if(accidentlestyear == true)
                {
                    total += total * 20 / 100;
                }

            }
            else
            {
                total = 400;
                Console.WriteLine(" Enter if this is a reglar car");
                bool car = bool.Parse(Console.ReadLine());
                if (car == true)
                { 
                    total -= total * 10/100;
                }
            }
            Console.WriteLine("The total is "+ total);
        }

        static void Main(string[] args)
        {
          Tesk1();
          Tesk2();
          Tesk3();
          Tesk4();
          Tesk5();
         Tesk6();
            Task7();
        }
    }
}