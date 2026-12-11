using System.ComponentModel;
using System.Runtime.InteropServices.Marshalling;
using Microsoft.VisualBasic;
using PocketBudget;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Dictionary<Category, double> limits = new Dictionary<Category, double>();
limits.Add(Category.Food, 50.00);
limits.Add(Category.Rent, 213.47);
string menu= """
1 Add income
2 Add expense
3 List all
4 Summary
5 Filter
6 Save
7 Load
8 Demo data
9 Value vs reference demo
0 Quit
""";
string? input = "";
var store = new Store<Transaction>();
do
{
    Console.WriteLine(menu);
     input = Console.ReadLine();
    switch(input){
            case "1": {
                Console.WriteLine("Description");
                string description = (Console.ReadLine()??"").Trim();
                Console.WriteLine($"[{description}]");

                double amount =0;
                Console.WriteLine("give me an amount");
                while(!Helper.TryReadAmount(Console.ReadLine(), out amount))
                {
                    Console.WriteLine("not an amount, try again");
                }

                Console.WriteLine("what category: food,rent , travel, salary, other ");
                string answer = (Console.ReadLine()??"").Trim().ToUpper();
                Category category= answer switch
                {
                    "FOOD"=>Category.Food,
                      "RENT"=>Category.Rent,
                       "TRAVEL"=>Category.Travel,
                        "SALARY"=>Category.Salary,
                        _ =>Category.Other
                };

                try
                {
                    Income inc = new Income(description, amount, category, DateTime.Today);
                    inc.Id = Ids.Next();
                    store.Add(inc);
                    Console.WriteLine($"{inc.Describe()}");
                }
                catch(ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    Console.WriteLine("inc added");
                }
                break;
                }
            case "2" :  {  
                Console.WriteLine("Description");
                string description = (Console.ReadLine()??"").Trim();
                Console.WriteLine($"[{description}]");

                double amount =0;
                Console.WriteLine("give me an amount");
                while(!Helper.TryReadAmount(Console.ReadLine(), out amount))
                {
                    Console.WriteLine("not an amount, try again");
                }

                Console.WriteLine("what category: food,rent , travel, salary, other ");
                string answer = (Console.ReadLine()??"").Trim().ToUpper();
                Category category= answer switch
                {
                    "FOOD"=>Category.Food,
                      "RENT"=>Category.Rent,
                       "TRAVEL"=>Category.Travel,
                        "SALARY"=>Category.Salary,
                        _ =>Category.Other
                };

                try
                {
                    Expense exp = new Expense(description, amount, category, DateTime.Today);
                    exp.Id = Ids.Next();
                    store.Add(exp);
                    Console.WriteLine($"{exp.Describe()}");
                }
                catch(ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    Console.WriteLine("ex added");
                }
                break;
            }
            case "3" :  {
                ReportOptions options = new ReportOptions{ShowLabels=false,Top=1};
                 List<Transaction>items = store.GetAll();
                for(int i = 0; i<Math.Min(options.Top, items.Count);i++)
                {
                    string s = $"{i+1}: {items[i].Description} ({items[i].Category}) {items[i].Amount:F2}";
                    if (options.ShowLabels)
                    {
                        s=s+$" [{Reports.Label(items[i])}]";
                    }
                    Console.WriteLine(s);
                }                        
                break;
                }
            case "4" :  {
                var(income, spent)= Reports.Totals(store.GetAll());
                Console.WriteLine($"Income:{income:F2}, expenses: {spent:F2}, balance:{income-spent:F2}");
            
            foreach(KeyValuePair<Category, double> pair in Reports.ByCategory(store.GetAll()))
                {
                    // Console.WriteLine($"{pair.Key}: {MoneyExtensions.ToMoney(pair.Value)}");
                    Console.WriteLine($"{pair.Key}: {pair.Value.ToMoney()}");
                }

            foreach(var ct in Reports.ByCategoryLinq(store.GetAll()))
            {
                Console.WriteLine($"{ct.Category}: {MoneyExtensions.ToMoney(ct.Total)}");
            }
            var expenses = store.GetAll().Where(t => t is Expense).ToList();
            Console.WriteLine($"Expenses: {expenses.Count()}");
                if (expenses.Count() > 0)
                {
                    Console.WriteLine($"Biggest: {expenses.Max(e=>e.Amount).ToMoney()}, Average: {expenses.Average(e=>e.Amount).ToMoney()}");
                }
                else
                {
                    Console.WriteLine("No expenses yet");
                }
                if (store.Count > 0)
                {
                    var transactions = store.GetAll().ToList();
                    var minDate = transactions.Min(p=>p.Date);
                    var maxDate = transactions.Max(q=>q.Date);
                    int days = (maxDate -minDate).Days;
                    Console.WriteLine(days);
                    int weeks = days /7;
                    int numDays = days %7;
                    Console.WriteLine($"Days covered:{weeks} weeks and {numDays} days");
                }
            int counter=0;
            foreach(Transaction t in store.GetAll())
                {
                    if(t is Expense e && e.Amount > 100)
                    {
                        counter++;
                    }
                }
                Console.WriteLine($"Big expenses: {counter}");

            bool overspent = spent>income;
                if (overspent &&income>0)
                {
                    Console.WriteLine("Warning: you've spent more than you earned!");
                }
                else if (income == 0)
                {
                    Console.WriteLine("No income recorded yet.");
                }
                else
                {
                    Console.WriteLine("You're within budget.");
                }
                
            foreach(KeyValuePair<Category, double> c in Reports.ByCategory(store.GetAll()))
                {
                    double? res = Reports.GetLimit(limits,c.Key);
                    string result = res?.ToString("F2")??"no limit";
                    Console.WriteLine($"{c.Key} spent : {c.Value:F2}, limit: {result}");
                }
            break;
            }
            case "5" : { 
                
                Action<Transaction>print =t=>Console.WriteLine($"{t.Description} ({t.Category}) {t.Amount:F2}");
                List<Transaction> transactions = Reports.Filter(store.GetAll(), e=>e.Category ==Category.Food);
                Console.WriteLine("-- Food --");
                foreach(Transaction t in transactions)
                {   
                    print(t);
                }
                List<Transaction>transactions1= Reports.Filter(store.GetAll(), e=>e.Amount>50);
                Console.WriteLine("-- Over 50 --");
                foreach(Transaction t in transactions1)
                {   
                    print(t);
                }
            break;
            }
            case "6" :
            {
                List<string>contents = new List<string>();
            foreach(Transaction t in store.GetAll())
            {
                string line = Reports.ToLine(t);
                Console.WriteLine(line);
                contents.Add(line);
            }
            await Reports.SaveAsync(contents);
            Console.WriteLine($"Saved {contents.Count} transactions");
            break;
            }
            
            case "7" :  {
                if (File.Exists("budget.txt"))
                {
                    
                    string[]lines = await File.ReadAllLinesAsync("budget.txt");
                    foreach(string s in lines){
                        Console.WriteLine(s);
                        string[]trans = s.Split("|");
                    if (trans[0] == "Income")
                    {
                        Income i = new Income(trans[1], double.Parse(trans[2]), Enum.Parse<Category>(trans[3]), DateTime.Parse(trans[4]));
                        store.Add(i);
                    }
                    else
                    {
                        Expense e = new Expense(trans[1], double.Parse(trans[2]), Enum.Parse<Category>(trans[3]), DateTime.Parse(trans[4]));
                        store.Add(e);
                    }
                        
                    }
                }
                else
                {
                    Console.WriteLine("No saved file found");
                }
                    break;
            }
            case "8" :
            {
                Random rnd = new Random();
                for(int i = 0; i < 10; i++)
                {
                    string description = $"Demo{i}";
                    
                    Expense e = new Expense(description, rnd.Next(1,200), (Category)rnd.Next(1,6), DateTime.Now);
                    store.Add(e);
                }
                Console.WriteLine("Added 10 demo transactions");
                break;
            }
            
            
            case "9" : { Console.WriteLine("Value vs reference demo");
            PointS a = new PointS();
            a.X =7;
            PointS t = a;
            a.X=9;
            Console.WriteLine(t.X);
            PointC c =new PointC();
            c.X =11;
            PointC d =c;
            c.X =12;
            Console.WriteLine(d.X);
            break;
            }
            case "0" :  Console.WriteLine("Quit");break;
            default: Console.WriteLine("unknown");break;
    }

}
while(input!="0");


  
