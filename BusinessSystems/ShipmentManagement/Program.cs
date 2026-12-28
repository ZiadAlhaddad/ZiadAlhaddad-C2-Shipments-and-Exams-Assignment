using System.Globalization;
using System.Text;

StringBuilder dailyShipmentList = new StringBuilder();

int shipmentCount = 0;
int scheduledCount = 0;
int inTransitCount = 0;
int overdueCount = 0;
int deliveredOnTimeCount = 0;
int deliveredLateCount = 0;
int deliveredCount = 0;

long totalTripMinutes = 0;

while (true)
{
    string reference;

    while (true)
    {
        Console.Write("Shipment reference: ");
        reference = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

        bool isValid = reference.Length == 7 && reference.StartsWith("SH-");

        if (isValid)
        {
            for (int i = 3; i < reference.Length; i++)
            {
                if (reference[i] < '0' || reference[i] > '9')
                {
                    isValid = false;
                    break;
                }
            }
        }

        if (isValid)
        {
            break;
        }

        Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
    }

    string customerName;

    while (true)
    {
        Console.Write("Customer name: ");
        string enteredName = (Console.ReadLine() ?? "").Trim();

        StringBuilder cleanNameBuilder = new StringBuilder();
        bool isValidName = true;
        bool previousWasSpace = true;
        bool firstLetterInWord = true;

        for (int i = 0; i < enteredName.Length; i++)
        {
            char currentCharacter = enteredName[i];

            if (currentCharacter == ' ')
            {
                if (!previousWasSpace && cleanNameBuilder.Length > 0)
                {
                    cleanNameBuilder.Append(' ');
                    previousWasSpace = true;
                    firstLetterInWord = true;
                }
            }
            else if (char.IsLetter(currentCharacter))
            {
                if (firstLetterInWord)
                {
                    cleanNameBuilder.Append(
                        char.ToUpperInvariant(currentCharacter));

                    firstLetterInWord = false;
                }
                else
                {
                    cleanNameBuilder.Append(
                        char.ToLowerInvariant(currentCharacter));
                }

                previousWasSpace = false;
            }
            else
            {
                isValidName = false;
                break;
            }
        }

        if (isValidName && cleanNameBuilder.Length > 0)
        {
            customerName = cleanNameBuilder.ToString();
            break;
        }

        Console.WriteLine("Invalid name. Use letters and spaces only.");
    }

    string origin;
    string originTimeZoneId;

    while (true)
    {
        Console.Write("Origin (Berlin, Cairo or Dubai): ");
        string enteredOrigin =
            (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

        if (enteredOrigin == "berlin")
        {
            origin = "Berlin";
            originTimeZoneId = "Europe/Berlin";
            break;
        }

        if (enteredOrigin == "cairo")
        {
            origin = "Cairo";
            originTimeZoneId = "Africa/Cairo";
            break;
        }

        if (enteredOrigin == "dubai")
        {
            origin = "Dubai";
            originTimeZoneId = "Asia/Dubai";
            break;
        }

        Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
    }
    string destination;

    while (true)
    {
        Console.Write("Destination (Berlin, Cairo or Dubai): ");
        string enteredDestination =
            (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

        if (enteredDestination == "berlin")
        {
            destination = "Berlin";
        }
        else if (enteredDestination == "cairo")
        {
            destination = "Cairo";
        }
        else if (enteredDestination == "dubai")
        {
            destination = "Dubai";
        }
        else
        {
            Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
            continue;
        }

        if (destination == origin)
        {
            Console.WriteLine("Destination must be different from origin.");
            continue;
        }

        break;
    }

    string category;

    while (true)
    {
        Console.Write("Category (Express, Standard or Heavy Cargo): ");
        string enteredCategory =
            (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

        if (enteredCategory == "express")
        {
            category = "Express";
            break;
        }

        if (enteredCategory == "standard")
        {
            category = "Standard";
            break;
        }

        if (enteredCategory == "heavy cargo")
        {
            category = "Heavy Cargo";
            break;
        }

        Console.WriteLine("Unknown category.");
    }

    TimeZoneInfo originTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById(originTimeZoneId);

    DateTime registrationLocalTime;

    while (true)
    {
        Console.Write("Registration date (yyyy-MM-dd): ");
        string enteredDate = (Console.ReadLine() ?? "").Trim();

        Console.Write("Registration time (HH:mm): ");
        string enteredTime = (Console.ReadLine() ?? "").Trim();

        string enteredDateAndTime = enteredDate + " " + enteredTime;

        bool hasValidDateAndTime = DateTime.TryParseExact(
            enteredDateAndTime,
            "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime parsedRegistrationTime);

        if (!hasValidDateAndTime)
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        if (originTimeZone.IsInvalidTime(parsedRegistrationTime))
        {
            Console.WriteLine("This time does not exist. Enter another time.");
            continue;
        }

        if (originTimeZone.IsAmbiguousTime(parsedRegistrationTime))
        {
            Console.WriteLine("This time happens twice. Enter another time.");
            continue;
        }

        registrationLocalTime = parsedRegistrationTime;
        break;
    }

}
