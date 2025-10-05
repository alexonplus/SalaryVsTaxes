namespace SalaryVsTaxes
{
    internal class Program
    {
        static void Main(string[] args)
        {


            SalaryCalculator salaryCalculator = new SalaryCalculator();

            Console.WriteLine("Write your salary");
            salaryCalculator.Salary  = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Write your tax rate");

            salaryCalculator.TaxRate = Convert.ToDouble(Console.ReadLine());

            double MoneyAfterTax = salaryCalculator.CalculationData();

            Console.WriteLine($"Your salary after tax is {MoneyAfterTax}");
        }
    }
}


//📋 Instruktion:
//Skapa en Console Application.
//Skapa en klass SalaryCalculator med publika variabler eller properties för:
//Bruttolön
//Skattesats(t.ex. 30%)

//Skapa en metod CalculateNetSalary() som returnerar nettolönen (lön efter skatt).
//I Program.cs:
//Be användaren mata in bruttolön och skattesats via Console.ReadLine()
//Skapa ett objekt av klassen och skriv ut nettolönen med Console.WriteLine()
