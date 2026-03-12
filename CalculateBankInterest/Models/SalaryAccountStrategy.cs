using CalculateBankInterest.Interfaces;

namespace CalculateBankInterest.Models;

public class SalaryAccountStrategy: IInterestCalculationStrategy
{
    private const double Rate = 0.5;

    public double CalculateInterest(double balance)
    {
        return balance * Rate;
    }
}
