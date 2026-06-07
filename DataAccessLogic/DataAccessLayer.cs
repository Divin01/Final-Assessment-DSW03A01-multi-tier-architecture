using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DataAccessLogic
{
    public static class DataAccessLayer
    {
        static void Main(string[] args)
        {
        }

        public static string equipmentPath = "./equipment.csv";

        public static string bookingPath = "./bookings.csv";

        public static List<string> allowedEquipmentStatuses = new List<string>()
        {
            "Available",
            "Borrowed"
        };

        public static List<string> allowedBookingStatuses = new List<string>()
        {
            "Active",
            "Returned"
        };

        public static List<string> equipments = new List<string>();

        public static List<string> bookings = new List<string>();

        public static List<string> LoadEquipments()
        {
            equipments.Clear();

            using (StreamReader reader = new StreamReader(equipmentPath))
            {
                string line;
                bool firstLine = true;

                while ((line = reader.ReadLine()) != null)
                {
                    if (firstLine)
                    {
                        firstLine = false;
                        continue;
                    }

                    string[] fields = line.Split(',');

                    if (fields.Length != 4)
                    {
                        continue;
                    }

                    string equipmentId = fields[0].Trim();
                    string name = fields[1].Trim();
                    string category = fields[2].Trim();
                    string status = fields[3].Trim();

                    if (string.IsNullOrWhiteSpace(equipmentId) ||
                        string.IsNullOrWhiteSpace(name) ||
                        string.IsNullOrWhiteSpace(category) ||
                        string.IsNullOrWhiteSpace(status))
                    {
                        continue;
                    }

                    if (!allowedEquipmentStatuses.Contains(status))
                    {
                        continue;
                    }

                    string cleaned_equipment = $"{equipmentId},{name},{category},{status}";

                    equipments.Add(cleaned_equipment);
                }
            }

            return equipments;

        }
        public static List<string> LoadBookings()
        {
            bookings.Clear();

            using (StreamReader reader = new StreamReader(bookingPath))
            {
                string line;
                bool firstLine = true;

                while ((line = reader.ReadLine()) != null)
                {
                    if (firstLine)
                    {
                        firstLine = false;
                        continue;
                    }

                    string[] fields = line.Split(',');

                    if (fields.Length != 5)
                    {
                        continue;
                    }

                    string bookingId = fields[0].Trim();
                    string equipmentId = fields[1].Trim();
                    string studentName = fields[2].Trim();
                    string studentNumber = fields[3].Trim();
                    string status = fields[4].Trim();


                    if (string.IsNullOrWhiteSpace(bookingId) ||
                        string.IsNullOrWhiteSpace(equipmentId) ||
                        string.IsNullOrWhiteSpace(studentName) ||
                        string.IsNullOrWhiteSpace(studentNumber) ||
                        string.IsNullOrWhiteSpace(status))
                    {
                        continue;
                    }

                    if (!allowedBookingStatuses.Contains(status))
                    {
                        continue;
                    }

                    string cleaned_booking = $"{bookingId},{equipmentId},{studentName},{studentNumber},{status}";

                    bookings.Add(cleaned_booking);
                }
            }

            return bookings;

        }

        public static void SaveNewBooking(string newBooking)
        {
            bookings.Add(newBooking);

            using (StreamWriter writer = new StreamWriter(bookingPath, false))
            {
                writer.WriteLine("bookingId,equipmentId,studentName,studentNumber,status");

                foreach (var item in bookings)
                {
                    writer.WriteLine(item);
                }
            }
        }

        public static void UpdateBookings(List<string> updatedBookings)
        {

            using (StreamWriter writer = new StreamWriter(bookingPath, false))
            {
                writer.WriteLine("bookingId,equipmentId,studentName,studentNumber,status");

                foreach (var item in updatedBookings)
                {
                    writer.WriteLine(item);
                }
            }
        }

        public static void UpdateEquipment(List<string> updatedEquipments)
        {

            using (StreamWriter writer = new StreamWriter(equipmentPath, false))
            {
                writer.WriteLine("bookingId,equipmentId,studentName,studentNumber,status");

                foreach (var item in updatedEquipments)
                {
                    writer.WriteLine(item);
                }
            }
        }
    }
}
