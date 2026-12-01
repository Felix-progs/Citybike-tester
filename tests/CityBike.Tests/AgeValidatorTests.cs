using CityBike.Core;

namespace CityBike.Tests;
public class AgeValidatorTests
{
    private readonly AgeValidator _validator = new();

    [Fact]

    public void IsAdult_Under18_ReturnsFalse()
    {
      
      var todayDate = new DateOnly(2026, 3, 19);
      var birthDate = new DateOnly(2008, 3, 20);
      var result = _validator.IsAdult(birthDate, todayDate);
      Assert.False(result);

    }
    [Fact]
      public void IsAdult_Turned18_ReturnsTrue()
      {
        var todayDate = new DateOnly(2026, 3, 19);
        var birthDate = new DateOnly(2008, 3, 19);
        var result = _validator.IsAdult(birthDate, todayDate);
        Assert.True(result);
      }
       [Fact]
      public void IsAdult_Turned18Yesterday_ReturnsTrue()
      {
        var todayDate = new DateOnly(2026, 3, 19);
        var birthDate = new DateOnly(2008, 3, 18);
        var result = _validator.IsAdult(birthDate, todayDate);
        Assert.True(result);
      }
}


      

          

