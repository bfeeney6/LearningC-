

namespace PocketBudget;
public static class Helper{
    public static bool TryReadAmount(string? input , out double amount)
    {
        bool ans = double.TryParse(input, out amount);
        if (ans==false ||amount <= 0)
        {
            return false;
        }
        return true;
    }
    public static void Bump(ref int counter)
    {
        counter++;
    }
}
