using CodingAdvent2025;
using Microsoft.Extensions.Logging.Abstractions;

namespace TestProject1;

public class Day02UnitTest
{
    private static readonly string TEST_SMALL_INPUT = "11-22,95-115,998-1012,1188511880-1188511890,222220-222224,1698522-1698528,446443-446449,38593856-38593862,565653-565659,824824821-824824827,2121212118-2121212124";

    private Day02 CreateDay() => new (NullLogger.Instance);
        
    [Fact]
    public void TestCalculateInvalidIDSum()
    {
        var test = CreateDay();
        
        Assert.Equal(1227775554, test.CalculateInvalidIDSum(TEST_SMALL_INPUT.Split(',')));
    }
    
    [Fact]
    public void TestCalculateAdvancedInvalidIDSum()
    {
        var test = CreateDay();
        
        Assert.Equal(4174379265, test.CalculateAdvancedInvalidIDSum(TEST_SMALL_INPUT.Split(',')));
    }
}