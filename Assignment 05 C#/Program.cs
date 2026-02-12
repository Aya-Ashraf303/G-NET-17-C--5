using Assignment_05_C_.Enums;

namespace Assignment_05_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Enums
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


            #region Question 2
            int[] numbers;
            bool isParsed;
            bool isNumber;
            int number;
            int size;
            int sum = 0;
            double average = 0;
            int max = 0;
            int min = 0;
            Console.Write("Enter Array size : ");
            isParsed = int.TryParse(Console.ReadLine(), out size);
            if (isParsed)
            {
                numbers = new int[size];

                for (int i = 0; i < size; i++)
                {
                    Console.Write($"Enter Number[{i}] : ");
                    isNumber = int.TryParse(Console.ReadLine(), out number);
                    if (isNumber)
                    {

                        numbers[i] = number;
                    }
                    else
                    {
                        Console.WriteLine("Invalid Number");
                        i--;
                    }
                }
                max = numbers[0];
                min = numbers[0];
                for (int i = 0; i < numbers.Length; i++)
                {

                    sum += numbers[i];
                    average = (double)sum / size;
                    if (numbers[i] > max) max = numbers[i];
                    if (numbers[i] < min) min = numbers[i];
                }

                Console.WriteLine($"Sum = {sum}");
                Console.WriteLine($"average = {average}");
                Console.WriteLine($"Maximum Value is = {max}");
                Console.WriteLine($"Minumn Value is = {min}");
                Console.WriteLine("Reversed Array : ");
                for (int x = numbers.Length - 1; x >= 0; x--)
                {
                    Console.Write($"{numbers[x]} ");
                }

            }
            else { Console.WriteLine("Invalid size"); }

            #endregion


            #region Question 3

            int mark;
            bool isMark;
            double studentAverage;
            int sumOfAllStudents = 0;
            double classAvg = 0;
            int[,] marks = new int[3, 4];
            for (int row = 0; row < marks.GetLength(0); row++)
            {
                int studentSum = 0;
                for (int col = 0; col < marks.GetLength(1); col++)
                {
                    Console.Write($"\nEnter student {row + 1} Grades for subject {col + 1} :");
                    isMark = int.TryParse(Console.ReadLine(), out mark);
                    if (isMark)
                    {
                        marks[row, col] = mark;
                    }
                    else
                    {
                        Console.WriteLine("Invalid Mark");
                        col--;
                    }
                    studentSum += marks[row, col];

                }
                studentAverage = (double)studentSum / marks.GetLength(1);
                Console.WriteLine($"Student{row} has Average Grade = {studentAverage}");

            }
            foreach (var item in marks)
            {
                sumOfAllStudents += item;
                classAvg = (double)sumOfAllStudents / (marks.GetLength(0) * marks.GetLength(1));
            }
            Console.WriteLine($"The Overall Class Average is {classAvg}");

            #endregion

            #region Question 4
            bool isParsed;
            bool num2;
            double number1;
            double number2;
            do
            {
                Console.Write("Enter Number1 :");
                isParsed = double.TryParse(Console.ReadLine(), out number1);
                //Console.Write("Enter Number2 :");
                //num2 = double.TryParse(Console.ReadLine(), out  number2);

                //double result = Add(number1, number2);
                //Console.WriteLine($"Result = {result}");
            }
            while (!isParsed);

            do
            {

                Console.Write("Enter Number2 :");
                num2 = double.TryParse(Console.ReadLine(), out number2);

            }
            while (!isParsed);


            Console.WriteLine("Choose Operation : 1-Addition (+) , 2-Subtraction(-) , 3-Multiplication(*) , 4-Division (/)");
            string operation = Console.ReadLine();

            if (operation == "+")
            {
                double addition = Add(number1, number2);
                Console.WriteLine($"addition = {addition}");
            }
            else if (operation == "-")
            {
                double subtraction = Subtract(number1, number2);
                Console.WriteLine($"subtraction = {subtraction}");
            }
            else if (operation == "*")
            {
                double multiplication = Multiply(number1, number2);
                Console.WriteLine($"multiplication = {multiplication}");
            }
            else
            {
                try
                {
                    double division = Divide(number1, number2);
                    Console.WriteLine($"division = {division}");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine(ex.Message);

                }

                #endregion


            }
            //Methods
            #region Question 4
            static double Add(double number1, double number2)
            {
                return number1 + number2;
            }

            static double Subtract(double number1, double number2)
            {
                return number1 - number2;
            }

            static double Multiply(double number1, double number2)
            {
                return number1 * number2;
            }

            static double Divide(double number1, double number2)
            {
                return number1 / number2;
            }
            #endregion
        }
    }
}
