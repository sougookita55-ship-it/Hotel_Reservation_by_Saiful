using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace htel
{
    class Customer
    {
        public string Name; public int Nights; public string RoomService; public double Cost;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\t\t\tWelcome to sydney hotel");
            List<Customer> customers = new List<Customer>();

            //lopp to repeat the step
            while (true)
            {
                //taking user inputs
                Console.WriteLine("Enter Customer Name:");
                string Name = Console.ReadLine();

                Console.WriteLine("Enter Number of night you are staying:");
                int NumberOfnight = 0;

                while (true)
                {
                    NumberOfnight = int.Parse(Console.ReadLine());
                    if (NumberOfnight >= 1 && NumberOfnight <= 20)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid number of nights must be between 1 and 20:");
                    }
                }

                Console.WriteLine("Enter yes or no to indicate whether you want room service (for yes: y ,for no : n) :");
                string roomService;
                while (true)
                {
                    roomService = Console.ReadLine().Trim().ToLower();
                    if (roomService == "y" || roomService == "n") break;
                    Console.WriteLine("Please enter yes or no:");
                }

                double cost = CalculateCost(NumberOfnight, roomService == "y");

                Customer c = new Customer();
                c.Name = Name;
                c.Nights = NumberOfnight;
                c.RoomService = roomService;
                c.Cost = cost;
                customers.Add(c);

                //printing results
                Console.WriteLine("Total price for " + Name + " is $" + cost);

                //taking input to quit or continue
                Console.WriteLine("________________________________________");
                Console.WriteLine("Press q to exit Or press any other key to continue:");
                string choice = Console.ReadLine();
                if (choice == "q" || choice == "Q")
                {
                    break;
                }

                Console.WriteLine("________________________________________");
            }

            //displaying the data in form of table
            Console.WriteLine("\t\t\tSummery of reservation");
            Console.WriteLine("Name\t\t\tNumber of room\t\tRoom service\t\tCharge");
            foreach (Customer c in customers)
            {
                Console.WriteLine(c.Name + "\t\t\t" + c.Nights + "\t\t\t" + c.RoomService + "\t\t" + c.Cost);
            }

            //check highest and lowest spending
            var top = customers.OrderByDescending(c => c.Cost).First();
            var bottom = customers.OrderBy(c => c.Cost).First();
            Console.WriteLine("Customer spending the most is " + top.Name + " $" + top.Cost);
            Console.WriteLine("Customer spending the least is " + bottom.Name + " $" + bottom.Cost);
        }

        static double CalculateCost(int nights, bool roomService)
        {
            double cost = nights <= 3 ? nights * 100 : nights <= 10 ? nights * 80.5 : nights * 75.3;
            if (roomService) cost *= 1.10;
            return cost;
        }
    }
}