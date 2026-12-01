using CityBike.Core;

namespace CityBike.Tests;
public class EmailValidatorTests{

private readonly EmailValidator _validator = new();

[Fact]
public void IsValidEmail_ValidEmailadress_ReturnsTrue()
{
   var email = "anna@stad.se";
   var result = _validator.IsValid(email);
   Assert.True(result);
}

[Theory]
[InlineData("anna@.")]
[InlineData("@stad.se")]
[InlineData("")]

public void IsValidEmail_InvalidEmailadress_ReturnsFalse(string ?email)
{
   var result = _validator.IsValid(email);
   Assert.False(result);
}
}       