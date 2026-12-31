using System.ComponentModel.DataAnnotations;
namespace GearHire;
public abstract class GearItem
{
    public int Id{get;set;}
    public string Name{get;set;}
    [Range(1,double.MaxValue)]
    private double _dailyRate;
    public double DailyRate{
        get{return _dailyRate;}
        set{
        if(value<0){
        throw new ArgumentException("must be greater than 0");
        }
        _dailyRate = value;
        }}
    public int Stock{get;set;}
    public abstract string Describe();
    public static bool isValidLine(string line)
    {
        
        string[] elements= line.Split(",");
        string type = elements[0];
        string name ="";
        double dailyRate=0;
        int stock =0;
        if(!string.Equals(type, "bike", StringComparison.OrdinalIgnoreCase)&&!string.Equals(type, "tent", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }
        name = elements[1];
        if(!Double.TryParse(elements[2], out dailyRate))
        {
            return false;
        }
        if (!int.TryParse(elements[3], out stock))
        {
            return false;
        }
        if(string.Equals(type, "bike", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                Bike b = new Bike(name, dailyRate, stock);
                Helper.gear.Add(b);
            }
            catch(Exception ex)
            {
                Console.WriteLine("didnt work to add bike");
                return false;
            }

        }
        else
        {
            try
            {
             Tent t = new Tent(name, dailyRate, stock);
             Helper.gear.Add(t);  
            }
            catch(Exception ex)
            {
                Console.WriteLine("didnt work to add tent");
                return false;
            }
            
        }
         return true;
    }
}