using CodingAdvent2025;
using Microsoft.Extensions.Logging.Abstractions;

namespace TestProject1;

public class Day03UnitTest
{
    private static readonly string TestSmallInput = "987654321111111\n811111111111119\n234234234234278\n818181911112111";
    
    private Day03 CreateDay() => new (NullLogger.Instance);

    [Fact]
    public void TestGetOptimalJoltageSum()
    {
        Assert.Equal(357, CreateDay().GetOptimalJoltageSum(TestSmallInput.Split('\n').ToList()));
    }
    
    [Fact]
    public void TestGetOptimalJotageBySizeSum()
    {
        Assert.Equal(3121910778619, CreateDay().GetOptimalJotageBySizeSum(TestSmallInput.Split('\n').ToList()));
    }
    
    [Fact]
    public void TestGetOptimalJotageBySizeSum_EdgeCase()
    {
        Assert.Equal(99839, CreateDay().GetOptimalJotageBySizeSum(["891129811139"], 5));
    }
}