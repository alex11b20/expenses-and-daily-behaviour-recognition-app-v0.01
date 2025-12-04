using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace expenses_and_daily_behaviour_recognition_app_v0._01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("WELCOME TO THE BRDET APP PLEASE ENTER YOUR NAME BEFORE YOU CONTINUE.");
            string name = Console.ReadLine();

            Console.WriteLine("HELLO " + name + ", PLEASE ENTER YOUR SURNAME");
            string surname = Console.ReadLine();

            Console.WriteLine("HELLO " + name + " " + surname + ", PLEASE ENTER YOUR AGE");
            int age = int.Parse(Console.ReadLine());

            if (age < 18)
            {
                Console.WriteLine("SORRY " + name + ", YOU MUST BE AT LEAST 18 YEARS OLD TO USE THIS APP.");
                return;
            }
            else if (age > 100)
            {
                Console.WriteLine("SORRY " + name + ", YOU ARE TOO OLD TO USE THIS APP YOU TURTLE.");
                return;
            }

            Console.WriteLine("PLEASE BE BRUTALLY HONEST AS YOU ANWSER THE NEXT COUPLE OF QUESTIONS " + name + " ");
            Console.WriteLine("WHAT IS YOUR MONTHLY INCOME?");
            double monthlyincome = double.Parse(Console.ReadLine());

            Console.WriteLine("HOW MUCH DO YOU SPEND ON GROCARIES PER MONTH?");
            double groceries = double.Parse(Console.ReadLine());

            Console.WriteLine("HOW MUCH DO YOU SPEND ON DAILY LEVEL?");
            double dailyexpenses = double.Parse(Console.ReadLine());

            Console.WriteLine("HOW MUCH DO YOU SPEND ON FUN MONTHLY?");
            double funexpenses = double.Parse(Console.ReadLine());

            Console.WriteLine("HOW MUCH DO YOU MANAGE TO SAVE PER MONTH?");
            double savings = double.Parse(Console.ReadLine());

            Console.Clear();


            Console.WriteLine("THANK YOU FOR YOUR ANSWERS " + name + " " + surname + "THESE ANWSERS COME INTO PLAY LATER... FOR NOW ");
            Console.WriteLine("PLEASE CONFIRM IF YOUR INFO IS OK BY PRESSING ENTER");

            double[] info = new double[5];
            info[0] = groceries;
            info[1] = dailyexpenses;
            info[2] = funexpenses;
            info[3] = savings;
            info[4] = monthlyincome;


            Console.WriteLine($"monthly income {info[0]}");
            Console.WriteLine($"grocaries {info[1]}");
            Console.WriteLine($"daily expenses {info[2]}");
            Console.WriteLine($"fun expenses {info[3]}");
            Console.WriteLine($"savings {info[4]}");

            Console.Clear();












            Console.ReadLine();
        }
    }
}
