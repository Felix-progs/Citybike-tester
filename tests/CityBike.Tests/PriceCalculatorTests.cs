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
    
}
