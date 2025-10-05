using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalaryVsTaxes
{
    public class SalaryCalculator
    {
       public double Salary;          //This is the total salary before any taxes or deductions.
       public double TaxRate;         // This is the percentage of tax to be deducted (for example, 20 for 20%).

        public double CalculationData()               // Method to calculate net salary
        {
             return Salary * (1 - TaxRate /100);      //Multiplies the gross salary by that remaining portion to get the net salary
        }

    }
}

//the 1 represents 100% of your salary — your whole (or full) amount before any tax is taken away.


