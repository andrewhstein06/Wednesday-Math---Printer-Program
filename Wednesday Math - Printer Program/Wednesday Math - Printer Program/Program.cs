//Andrew Stein
//12/13/2023
//The purpose of this program is to determine the best printer to buy.

using System.Globalization;

double dblCost1 = 150.0D;
int intNumberOfMonths = 36;
int intMonthlyDutyCycle1 = 1000;
double dblCost2 = 200.0D;
int intMonthlyDutyCycle2 = 1500;

double dblCostPerPage1 = dblCost1 / ((double)intMonthlyDutyCycle1*intNumberOfMonths);
double dblCostPerPage2 = dblCost2 / ((double)intMonthlyDutyCycle2 * intNumberOfMonths);


if (dblCostPerPage1 < dblCostPerPage2)
{
    Console.WriteLine("Printer 1 will be more cost effective with a cost of: " + dblCostPerPage1.ToString("C4") + " per page");
}
else if (dblCostPerPage2 < dblCostPerPage1)
{
    Console.WriteLine("Printer 2 will be more cost effective with a cost of: " + dblCostPerPage2.ToString("C4") + " per page");
}
else
{
    Console.WriteLine("Your printers have the same cost effectivness");
}

