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

int examDurationMinutes;

while (true)
{
    Console.Write("Duration in minutes (1-480): ");
    string enteredDuration = (Console.ReadLine() ?? "").Trim();

    bool isValidDuration =
        int.TryParse(enteredDuration, out int parsedDuration)
        && parsedDuration >= 1
        && parsedDuration <= 480;

    if (isValidDuration)
    {
        examDurationMinutes = parsedDuration;
        break;
    }

    Console.WriteLine("Invalid duration.");
}

DateTime examStartUtc =
    TimeZoneInfo.ConvertTimeToUtc(examStartGermany, germanyTimeZone);

DateTime examEndUtc =
    examStartUtc.AddMinutes(examDurationMinutes);

DateTime examEndGermany =
    TimeZoneInfo.ConvertTimeFromUtc(examEndUtc, germanyTimeZone);

DateTime loginOpensUtc = examStartUtc.AddMinutes(-30);
DateTime loginClosesUtc = examStartUtc.AddMinutes(15);

StringBuilder examTimesBuilder = new StringBuilder();

examTimesBuilder.AppendLine(
    "Exam".PadRight(14) + ": " + examTitle);

examTimesBuilder.AppendLine(
    "Germany".PadRight(14) + ": "
    + examStartGermany.ToString(
        "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
    + " to "
    + examEndGermany.ToString(
        "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));

examTimesBuilder.AppendLine(
    "UTC".PadRight(14) + ": "
    + examStartUtc.ToString(
        "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
    + " to "
    + examEndUtc.ToString(
        "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));

examTimesBuilder.AppendLine(
    "Login opens".PadRight(14) + ": "
    + loginOpensUtc.ToString(
        "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
    + " UTC");

examTimesBuilder.AppendLine(
    "Login closes".PadRight(14) + ": "
    + loginClosesUtc.ToString(
        "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
    + " UTC");

Console.Write(examTimesBuilder.ToString());

string answerKey;

while (true)
{
    Console.Write("Answer key: ");
    string enteredAnswerKey =
        (Console.ReadLine() ?? "").Replace(" ", "").ToUpperInvariant();

    StringBuilder cleanAnswerKeyBuilder = new StringBuilder();
    bool isValidAnswerKey = enteredAnswerKey.Length > 0;

    for (int i = 0; i < enteredAnswerKey.Length; i++)
    {
        char answer = enteredAnswerKey[i];

        if (answer >= 'A' && answer <= 'D')
        {
            cleanAnswerKeyBuilder.Append(answer);
        }
        else
        {
            isValidAnswerKey = false;
            break;
        }
    }

    if (isValidAnswerKey)
    {
        answerKey = cleanAnswerKeyBuilder.ToString();
        break;
    }

    Console.WriteLine("Invalid answer key. Use the letters A to D only.");
}
