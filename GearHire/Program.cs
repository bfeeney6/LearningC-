using System.Collections;
using System.Globalization;
using GearHire;

int number =1;
bool wasInt = true;
while( number!=0)
{
    Console.WriteLine("What number do u want");
    string? numb = Console.ReadLine();
    try{
    
    int.TryParse(numb, out number);
    wasInt=true;
    }
    catch(Exception ex)
    {
        Console.WriteLine("not an int");
        wasInt =false;
    }
    if(wasInt)
    {
        switch (number){
            case 1:
            CsvGearSource csv = new CsvGearSource();
            await csv.ReturnAllGear();
            foreach(GearItem g in Helper.gear)
                {
                    g.Describe();
                }
                break;
        }
    }
}
