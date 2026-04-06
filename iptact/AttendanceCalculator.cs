using System;

namespace IPT101_Activity
{
    // Abstract class for mathematical computations
    public abstract class AttendanceCalculator
    {
        public abstract string CalculateShiftNotes(double totalHours);
    }

    // Inheritance: Implementing the logic
    public class WorkHoursProcessor : AttendanceCalculator
    {
        public override string CalculateShiftNotes(double totalHours)
        {
            // If the total number of hours is exactly 9 hours, the note should be empty.
            if (totalHours == 9) 
            {
                return ""; 
            }
            // If total hours is less than 9 hours, it should contain "early out"
            else if (totalHours < 9)
            {
                double remainingHours = 9 - totalHours;
                return $"Early Out. Hours left: {remainingHours} hours";
            }
            // If total hours is more than 9 hours, it should contain "overtime"
            else
            {
                double extraHours = totalHours - 9;
                return $"Overtime. Hours extended: {extraHours} hours";
            }
        }
    }
}