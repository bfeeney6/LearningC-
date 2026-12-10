namespace PocketBudget;
public static class MoneyExtensions{
    
    public static string ToMoney(this double value)
    {
        string s = $"£{value:F2}";
        return s;
    }
    [Obsolete("Use ToMoney instead")]
    public static string OldMoney(this double value)
    {
        return $"£ + {value}";
    }
}

