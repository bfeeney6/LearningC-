using System.Security.Cryptography.X509Certificates;
using Practice.Models;
List<Loan>loans = new List<Loan>{new Loan("ana","Dune", 10),new Loan("raj","Emma", 20),new Loan("ana","Ulysses", 35), new Loan("cal","Beloved", 15),new Loan("raj","Ivanhoe", 40),new Loan ("cal","Matilda", 3)}; 

 static double Fine(Loan loan)
{
    int temp=loan.DaysOut;
    return temp switch{
        <0=>throw new ArgumentException(),
        <=14=>0,
        <=30=>0.5*(temp-14),
        >30=>20,
    };
    
}
List<Loan>result = loans.Where(l=>l.DaysOut>14).OrderByDescending(l=>l.DaysOut).ToList();
Dictionary<string,double>dict = new Dictionary<string, double>();
foreach(Loan r in loans)
{
    double fine = Fine(r);
    if (!dict.ContainsKey(r.Member))
    {
        dict[r.Member]=fine;
    }
    else
    {
        dict[r.Member]+=fine;
    }
}
foreach(Loan r in result)
{
        double fine = Fine(r);
        Console.WriteLine($"{r.BookTitle} ({r.Member}) {r.DaysOut} days: {fine:F2}");
}
foreach( string w in dict.Keys)
{
    Console.WriteLine($"{w}: {dict[w]:F2}");
}
Console.WriteLine("Provide a member");
string? member = Console.ReadLine();
if (dict.ContainsKey(member))
{
    Console.WriteLine($"{member}: {dict[member]:F2}");
}
else
{
    Console.WriteLine($"No fines for {member}");
}
Loan l = new Loan("sean", "feeney", -1);
loans.Add(l);
try
{
    Console.WriteLine(Fine(l));
}
catch(Exception e)
{
    Console.WriteLine(e.Message);
}
// if(){
//     Console.WriteLine($"No fines for {member}");
// }

public record Loan (string Member, string BookTitle, int DaysOut);
