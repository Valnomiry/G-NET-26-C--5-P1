namespace Assignment5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Instructions:
            //1. Write clean, readable code with meaningful variable and method names.
            //2.Test your code with different inputs before submitting.

            #region Enums



            #region Q1

            ////Day of the Week


            ////Asks the user to enter a day number (0–6).
            //Console.WriteLine("enter day Number(1-7):");
            //int dayNumber = int.Parse(Console.ReadLine())-1;
            ////Converts it to the enum and prints the day name.
            //var day = (DayOfWeek)dayNumber;
            //Console.WriteLine( $"Day: {day.ToString()}");

            ////Uses a switch statement to print whether it's a "Workday" or a "Weekend".
            //switch(day)
            //{
            //    case DayOfWeek.friday:
            //    case DayOfWeek.saturday:
            //        Console.WriteLine("It's the Weekend");
            //        break;
            //    default:
            //        Console.WriteLine("It's a Workday");
            //        break;
            //}


            #endregion





            #endregion


            #region Arrays

            #region Q1 Array Statistics


            //Console.WriteLine("Enter the size of the array :");
            //int size = int.Parse(Console.ReadLine());
            //int[] numbers = new int[size];

            ////Read the elements from the user.
            //for (int i = 0; i < size; i++)
            //{
            //    Console.WriteLine($"Enter element {i + 1}:");
            //    numbers[i] = int.Parse(Console.ReadLine());
            //}

            ////Calculate sum, average, max, min
            //Console.WriteLine("Calculating statistics...");
            //int sum = 0, average = 0, max = 0, min = 0;

            ////sum use loop
            //for (int i = 0; i < size; i++)
            //{
            //    sum += numbers[i];
            //}

            ////average
            //average = sum / size;

            ////max and min use loop
            //min = numbers[0];
            //for (int i = 0; i < size; i++)
            //{
            //    if (numbers[i] > max)
            //    {
            //        max = numbers[i];
            //    }
            //    if (numbers[i] < min)
            //    {
            //        min = numbers[i];
            //    }
            //}
            ////Print results
            //Console.WriteLine($"Sum: {sum}");
            //Console.WriteLine($"Average: {average}");
            //Console.WriteLine($"Max: {max}");
            //Console.WriteLine($"Min: {min}");

            ////print array in reverse order
            //Console.WriteLine("Array in reverse order:");
            //Console.WriteLine("-------------------------");
            //string arrayInReverse = "";
            //for (int i = size - 1; i >= 0; i--)
            //{
            //    arrayInReverse += $" {numbers[i]},";
            //}
            //arrayInReverse = arrayInReverse.TrimEnd(','); // Remove the trailing comma
            //Console.WriteLine(arrayInReverse);

            #endregion


            #region Q2 Student Grades Matrix


            //Console.WriteLine("Enter grades for 3 students, each with 4 subjects:");
            //int[,] grades = new int[3, 4];
            //int totalSum = 0;
            //int totalCount = 0;
            ////Read grades from the user into a [3, 4] array.
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"Student {i + 1}:");
            //    for (int j = 0; j < 4; j++)
            //    {
            //        Console.WriteLine($"Enter grade for subject {j + 1}:");
            //        grades[i, j] = int.Parse(Console.ReadLine());
            //        totalSum += grades[i, j];
            //        totalCount++;
            //    }
            //}

            ////Prints student average.
            //for (int i = 0; i < 3; i++)
            //{
            //    int studentSum = 0;
            //    for (int j = 0; j < 4; j++)
            //    {
            //        studentSum += grades[i, j];
            //    }
            //    double studentAverage = (double)studentSum / 4;
            //    Console.WriteLine($"Average grade for Student {i + 1}: {studentAverage:F2}");
            //}

            ////Prints the overall class average.
            //double classAverage = (double)totalSum / totalCount;
            //Console.WriteLine($"Overall class average: {classAverage:F2}");

            #endregion

            #endregion

            #region Functions 

            #region Q1 Basic Calculator Functions
            //Write four static methods: Add, Subtract, Multiply, Divide.
            //Each takes two double parameters and returns a double result.
            //In Main, ask the user for two numbers and an operation(+, -, *, /), then call the appropriate method and display the result.
            //Handle division by zero gracefully.
            //Console.WriteLine("Enter first number:");
            //double num1 = double.Parse(Console.ReadLine());
            //Console.WriteLine("Enter second number:");
            //double num2 = double.Parse(Console.ReadLine());
            //Console.WriteLine("Enter operation (+, -, *, /):");
            //char operation = Console.ReadLine()[0];

            //string validOperations = "+-*/";
            //if (!validOperations.Contains(operation))
            //{
            //    Console.WriteLine("Invalid operation. Please enter one of +, -, *, /.");
            //    return;
            //}

            //double result = 0;
            //switch (operation)
            //{
            //    case '+':
            //        result = Add(num1, num2);
            //        break;
            //    case '-':
            //        result = Subtract(num1, num2);
            //        break;
            //    case '*':
            //        result = Multiply(num1, num2);
            //        break;
            //    case '/':
            //        result = Divide(num1, num2);
            //        break;
            //}

            //Console.WriteLine($"Result:{num1} {operation} {num2} = {result}");

            #endregion

            #region Q2  Circle Calculator with out
 

            //Console.WriteLine("Enter the radius of the circle:");
            //double radius = double.Parse(Console.ReadLine());

            //Console.WriteLine($"Calculating area and circumference for a circle with radius {radius}...");

            //double area, circumference;
            //CalculateCircle(radius, out area, out circumference);
            //Console.WriteLine($"For a circle with radius {radius}:");
            //Console.WriteLine($"Area = {area}");
            //Console.WriteLine($"Circumference = {circumference}");


            #endregion
            #endregion
        }

        #region Functions Q1 Basic Calculator Functions

        static double Add(double a, double b)
        {
            return a + b;
        }

        static double Subtract(double a, double b)
        {
            return a - b;
        }

        static double Multiply(double a, double b)
        {
            return a * b;
        }

        static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
                return double.NaN; // Return Not-a-Number to indicate an error
            }
            return a / b;
        }
        #endregion

        #region Functions Q2  Circle Calculator with out

        static void CalculateCircle(double radius, out double area, out double circumference)
        {
            area = Math.PI * radius * radius;
            circumference = 2 * Math.PI * radius;
        }
        #endregion
    }
}
