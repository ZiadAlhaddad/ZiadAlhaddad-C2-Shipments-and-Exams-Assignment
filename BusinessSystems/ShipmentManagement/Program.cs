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

}