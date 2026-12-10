using Practice.Models;

var raw = "sean, ben, amara, zoe";
var string1= raw.Split(",");
var people = new List<Person>
{
    
};
foreach(var r in string1)
{
    var name =r.Trim();
    // Console.WriteLine(name.ToUpper());
    people.Add(new Person{Name =name});
}
// foreach(var p in people)
// {
//     Console.WriteLine(p.Name);
// }
 string token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxIiwibmFtZSI6ImJlbiIsInJvbGUiOiJBZG1pbiIsImV4cCI6MTg5MzQ1NjAwMH0.EqZlT140fLxUIvTardSHzSA9WNR4Csvuq8iWm54rCN8";
    string[]parts = token.Split(".");
    byte[] headerBytes = Convert.FromBase64String(parts[0]);
    string headerJson = System.Text.Encoding.UTF8.GetString(headerBytes);
    // Console.WriteLine(headerJson);
     
     string payLoad = parts[1];
    while (payLoad.Length % 4 != 0)
    {
        payLoad=payLoad+"=";
    }
    byte[] payloadBytes = Convert.FromBase64String(payLoad);
    string payloadJson = System.Text.Encoding.UTF8.GetString(payloadBytes);
    // Console.WriteLine(payloadJson);
    DateTimeOffset expiry = DateTimeOffset.FromUnixTimeSeconds(1893456000);
    // Console.WriteLine(expiry);
   
var ages = new Dictionary<string, int>();
ages["ben"] = 30;
ages["ben"] = 31;
ages["amara"] = 25;
Console.WriteLine($"count: {ages.Count}, ben: {ages["ben"]}");
if(ages.TryGetValue("zoe", out int age)){
 Console.WriteLine(age);
}
else
{
    Console.WriteLine("key not found");
}
    abstract class Shape
{
    public abstract double Area();      // no body: "every shape must have one, but I can't say how"
}

class Circle : Shape
{
    public double Radius { get; set; }
    public override double Area() => Math.PI * Radius * Radius;
}

class Square : Shape
{
    public double Side { get; set; }
    public override double Area() =>  Side * Side;
}
public static class IntExtensions
{
    public static bool IsEven(this int i)
    {
        if(i%2 == 0)
        {
            return true;
        }
        return false;
    }
}