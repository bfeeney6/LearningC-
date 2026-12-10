
namespace PocketBudget;
public class Income : Transaction
{
    public Income(string description, double amount, Category category, DateTime date):base(description, amount, category, date){

    }
    public override double SignedAmount()
    {
        return Amount;
    }
}
