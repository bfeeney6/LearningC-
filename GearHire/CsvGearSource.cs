namespace GearHire;
public class CsvGearSource : IGearSource
{
   
    public async Task ReturnAllGear()
    {
        string[]lines ={};
        try
        {
            lines = File.ReadAllLines("gear.csv");
        }
        catch(FileNotFoundException e)
        {
            Console.WriteLine("File missing");
        }
        int valid=0;
        int skipped =0;
        foreach(string line in lines)
    {
        bool isValid =GearItem.isValidLine(line);
        if(isValid){valid++;}
        else{skipped++;}
    }
        Console.WriteLine($"{valid} valid lines and {skipped} skipped lines");
        return;
    }
     public string stringToMoney(double money)
    {
        return $"{money}";
    }
}