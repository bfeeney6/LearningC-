
namespace PocketBudget;
public abstract class Transaction:ISummary
{
    public int Id{get;set;}
    public string Description{get;set;}
    private double _amount;
      public double Amount
    {
        get{return _amount;}
        set{
            if(value<=0){
                throw new ArgumentException("amount must be greater than 0");
        }
        _amount =value;
        }
        
    }
    public Category Category{get;set;}
    public DateTime Date{get;set;}
  
    public Transaction(string description, double amount, Category category, DateTime date)
    {
        Description = description;
        Amount = amount;
        Category = category;
        Date = date;
    }

    public abstract double SignedAmount();
    public virtual string Describe()
    {
         string s = $"{Description}({Category}): {Amount:F2}";
        return s;
    }
    public string Summarise()
    {
       return Describe();
    }
    
}