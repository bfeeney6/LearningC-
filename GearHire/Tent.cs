namespace GearHire;

public class Tent : GearItem
{
    public double _deposit{get;set{_deposit=2*DailyRate;}} 
     public override string Describe()
    {
        return $"Tent with deposit:{_deposit} [dry before return]";
    }
    public Tent( string name, double dailyRate, int stock)
    {
        Name=name;
        DailyRate = dailyRate;
        Stock=stock;
    }
} 