using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Entitis.Helpers
{
    public class ValidateClass
    {
        public string ValidateName(string name)
        {
            if (name.Length < 2)
                return "שגיאה: שם זה אינו תקין";

            return null;
        }
        public string ValidatePhone(string phone)
        {
            string pattern = "^(05\\d{8}|(03|04|02|08)\\d{7})$";
            if (Regex.IsMatch(phone, pattern))
            {
                return null;
            }

            return "מספר הטלפון/פלאפון אינו תקין";
        }
        public string ValidateDateOfBirth(DateOnly dateOfBirth)
        {
            var age = CalculateAge(dateOfBirth);
            if (age < 4 || age > 14)
                return "שגיאה: גיל השחקן חייב להיות בין 4 ל-14.";

            return null;
        }
        private int CalculateAge(DateOnly dateOfBirth)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var age = today.Year - dateOfBirth.Year;

            if (dateOfBirth > today.AddYears(-age))
                age--;

            return age;
        }
        public string IsValidScore(int score)
        {
            if (score > 0 && score <= 100)
                return null;
            else
                return "ציון לא תקין";

        }
        public string ValidateTimes(TimeOnly startTime, TimeOnly endTime, TimeOnly duration)
        {
            if (startTime >= endTime)
            {
                return "StartTime must be earlier than EndTime.";
            }

            TimeSpan durationTimeSpan = new TimeSpan(duration.Hour, duration.Minute, duration.Second);

            TimeOnly calculatedEndTime = startTime.Add(durationTimeSpan);

            if (Math.Abs((calculatedEndTime.ToTimeSpan() - endTime.ToTimeSpan()).TotalSeconds) > 1)
            {
                return "Duration must match the difference between StartTime and EndTime.";
            }
            return null;
        }

    }
}
