using System;

// Class for calculating average and grade
public class GradeCalculator
{
    // Function to calculate average marks
    public double CalculateAverage(double maths, double physics,
                                   double chemistry, double computerScience)
    {
        double average;
        average = (maths + physics + chemistry + computerScience) / 4;
        return average;
    }

    // Function to calculate grade
    public char CalculateGrade(double average)
    {
        if (average >= 80)
        {
            return 'A';
        }
        else if (average >= 70)
        {
            return 'B';
        }
        else if (average >= 60)
        {
            return 'C';
        }
        else if (average >= 50)
        {
            return 'D';
        }
        else
        {
            return 'F';
        }
    }
}

public class Program
{
    public static void Main()
    {
        // Declare variables
        double maths, physics, chemistry, computerScience;
        double average;
        char grade;

        // Create an object of GradeCalculator class
        GradeCalculator student = new GradeCalculator();

        try
        {
            // Ask the user to enter marks
            Console.Write("Enter Maths marks: ");
            maths = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Physics marks: ");
            physics = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Chemistry marks: ");
            chemistry = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Computer Science marks: ");
            computerScience = Convert.ToDouble(Console.ReadLine());

            // Check if marks are valid
            if (!(maths >= 0 && maths <= 100 &&
                  physics >= 0 && physics <= 100 &&
                  chemistry >= 0 && chemistry <= 100 &&
                  computerScience >= 0 && computerScience <= 100))
            {
                throw new Exception("Marks must be between 0 and 100.");
            }

            // Calculate average marks
            average = student.CalculateAverage(maths, physics,
                                               chemistry, computerScience);

            // Calculate grade
            grade = student.CalculateGrade(average);

            // Display results
            Console.WriteLine("\nGrade Calculator Results");
            Console.WriteLine("Average marks: " + average.ToString("F2"));
            Console.WriteLine("Grade: " + grade);

            // Display remarks based on grade
            switch (grade)
            {
                case 'A':
                    Console.WriteLine("Excellent! Your grade is A");
                    break;

                case 'B':
                    Console.WriteLine("Good! Your grade is B");
                    break;

                case 'C':
                    Console.WriteLine("Satisfactory. Your grade is C");
                    break;

                case 'D':
                    Console.WriteLine("Pass. Your grade is D");
                    break;

                case 'F':
                    Console.WriteLine("Fail. Your grade is F");
                    break;
            }
        }

        // Handle invalid inputs
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
