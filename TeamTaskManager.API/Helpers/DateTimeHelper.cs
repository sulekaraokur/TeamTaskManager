using System;

namespace TeamTaskManager.API.Helpers;

public static class DateTimeHelper
{
    public static DateTime GetTurkeyTime()
    {
        try
        {
            // Windows
            var turkeyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, turkeyTimeZone);
        }
        catch (TimeZoneNotFoundException)
        {
            try
            {
                // Linux / macOS fallback
                var turkeyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
                return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, turkeyTimeZone);
            }
            catch (TimeZoneNotFoundException)
            {
                // Fallback to UTC+3 if not found
                return DateTime.UtcNow.AddHours(3);
            }
        }
    }
}
