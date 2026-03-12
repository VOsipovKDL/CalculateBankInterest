using CalculateBankInterest.Interfaces;

namespace CalculateBankInterest.Models;

public class Account: IAccount
{
    public IInterestCalculationStrategy Type { get; set; }

    public double Balance { get; set; }

    public double Interest { get; set; }

    public void CalculateInterest()
    {
        Interest = Type.CalculateInterest(Balance);
    }
}
