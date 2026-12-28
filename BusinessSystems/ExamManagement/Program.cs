using System.Globalization;
using System.Text;

string examTitle;

while (true)
{
    Console.Write("Exam title: ");
    examTitle = (Console.ReadLine() ?? "").Trim();

    if (examTitle.Length > 0)
    {
        break;
    }

    Console.WriteLine("Title cannot be empty.");
}

TimeZoneInfo germanyTimeZone =
    TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

DateTime examStartGermany;

while (true)
{
    Console.Write("Exam date in Germany (yyyy-MM-dd): ");
    string enteredDate = (Console.ReadLine() ?? "").Trim();

    Console.Write("Exam time in Germany (HH:mm): ");
    string enteredTime = (Console.ReadLine() ?? "").Trim();

    string enteredDateAndTime = enteredDate + " " + enteredTime;

    bool hasValidDateAndTime = DateTime.TryParseExact(
        enteredDateAndTime,
        "yyyy-MM-dd HH:mm",
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out DateTime parsedExamStart);

    if (!hasValidDateAndTime)
    {
        Console.WriteLine("Invalid date or time.");
        continue;
    }

    if (germanyTimeZone.IsInvalidTime(parsedExamStart))
    {
        Console.WriteLine("This time does not exist. Enter another time.");
        continue;
    }

    if (germanyTimeZone.IsAmbiguousTime(parsedExamStart))
    {
        Console.WriteLine("This time happens twice. Enter another time.");
        continue;
    }

    examStartGermany = parsedExamStart;
    break;
}