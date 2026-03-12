using CalculateBankInterest.Interfaces;
using CalculateBankInterest.Models;

namespace CalculateBankInterest;

public class Application: IApplication
{
    public void Run()
    {
        var account = new Account
        {
            Type = new RegularAccountStrategy(), 
            Balance = 700
        };

        account.CalculateInterest();

        Console.WriteLine(account.Interest);
    }
}
