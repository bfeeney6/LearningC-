namespace PocketBudget;

public static class Ids
{
    private static int _counter;
    public static int Next()
    {
        _counter++;
        return _counter;
    }
}
