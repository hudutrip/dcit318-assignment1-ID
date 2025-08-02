using System;

class GradeCalculator
{
    static void Main(string[] args)
    {
        Console.WriteLine("Grade Calculator");
        Console.Write("Enter a numerical grade (0-100): ");
        
        if (double.TryParse(Console.ReadLine(), out double grade))
        {
            if (grade >= 0 && grade <= 100)
            {
                char letterGrade;
                
                if (grade >= 90)
                    letterGrade = 'A';
                else if (grade >= 80)
                    letterGrade = 'B';
                else if (grade >= 70)
                    letterGrade = 'C';
                else if (grade >= 60)
                    letterGrade = 'D';
                else
                    letterGrade = 'F';
                
                Console.WriteLine($"Letter Grade: {letterGrade}");
            }
            else
            {
                Console.WriteLine("Error: Grade must be between 0 and 100.");
            }
        }
        else
        {
            Console.WriteLine("Error: Please enter a valid number.");
        }
        
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}