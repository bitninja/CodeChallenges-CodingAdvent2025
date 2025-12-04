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
}