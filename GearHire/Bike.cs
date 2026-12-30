namespace GearHire;
public class Bike : GearItem
{
    public double _deposit{get;set{_deposit = DailyRate;}}
    public override string Describe()
    {
        return $"This is the bike and the deposit is {_deposit}";
    }
    public Bike( string name, double dailyRate, int stock)
    {
        Name=name;
        DailyRate = dailyRate;
        Stock=stock;
    }
}