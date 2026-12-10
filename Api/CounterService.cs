using Microsoft.VisualBasic;

public class CounterService
{
    private int counter=0;
    public int Next()
    {
        counter=counter+1;
        return counter;
    }
}