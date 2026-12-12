namespace CashTrack.Tests;

public class SmokeTests
{
    [Fact] //fact marks a test method like Junits @Test
    public void ArithmeticWorks()
    {
        decimal price = 10.10m; //double has tiny rounding errors so decimal more reliable; m necessary for avoiding compile error
        decimal tax = 0.20m;

        Assert.Equal(10.30m, price + tax);
    }
}
