namespace Api.Tests;

public class UnitTest1
{
    public int Add(int a , int b)
    {
        return a+b;
    }
    [Fact]
    public void Add_TwoNumbers_ReturnsSum()
    {
        int result = Add(2,3);
        Assert.Equal(5, result);

    }
     [Fact]
    public void Next_FirstCall_ReturnsOne()
    {
        var counter = new CounterService();

        int result = counter.Next();

        Assert.Equal(1, result);
    }
    [Fact]
    public void Next_CalledTwice_ReturnsTwo()
    {
        //Arrange
        var counter = new CounterService();
        counter.Next();
        //act
        var result = counter.Next();
        //assert
        Assert.Equal(2, result);

    }
}
