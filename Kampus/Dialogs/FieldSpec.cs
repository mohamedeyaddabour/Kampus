using System;
using System.Globalization;

namespace Kampus
{
    public enum FieldKind { Text, Multiline, Choice, Date, Time }

    // Describes one input in a create or edit window
    public class FieldSpec
    {
        public static readonly string[] Weekdays =
        {
            "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
        };

        private static readonly string[] TimeFormats = { "hh\\:mm", "h\\:mm" };

        public string Key { get; }
        public string Label { get; }
        public FieldKind Kind { get; }
        public bool Required { get; }
        public string[] Options { get; }
        public string Default { get; }

        public FieldSpec(string key, string label, FieldKind kind, bool required, string[] options = null, string defaultValue = "")
        {
            Key = key;
            Label = label;
            Kind = kind;
            Required = required;
            Options = options ?? new string[0];
            Default = defaultValue ?? "";
        }

        public static bool IsTime(string value)
        {
            TimeSpan parsed;
            return TimeSpan.TryParseExact(value, TimeFormats, CultureInfo.InvariantCulture, out parsed);
        }

        public static TimeSpan ToTime(string value)
        {
            return TimeSpan.ParseExact(value, TimeFormats, CultureInfo.InvariantCulture);
        }

        public static string FromTime(TimeSpan value)
        {
            return value.ToString("hh\\:mm", CultureInfo.InvariantCulture);
        }

        public static DateTime ToDate(string value)
        {
            return DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        public static string FromDate(DateTime value)
        {
            return value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
    }
}
