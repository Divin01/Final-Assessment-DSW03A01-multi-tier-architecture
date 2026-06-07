using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic;

namespace PresentationLogic
{
    class PresentationLayer
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("      ---MAIN MENU---");
                Console.WriteLine("-----------------------------");

                Console.WriteLine("1. View available equipment");
                Console.WriteLine("2. Book equipment");
                Console.WriteLine("3. Return equipment");
                Console.WriteLine("4. Search bookings");
                Console.WriteLine("5. Exit");

                Console.Write(">>> ");

                string user_option = Console.ReadLine();

                if (user_option.Trim() == "1")
                {
                    List<string> availableEquipments = BusinessLayer.ViewAvailableEquipment();
                    if (availableEquipments.Count() > 0)
                    {
                        Console.WriteLine("             ---Available Equipments---        ");
                        Console.WriteLine("------------------------------------------------------------");

                        foreach (var item in availableEquipments)
                        {
                            string[] fields = item.Split(',');
                            Console.WriteLine($"{fields[0]}\t|{fields[1]}\t|{fields[2]}\t|{fields[3]}");
                        }
                        Console.WriteLine("------------------------------------------------------------");

                        Console.Write("\nPress any key to continue...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                    else
                    {
                        Console.WriteLine("No bookings Available Found!");
                        Console.Write("\nPress any key to continue...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
                else if (user_option.Trim() == "2")
                {
                    Console.Write("Enter the Equipment ID: ");
                    string equipmentId = Console.ReadLine();
                    
                    Console.Write("Enter the Student Name: ");
                    string studentName = Console.ReadLine();

                    Console.Write("Enter the Student Number: ");
                    string studentNumber = Console.ReadLine();
                    Console.WriteLine("-----------------------------\n");


                    Console.WriteLine(BusinessLayer.BookEquipment(equipmentId, studentName, studentNumber));
                    Console.Write("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
                else if (user_option.Trim() == "3")
                {
                    Console.Write("Enter the booking ID: ");
                    string bookingId = Console.ReadLine();

                    Console.WriteLine("-----------------------------\n");

                    Console.WriteLine(BusinessLayer.ReturnEquipment(bookingId));
                    Console.Write("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
                else if (user_option.Trim() == "4")
                {
                    Console.Write("Enter in full or partial the student Number: ");
                    string studentNumber = Console.ReadLine();
                    Console.WriteLine("-----------------------------\n");


                    List<string> foundBookings = BusinessLayer.SearchBookings(studentNumber);

                    if (foundBookings.Count() > 0)
                    {
                        foreach (var item in foundBookings)
                        {
                            string[] fields = item.Split(',');
                            Console.WriteLine($"{fields[0]}\t|{fields[1]}\t|{fields[2]}\t|{fields[3]}|\t{fields[4]}");
                        }
                        Console.Write("\nPress any key to continue...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                    else 
                    {
                        Console.WriteLine("No bookings Found!");
                        Console.Write("\nPress any key to continue...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
                else if (user_option.Trim() == "5")
                {
                    Console.WriteLine("Shut Down! GoodBye, Thanks for using our system!");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Option, Please Choose the correct Option");
                    Console.Write("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }


            }

            Console.Write("\nPress any key to Close...");
            Console.ReadKey();
        }
    }
}
