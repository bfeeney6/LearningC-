namespace PocketBudget;

public class Expense:Transaction
{
    public Expense(string description, double amount, Category category, DateTime date): base(description, amount, category, date)
    {
        
    }
    public override double SignedAmount()
    {
        return -Amount;
    }
    public override string Describe()
    {
        string s = $"{Description}({Category}): -{Amount:F2}";
        return s;
    }
}