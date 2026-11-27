namespace Session9.Tests;

/// <summary>
/// Q12: the calculator is created once in the constructor and stored in a readonly field.
/// Every test follows Arrange - Act - Assert.
/// </summary>
public class FineCalculatorTests
{
    private readonly FineCalculator _calculator;

    public FineCalculatorTests()
    {
        _calculator = new FineCalculator();
    }

    [Fact]
    public void Add_ShouldReturnCorrectSum()
    {
        // Arrange
        const int a = 10;
        const int b = 5;

        // Act
        var result = _calculator.Add(a, b);

        // Assert
        Assert.Equal(15, result);
    }

    [Fact]
    public void Add_ShouldReturnNotEqual()
    {
        // Arrange
        const int a = 10;
        const int b = 5;

        // Act
        var result = _calculator.Add(a, b);

        // Assert
        Assert.NotEqual(16, result);
    }

    [Fact]
    public void Subtract_ShouldReturnCorrectDifference()
    {
        // Arrange
        const int a = 10;
        const int b = 3;

        // Act
        var result = _calculator.Subtract(a, b);

        // Assert
        Assert.Equal(7, result);
    }

    [Theory]
    [InlineData(4, 3, 12)]
    [InlineData(-5, 2, -10)] // negative-number case
    [InlineData(7, 0, 0)]
    public void Multiply_ShouldReturnCorrectResult(int a, int b, int expected)
    {
        // Arrange - the values come from InlineData

        // Act
        var result = _calculator.Multiply(a, b);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(4, 3, 13)]
    [InlineData(-5, 2, 11)]
    [InlineData(6, 7, 41)]
    public void Multiply_ShouldReturnNotEqual(int a, int b, int wrongValue)
    {
        // Arrange - the values come from InlineData

        // Act
        var result = _calculator.Multiply(a, b);

        // Assert
        Assert.NotEqual(wrongValue, result);
    }

    [Fact]
    public void Divide_ByZero_ShouldThrowException()
    {
        // Arrange
        const int a = 10;
        const int b = 0;

        // Act
        var act = () => { _calculator.Divide(a, b); };

        // Assert
        Assert.Throws<DivideByZeroException>(act);
    }
}
