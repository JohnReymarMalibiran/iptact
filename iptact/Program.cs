using System;
using System.Collections.Generic;

namespace IPT101_Activity
{
    class Program
    {
        // Requirement: Dictionary named exactly as requested
        static Dictionary<string, EmployeeRecord> EmployeeTimeinTimeOutRecord = new Dictionary<string, EmployeeRecord>();

        static void Main(string[] args)
        {
            Console.WriteLine("--- Employee Time-In System ---");

            // Input Employee Number
            Console.Write("Enter Employee Number: ");
            string id = Console.ReadLine() ?? "Unknown";

            // Input Office Location
            Console.Write("Which office are you located? (Philippines, United States, India): ");
            string location = Console.ReadLine() ?? "Philippines";

            // Time Zone Logic
            TimeZoneInfo zone = GetTimeZone(location);
            DateTime localNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone);

            // Create and store the record
            EmployeeRecord record = new EmployeeRecord
            {
                EmployeeNumber = id,
                EmployeeName = "John Doe", // Sample Name as per requirements
                OfficeLocation = location,
                TimeIn = localNow
            };

            // Add to dictionary
            if (!EmployeeTimeinTimeOutRecord.ContainsKey(id))
            {
                EmployeeTimeinTimeOutRecord.Add(id, record);
            }

            // Output in 12-hour format and local date
            Console.WriteLine("\nYou clocked in at:");
            Console.WriteLine($"Date: {record.TimeIn:MM/dd/yy}"); 
            Console.WriteLine($"Time: {record.TimeIn:hh:mm:ss tt}");

            Console.WriteLine("\nEmployee Log:");
            Console.WriteLine($"Name: {record.EmployeeName}");
            Console.WriteLine($"Location: {record.OfficeLocation}");
            Console.WriteLine($"Time-In: {record.TimeIn:MM/dd/yy hh:mm:ss tt}");
        }

        static TimeZoneInfo GetTimeZone(string location)
        {
            return location.ToLower() switch
            {
                "philippines" => TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time"),
                "united states" => TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"),
                "india" => TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"),
                _ => TimeZoneInfo.Local
            };
        }
    }
}