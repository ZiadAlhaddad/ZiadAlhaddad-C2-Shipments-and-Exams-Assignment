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