using CityBike.Core;
using Xunit;
 
namespace CityBike.Tests;
 
public class PriceCalculatorTests
{
    private readonly PriceCalculator _calculator = new();
 
    [Fact]
    public void Calculate_18Minutes_Returns55()
    {
        decimal price = _calculator.Calculate(18 * 60);
 
        Assert.Equal(55m, price);
    }


    [Fact]

    public void Calculate_0Seconds_ReturnsUnlockFee10()
    {
    const int Trip = 0;


    var result = _calculator.Calculate(Trip);
    
   
    //Assert.NotEqual(PriceCalculator.UnlockFee, result);
    Assert.Equal(PriceCalculator.UnlockFee, result);

    }
    [Fact]
    
    public void Calculate_100Minutes_ReturnsMaxPrice250()
    {
        const int Trip = 6000;

        var result = _calculator.Calculate(Trip);

        Assert.Equal(PriceCalculator.MaxPrice, result);

        
    }

    [Fact]
    public void Calculate_61Seconds_Returns15()
    {
        const int Trip = 61;
        var result = _calculator.Calculate(Trip);
        Assert.Equal(15m, result);
    }

    [Fact]

    public void Calculate_NegativeSeconds_ThrowsArgumentOutOfRangeException()
    {
        
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.Calculate(-1));
    

    }


    [Theory]
    [InlineData(-0, 10.0)]
    [InlineData(+0, 10.0)]
    [InlineData(1, 12.5)]
    [InlineData(59, 12.5)]
    [InlineData(60, 12.5)]
    [InlineData(61, 15.0)]
    [InlineData(120, 15.0)]
    [InlineData(121, 17.5)]
    [InlineData(5760, 250.0)]
    [InlineData(5761, 250.0)]
    public void Calculate_BoundaryValues_ReturnsExpectedPrice(int seconds, double expectedPrice)
    {
        decimal price = _calculator.Calculate(seconds);
 
        Assert.Equal((decimal)expectedPrice, price);
    }

    [Fact]
    
    public void Calculate_MaxIntSeconds_ReturnsMaxPrice250()
    {
        int seconds = int.MaxValue;
        var price = _calculator.Calculate(seconds);
        Assert.Equal(250m, price);  

        
    }



    
}

