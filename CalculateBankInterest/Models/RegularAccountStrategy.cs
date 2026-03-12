using CalculateBankInterest.Interfaces;

namespace CalculateBankInterest.Models;

public class RegularAccountStrategy: IInterestCalculationStrategy
{
    private const double BaseRate = 0.4;
    private const double PenaltyLowBalance = 0.2;
    private const double PenaltyHighBalance = 0.4;
    private const double Threshold = 1000;

    public double CalculateInterest(double balance)
    {
        var interest = balance * BaseRate;

        if (balance < Threshold)
            interest -= balance * PenaltyLowBalance;
        else
            interest -= balance * PenaltyHighBalance;

        return Math.Max(0, interest);
    }
}
