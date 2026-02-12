using Assignment_05_C_.Enums;

namespace Assignment_05_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            bool isParsed;
            WeekDays day;
            do
            {
                Console.Write("Enter a day Number (1-7) : ");
                isParsed = Enum.TryParse(Console.ReadLine(), out day);
            }
            while (!isParsed || !Enum.IsDefined(day));

            Console.WriteLine($"Day : {day}");

            switch (day)
            {
                case WeekDays.Saturday:
                case WeekDays.Friday:
                    Console.Write("It is the Weekend");
                    break;
                default:
                    Console.Write("It is a Workday");
                    break;

            }
            #endregion




        }
    }
}
