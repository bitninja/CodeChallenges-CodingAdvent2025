using CodingAdvent2025;
using Microsoft.Extensions.Logging.Abstractions;

namespace TestProject1;

public class Day01UnitTest
{
    private Day01 CreateDay() => new(NullLogger.Instance);
    
    private readonly List<string> _testInput =
    [
    "L68",
    "L30",
    "R48",
    "L5",
    "R60",
    "L55",
    "L1",
    "L99",
    "R14",
    "L82"
    ];
    
    private readonly List<string> _largeTestInput =
    [
        "L168",
        "L30",
        "R48",
        "L105",
        "R760",
        "L55",
        "L501",
        "L99",
        "R314",
        "L182"
    ];
    
    [Fact]
    public void TestZeroCount()
    {
        var day01 = CreateDay();

        Assert.Equal(3, day01.GetZeroCount(_testInput));
    }

    [Fact]
    public void TestZeroCrossingCountInstructions()
    {
        var day01 = CreateDay();

        Assert.Equal(6, day01.GetZeroCrossingCount(_testInput));
    }
    
    [Fact]
    public void TestZeroCrossingCountInstructionsLarge()
    {
        var day01 = CreateDay();

        Assert.Equal(24, day01.GetZeroCrossingCount(_largeTestInput));
    }
}