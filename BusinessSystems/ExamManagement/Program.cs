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

StringBuilder dailyCandidateList = new StringBuilder();

int candidateCount = 0;
int acceptedCount = 0;
int rejectedCount = 0;
int passedCount = 0;
int failedCount = 0;
int invalidSubmissionCount = 0;
int scoredCandidateCount = 0;

double totalScore = 0;
double highestScore = 0;

int certificateCounter = 1;

while (true)
{
    candidateCount++;

    string candidateName;

    while (true)
    {
        Console.Write("Candidate full name: ");
        string enteredName = (Console.ReadLine() ?? "").Trim();

        StringBuilder cleanCandidateNameBuilder = new StringBuilder();
        bool isValidName = true;
        bool previousWasSpace = true;
        bool firstLetterInWord = true;
        int wordCount = 0;

        for (int i = 0; i < enteredName.Length; i++)
        {
            char currentCharacter = enteredName[i];

            if (currentCharacter == ' ')
            {
                if (!previousWasSpace
                    && cleanCandidateNameBuilder.Length > 0)
                {
                    cleanCandidateNameBuilder.Append(' ');
                    previousWasSpace = true;
                    firstLetterInWord = true;
                }
            }
            else if (char.IsLetter(currentCharacter))
            {
                if (firstLetterInWord)
                {
                    cleanCandidateNameBuilder.Append(
                        char.ToUpperInvariant(currentCharacter));

                    wordCount++;
                    firstLetterInWord = false;
                }
                else
                {
                    cleanCandidateNameBuilder.Append(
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

        if (isValidName
            && cleanCandidateNameBuilder.Length > 0
            && wordCount >= 2)
        {
            candidateName = cleanCandidateNameBuilder.ToString();
            break;
        }

        Console.WriteLine(
            "Invalid name. Enter first and last name, letters only.");
    }

    string candidateLocation;
    string candidateTimeZoneId;

    while (true)
    {
        Console.Write(
            "Location (1 Germany, 2 Egypt, 3 UAE, 4 New York): ");

        string enteredLocation = (Console.ReadLine() ?? "").Trim();

        if (enteredLocation == "1")
        {
            candidateLocation = "Germany";
            candidateTimeZoneId = "Europe/Berlin";
            break;
        }

        if (enteredLocation == "2")
        {
            candidateLocation = "Egypt";
            candidateTimeZoneId = "Africa/Cairo";
            break;
        }

        if (enteredLocation == "3")
        {
            candidateLocation = "UAE";
            candidateTimeZoneId = "Asia/Dubai";
            break;
        }

        if (enteredLocation == "4")
        {
            candidateLocation = "New York";
            candidateTimeZoneId = "America/New_York";
            break;
        }

        Console.WriteLine("Invalid location. Enter a number from 1 to 4.");
    }

    TimeZoneInfo candidateTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById(candidateTimeZoneId);

    DateTimeOffset examStartForCandidate =
        TimeZoneInfo.ConvertTime(
            new DateTimeOffset(examStartUtc),
            candidateTimeZone);

    DateTimeOffset examEndForCandidate =
        TimeZoneInfo.ConvertTime(
            new DateTimeOffset(examEndUtc),
            candidateTimeZone);

    Console.WriteLine(
        "Local exam start: "
        + examStartForCandidate.ToString(
            "yyyy-MM-dd HH:mm zzz", CultureInfo.InvariantCulture));

    Console.WriteLine(
        "Local exam end  : "
        + examEndForCandidate.ToString(
            "yyyy-MM-dd HH:mm zzz", CultureInfo.InvariantCulture));

    bool candidateAccepted = false;
    string loginDecision = "";
    DateTime candidateLoginUtc = DateTime.MinValue;
    DateTime candidateStartUtc = examStartUtc;
    int availableExamMinutes = 0;

    while (true)
    {
        Console.Write("Local login time (yyyy-MM-dd HH:mm): ");
        string enteredLoginTime = (Console.ReadLine() ?? "").Trim();

        bool hasValidLoginTime = DateTime.TryParseExact(
            enteredLoginTime,
            "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime parsedLoginLocalTime);

        if (!hasValidLoginTime)
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        if (candidateTimeZone.IsInvalidTime(parsedLoginLocalTime))
        {
            Console.WriteLine("This time does not exist. Enter another time.");
            continue;
        }

        if (candidateTimeZone.IsAmbiguousTime(parsedLoginLocalTime))
        {
            Console.WriteLine("This time happens twice. Enter another time.");
            continue;
        }

        DateTime parsedLoginUtc =
            TimeZoneInfo.ConvertTimeToUtc(
                parsedLoginLocalTime,
                candidateTimeZone);

        if (parsedLoginUtc < loginOpensUtc)
        {
            loginDecision = "Rejected: too early";
            Console.WriteLine(loginDecision);
            break;
        }

        if (parsedLoginUtc > loginClosesUtc
            || parsedLoginUtc > examEndUtc)
        {
            loginDecision = "Rejected: too late";
            Console.WriteLine(loginDecision);
            break;
        }

        candidateAccepted = true;
        candidateLoginUtc = parsedLoginUtc;

        if (parsedLoginUtc < examStartUtc)
        {
            int waitMinutes =
                (int)(examStartUtc - parsedLoginUtc).TotalMinutes;

            loginDecision =
                "Accepted, wait " + waitMinutes + " minutes";

            candidateStartUtc = examStartUtc;
            availableExamMinutes = examDurationMinutes;
        }
        else if (parsedLoginUtc == examStartUtc)
        {
            loginDecision = "Accepted on time";

            candidateStartUtc = examStartUtc;
            availableExamMinutes = examDurationMinutes;
        }
        else
        {
            int lateMinutes =
                (int)(parsedLoginUtc - examStartUtc).TotalMinutes;

            loginDecision =
                "Accepted late by " + lateMinutes + " minutes";

            candidateStartUtc = parsedLoginUtc;

            availableExamMinutes =
                (int)(examEndUtc - parsedLoginUtc).TotalMinutes;
        }

        Console.WriteLine(loginDecision);
        Console.WriteLine(
            "Available exam time: " + availableExamMinutes + " minutes");

        break;
    }

    string candidateSummaryLine;

    if (!candidateAccepted)
    {
        rejectedCount++;

        candidateSummaryLine =
            candidateCount + ". " + candidateName
            + " | " + candidateLocation
            + " | " + loginDecision;
    }
    else
    {
        acceptedCount++;

        bool submissionIsAllowed = false;
        DateTime submissionLocalTime = DateTime.MinValue;
        DateTime submissionUtc = DateTime.MinValue;

        while (true)
        {
            Console.Write("Local submission time (yyyy-MM-dd HH:mm): ");
            string enteredSubmissionTime =
                (Console.ReadLine() ?? "").Trim();

            bool hasValidSubmissionTime = DateTime.TryParseExact(
                enteredSubmissionTime,
                "yyyy-MM-dd HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime parsedSubmissionLocalTime);

            if (!hasValidSubmissionTime)
            {
                Console.WriteLine("Invalid date or time.");
                continue;
            }

            if (candidateTimeZone.IsInvalidTime(parsedSubmissionLocalTime))
            {
                Console.WriteLine(
                    "This time does not exist. Enter another time.");
                continue;
            }

            if (candidateTimeZone.IsAmbiguousTime(parsedSubmissionLocalTime))
            {
                Console.WriteLine(
                    "This time happens twice. Enter another time.");
                continue;
            }

            DateTime parsedSubmissionUtc =
                TimeZoneInfo.ConvertTimeToUtc(
                    parsedSubmissionLocalTime,
                    candidateTimeZone);

            if (parsedSubmissionUtc < candidateStartUtc
                || parsedSubmissionUtc > examEndUtc)
            {
                Console.WriteLine(
                    "Submission rejected: outside the allowed time.");

                break;
            }

            submissionLocalTime = parsedSubmissionLocalTime;
            submissionUtc = parsedSubmissionUtc;
            submissionIsAllowed = true;
            break;
        }

        if (!submissionIsAllowed)
        {
            invalidSubmissionCount++;

            candidateSummaryLine =
                candidateCount + ". " + candidateName
                + " | " + candidateLocation
                + " | Invalid submission";
        }
        else
        {
            string candidateAnswers;

            while (true)
            {
                Console.Write("Answers (A-D, - for blank): ");
                string enteredAnswers =
                    (Console.ReadLine() ?? "")
                    .Replace(" ", "")
                    .ToUpperInvariant();

                StringBuilder cleanAnswersBuilder = new StringBuilder();
                bool areAnswersValid = true;

                for (int i = 0; i < enteredAnswers.Length; i++)
                {
                    char answer = enteredAnswers[i];

                    if ((answer >= 'A' && answer <= 'D') || answer == '-')
                    {
                        cleanAnswersBuilder.Append(answer);
                    }
                    else
                    {
                        areAnswersValid = false;
                        break;
                    }
                }

                if (areAnswersValid
                    && cleanAnswersBuilder.Length == answerKey.Length)
                {
                    candidateAnswers = cleanAnswersBuilder.ToString();
                    break;
                }

                Console.WriteLine(
                    "Invalid answers. Use A to D, or - for a blank.");
            }

            StringBuilder markingBuilder = new StringBuilder();
            int correctAnswerCount = 0;

            for (int i = 0; i < answerKey.Length; i++)
            {
                if (candidateAnswers[i] == '-')
                {
                    markingBuilder.Append('-');
                }
                else if (candidateAnswers[i] == answerKey[i])
                {
                    markingBuilder.Append('+');
                    correctAnswerCount++;
                }
                else
                {
                    markingBuilder.Append('x');
                }
            }

            double score =
                (double)correctAnswerCount / answerKey.Length * 100;

            string grade;

            if (score >= 90)
            {
                grade = "Excellent";
            }
            else if (score >= 80)
            {
                grade = "Very Good";
            }
            else if (score >= 70)
            {
                grade = "Good";
            }
            else if (score >= 60)
            {
                grade = "Pass";
            }
            else
            {
                grade = "Fail";
            }

            int usedMinutes =
                (int)(submissionUtc - candidateStartUtc).TotalMinutes;

            string scoreText =
                score.ToString("F2", CultureInfo.InvariantCulture);

            StringBuilder resultBuilder = new StringBuilder();

            resultBuilder.AppendLine("========================================");
            resultBuilder.AppendLine("              EXAM RESULT");
            resultBuilder.AppendLine("========================================");

            resultBuilder.AppendLine(
                "Candidate".PadRight(15) + ": " + candidateName);

            resultBuilder.AppendLine(
                "Exam".PadRight(15) + ": " + examTitle);

            resultBuilder.AppendLine(
                "Location".PadRight(15) + ": " + candidateLocation);

            resultBuilder.AppendLine(
                "Used time".PadRight(15) + ": " + usedMinutes + " minutes");

            resultBuilder.AppendLine(
                "Answer key".PadRight(15) + ": " + answerKey);

            resultBuilder.AppendLine(
                "Your answers".PadRight(15) + ": " + candidateAnswers);

            resultBuilder.AppendLine(
                "Marking".PadRight(15) + ": " + markingBuilder.ToString());

            resultBuilder.AppendLine(
                "Correct".PadRight(15) + ": "
                + correctAnswerCount + " of " + answerKey.Length);

            resultBuilder.AppendLine(
                "Score".PadRight(15) + ": " + scoreText + "%");

            resultBuilder.AppendLine(
                "Grade".PadRight(15) + ": " + grade);

            resultBuilder.AppendLine("========================================");

            Console.Write(resultBuilder.ToString());

            scoredCandidateCount++;
            totalScore += score;

            if (scoredCandidateCount == 1 || score > highestScore)
            {
                highestScore = score;
            }

            if (score >= 60)
            {
                passedCount++;

                char firstInitial = candidateName[0];
                char lastInitial = candidateName[0];

                for (int i = 0; i < candidateName.Length - 1; i++)
                {
                    if (candidateName[i] == ' ')
                    {
                        lastInitial = candidateName[i + 1];
                    }
                }

                DateTime submissionGermanyDate =
                    TimeZoneInfo.ConvertTimeFromUtc(
                        submissionUtc,
                        germanyTimeZone).Date;

                DateTime certificateExpiryDate =
                    submissionGermanyDate.AddYears(2);

                string certificateNumber =
                    "CERT-"
                    + submissionGermanyDate.ToString(
                        "yyyyMMdd", CultureInfo.InvariantCulture)
                    + "-"
                    + firstInitial
                    + lastInitial
                    + "-"
                    + certificateCounter.ToString(
                        "D4", CultureInfo.InvariantCulture);

                StringBuilder certificateBuilder = new StringBuilder();

                certificateBuilder.AppendLine("Certificate {NUMBER}");
                certificateBuilder.AppendLine(
                    "This certifies that {NAME} passed {EXAM}");
                certificateBuilder.Append(
                    "with grade {GRADE} on {DATE}. Valid until {EXPIRY}.");

                certificateBuilder.Replace(
                    "{NUMBER}", certificateNumber);

                certificateBuilder.Replace(
                    "{NAME}", candidateName);

                certificateBuilder.Replace(
                    "{EXAM}", examTitle);

                certificateBuilder.Replace(
                    "{GRADE}", grade);

                certificateBuilder.Replace(
                    "{DATE}",
                    submissionGermanyDate.ToString(
                        "yyyy-MM-dd", CultureInfo.InvariantCulture));

                certificateBuilder.Replace(
                    "{EXPIRY}",
                    certificateExpiryDate.ToString(
                        "yyyy-MM-dd", CultureInfo.InvariantCulture));

                Console.WriteLine(certificateBuilder.ToString());

                certificateCounter++;
            }
            else
            {
                failedCount++;
            }

            candidateSummaryLine =
                candidateCount + ". " + candidateName
                + " | " + candidateLocation
                + " | " + grade + " " + scoreText + "%";
        }
    }

    dailyCandidateList.AppendLine(candidateSummaryLine);

    string processAnotherCandidate;

    while (true)
    {
        Console.Write("Process another candidate? (Y/N): ");
        processAnotherCandidate =
            (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

        if (processAnotherCandidate == "Y"
            || processAnotherCandidate == "N")
        {
            break;
        }

        Console.WriteLine("Invalid input. Enter Y or N.");
    }

    if (processAnotherCandidate == "N")
    {
        break;
    }
}

StringBuilder endOfDayBuilder = new StringBuilder();

endOfDayBuilder.AppendLine("CANDIDATES TODAY: " + candidateCount);
endOfDayBuilder.Append(dailyCandidateList.ToString());

endOfDayBuilder.AppendLine(
    "Accepted".PadRight(20) + ": " + acceptedCount);

endOfDayBuilder.AppendLine(
    "Rejected".PadRight(20) + ": " + rejectedCount);

endOfDayBuilder.AppendLine(
    "Passed".PadRight(20) + ": " + passedCount);

endOfDayBuilder.AppendLine(
    "Failed".PadRight(20) + ": " + failedCount);

endOfDayBuilder.AppendLine(
    "Invalid submission".PadRight(20) + ": "
    + invalidSubmissionCount);

if (scoredCandidateCount == 0)
{
    endOfDayBuilder.AppendLine("Average score       : N/A");
    endOfDayBuilder.AppendLine("Highest score       : N/A");
}
else
{
    double averageScore = totalScore / scoredCandidateCount;

    endOfDayBuilder.AppendLine(
        "Average score".PadRight(20) + ": "
        + averageScore.ToString(
            "F2", CultureInfo.InvariantCulture)
        + "%");

    endOfDayBuilder.AppendLine(
        "Highest score".PadRight(20) + ": "
        + highestScore.ToString(
            "F2", CultureInfo.InvariantCulture)
        + "%");
}

Console.Write(endOfDayBuilder.ToString());