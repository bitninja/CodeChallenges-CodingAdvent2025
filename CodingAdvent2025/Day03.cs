using Microsoft.Extensions.Logging;

namespace CodingAdvent2025;

public class Day03(ILogger logger)
{
    public void Run(List<string>? input = null)
    {
        var batteriesLines = input ?? File.ReadAllLines("Inputs\\day_03_input.txt").ToList();

        logger.LogInformation("Part 1: " + GetOptimalJoltageSum(batteriesLines));
       // logger.LogInformation("Part 2: " + CalculateAdvancedInvalidIDSum(productIds));
    }
    
    public int GetOptimalJoltageSum(List<string> batteryLines) => batteryLines.Select(GetOptimalJoltageByLine).Sum();
    
    public int GetOptimalJoltageByLine(string batteryLine)
    {
        int foundIndex = GetFirstLargestInt(batteryLine, 0, batteryLine.Length-1, out var left);
        GetFirstLargestInt(batteryLine, foundIndex+1, batteryLine.Length, out var right);

        return left * 10 + right;
    }

    private /*position*/ int GetFirstLargestInt(string batteryLine, int startInclusive, int endExclusive, out int foundValue)
    {
        var largest = (char) 0;

        var largestPos = startInclusive;
        
        for (var i = startInclusive; i < endExclusive; i++)
        {
            var current = batteryLine[i];
            
            if (current > largest)
            {
                largest = current;
                largestPos = i;
            }
        }

        foundValue = (int)char.GetNumericValue(largest);
        return largestPos;
    }
    
    
}