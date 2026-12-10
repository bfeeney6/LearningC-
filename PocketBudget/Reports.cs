

namespace PocketBudget;
public static class Reports
{
    public static (double income , double spent) Totals(List<Transaction> items)
    {
        double income = items.Where(i=>i is Income).Sum(i=>i.Amount);
        double spent = items.Where(i=>i is Expense).Sum(i=>i.Amount);
        return (income, spent);
    }
    public static Dictionary<Category, double> ByCategory(List<Transaction> items)
    {
        var totals = new Dictionary<Category, double>();
        foreach(var i in items)
        {
            if (totals.ContainsKey(i.Category))
            {
            totals[i.Category]+=i.Amount;
            }
            else
            {
                totals[i.Category]=i.Amount;
            }
            
        }
        return totals;
}
    public static List<CategoryTotal> ByCategoryLinq(List<Transaction> items)
    {
        return items.GroupBy(i=>i.Category).Select(l=>new CategoryTotal(l.Key,l.Sum(t=>t.Amount) )).OrderByDescending(t=>t.Total).ToList();
    }

    public static string Label(Transaction t)
    {
        string result = t switch
        {
            Expense x when x.Amount>100 =>"Big spend",
            Expense  => "Spend",
            Income  => "Money in",
            _ =>"Unknown"
        };
        return result;
    }
    public static List<Transaction> Filter(List<Transaction>items, Func<Transaction, bool> rule)
    {
        List<Transaction> results = new List<Transaction>();
        foreach(Transaction t in items)
        {
            if (rule(t))
            {
                results.Add(t);
            }
        }
        return results;
    }
    public static double? GetLimit (Dictionary<Category, double> limits, Category category)
    {
        if (limits.ContainsKey(category))
        {
           return limits[category]; 
        }
        return null;
    }
    public static string ToLine(Transaction t)
    {
        string type = "Expense" ;
        if (t is Income)
        { 
            type ="Income";
        }
        return string.Join("|", type, t.Description, t.Amount.ToString("F2"), t.Category, t.Date.ToString("yyyy-MM-dd"));
    }
    public static async Task SaveAsync(List<string> contents)
    {
        await File.WriteAllLinesAsync("budget.txt", contents);
    }
   
}



