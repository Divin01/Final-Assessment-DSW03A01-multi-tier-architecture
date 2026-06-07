using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLogic;

namespace BusinessLogic
{
    public static class BusinessLayer
    {
        static void Main(string[] args)
        {
        }
        public static List<string> ViewAvailableEquipment()
        {
            List<string> equipements = DataAccessLayer.LoadEquipments();

            List<string> availableEquipments = new List<string>();

            foreach (var item in equipements)
            {
                string[] fields = item.Split(',');

                if (fields[3] == "Available")
                {
                    availableEquipments.Add(item);
                }
            }
            return availableEquipments;
        }

        public static string BookEquipment(string equipmentId, string studentName, string studentNumber)
        {
            if (string.IsNullOrWhiteSpace(equipmentId))
            {
                return "Failed Operation, Equipment ID cannot be empty!";
            }
            if (string.IsNullOrWhiteSpace(studentName))
            {
                return "Failed Operation, Student Name cannot be empty!";
            }
            if (string.IsNullOrWhiteSpace(studentNumber))
            {
                return "Failed Operation, Student Number cannot be empty!";
            }

            List<string> equipments = DataAccessLayer.LoadEquipments();

            string equipmentStatus = CheckEquipmentStatus(equipments, equipmentId);

            if (equipmentStatus == null)
            {
                return "Failed Operation, Equipment Not Found!";
            }

            if (equipmentStatus != "Available")
            {
                return "Failed Operation, Equipment already borrowed!";
            }

            List<string> bookings = DataAccessLayer.LoadBookings();

            foreach (var item in bookings)
            {
                string[] fields = item.Split(',');

                if (fields[3] == studentNumber.Trim() && fields[4] == "Active")
                {
                    return "Failed Operaction, you cannot borrow an equipment since you have borrowed the equipment already so Return first the equipment!";
                }
            }

            string newId = GenerateNextBookingID(bookings);

            string New_cleanBooking = $"{newId},{equipmentId},{studentName},{studentNumber},Active";
            DataAccessLayer.SaveNewBooking(New_cleanBooking);

            List<string> updatedEquipements = new List<string>();

            foreach (var item in equipments)
            {
                string[] fields = item.Split(',');

                if (fields[0] == equipmentId.Trim())
                {
                    updatedEquipements.Add($"{fields[0]},{fields[1]},{fields[2]},Borrowed");
                }
                else
                {
                    updatedEquipements.Add(item);
                }
            }

            DataAccessLayer.UpdateEquipment(updatedEquipements);

            return "Equipment Successfully Booked!";
        }

        public static string ReturnEquipment(string bookingId)
        {
            if (string.IsNullOrWhiteSpace(bookingId))
            {
                return "Failed Operation, Equipment ID cannot be null";
            }

            List<string> bookings = DataAccessLayer.LoadBookings();

            string bookingLine = CheckBookingExist(bookings, bookingId);
            if (bookingLine == null)
            {
                return "Failed Operation, Booking does not exist!";
            }

            string[] bookingFields = bookingLine.Split(',');

            if (bookingFields[4] != "Active")
            {
                return "Failed Operation, Equipment has been returned already!";
            }


            List<string> updatedBookings = new List<string>();

            string equipmentId = bookingFields[1];

            foreach (var item in bookings)
            {
                string[] fields = item.Split(',');

                if (fields[1] == equipmentId.Trim())
                {
                    updatedBookings.Add($"{fields[0]},{fields[1]},{fields[2]},{fields[3]},Returned");
                }
                else
                {
                    updatedBookings.Add(item);
                }
            }

            DataAccessLayer.UpdateBookings(updatedBookings);


            List<string> equipments = DataAccessLayer.LoadEquipments();
            List<string> updatedEquipements = new List<string>();

            foreach (var item in equipments)
            {
                string[] fields = item.Split(',');

                if (fields[0] == equipmentId.Trim())
                {
                    updatedEquipements.Add($"{fields[0]},{fields[1]},{fields[2]},Available");
                }
                else
                {
                    updatedEquipements.Add(item);
                }
            }

            DataAccessLayer.UpdateEquipment(updatedEquipements);


            return "Equipment Returned SuccessFully!";
        }

        public static List<string> SearchBookings(string studentNumber)
        {
            List<string> bookings = DataAccessLayer.LoadBookings();
            List<string> results = new List<string>();

            foreach (var item in bookings)
            {
                string[] fields = item.Split(',');

                if (fields[3].Contains(studentNumber.Trim()))
                {
                    results.Add(item);
                }
            }

            return results;
        }
        public static string CheckBookingExist(List<string> bookings, string bookingId)
        {
            foreach (var bookingLine in bookings)
            {
                string[] fields = bookingLine.Split(',');

                if (fields[0] == bookingId.Trim())
                {
                    return bookingLine;
                }
            }
            return null;
        }

        public static string GenerateNextBookingID(List<string> bookings)
        {

            int max = 0;

            foreach (var item in bookings)
            {
                string[] fields = item.Split(',');

                if (fields[0].StartsWith("B"))
                {
                    string cleanedNumber = fields[0].Substring(1);

                    if (int.TryParse(cleanedNumber, out int number))
                    {
                        if (number > max)
                        {
                            max = number;
                        }
                    }
                }
            }

            return $"B{(max + 1).ToString("D3")}";
        }

        public static string CheckEquipmentStatus(List<string> equipments, string equipmentId)
        {
            foreach (var item in equipments)
            {
                string[] fields = item.Split(',');

                if (fields[0] == equipmentId.Trim())
                {
                    return fields[3];
                }
            }

            return null;
        }


    }
}
