using System.ComponentModel.DataAnnotations;

public abstract class GearItem
{
    public int Id{get;set;}
    public string Name{get;set;}
    [Range(1,double.MaxValue)]
    public double DailyRate{get;set;}
    public int Stock{get;set;}
    public abstract string Describe();
    public bool isValidLine(FileStream file)
    {
        foreach(string[] line in file.Read("gear.csv").split(","))
        {
            string type = line[0];
            string name = line[1];
            try
            {
                double.TryParse(line[2], out double dailyRate);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
              try
            {
                int.TryParse(line[3], out int stock);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            return true;
        }
       
    }
}