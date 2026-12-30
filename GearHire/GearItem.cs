using System.ComponentModel.DataAnnotations;
namespace GearHire;
public abstract class GearItem
{
    public int Id{get;set;}
    public string Name{get;set;}
    [Range(1,double.MaxValue)]
    public double DailyRate{get;set;}
    public int Stock{get;set;}
    public abstract string Describe();
    public static bool isValidLine(string line)
    {
        
        string[] elements= line.Split(",");
        string type = elements[0];
        string name ="";
        double dailyRate=0;
        int stock =0;
        if(!string.Equals(type, "bike", StringComparison.OrdinalIgnoreCase)||!string.Equals(type, "tent", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }
        name = elements[1];
        try
        {
            double.TryParse(elements[2], out dailyRate);
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
            return false;
        }
        try
        {
            int.TryParse(elements[3], out  stock);
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
            return false;
        }
        if(string.Equals(type, "bike", StringComparison.OrdinalIgnoreCase))
        {
            Bike b = new Bike(name, dailyRate, stock);
            Helper.gear.Add(b);
        }
        else
        {
             Tent t = new Tent(name, dailyRate, stock);
             Helper.gear.Add(t);
        }
         return true;
    }
}