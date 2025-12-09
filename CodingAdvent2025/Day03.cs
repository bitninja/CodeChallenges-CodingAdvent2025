using System.Text;
using Microsoft.Extensions.Logging;

namespace CodingAdvent2025;

public class Day03(ILogger logger)
{
    public void Run(List<string>? input = null)
    {
        var batteriesLines = input ?? File.ReadAllLines("Inputs\\day_03_input.txt").ToList();

        logger.LogInformation("Part 1: " + GetOptimalJoltageSum(batteriesLines));
        logger.LogInformation("Part 2: " + GetOptimalJotageBySizeSum(batteriesLines));
    }
    
    public long GetOptimalJoltageSum(List<string> batteryLines) => batteryLines.Select(GetOptimalJoltageByLine).Sum();
    public long GetOptimalJotageBySizeSum(List<string> batteryLines, int size = 12) => batteryLines.Select(b=>GetOptimalJotageBySize(b, size)).Sum();
    
    public long GetOptimalJoltageByLine(string batteryLine)
    {
        int foundIndex = GetFirstLargestInt(batteryLine, 0, batteryLine.Length-1, out var left);
        GetFirstLargestInt(batteryLine, foundIndex+1, batteryLine.Length, out var right);

        return left * 10L + right;
    }

    public long GetOptimalJotageBySize(string batteryLine, int targetSize)
    {
        var lineChars = batteryLine.ToCharArray();
       
        long result = 0;
        var tensPlace = 1;
        for(int i = 1; i < targetSize; i++) tensPlace *= 10;
        
        var keepIndex = 0;
        var toKeep = lineChars[0];
        for (var index = 1; index <= lineChars.Length && targetSize > 0; index++)
        {
            if (index > lineChars.Length - targetSize)
            {
                index = keepIndex;
                result += tensPlace * (long)char.GetNumericValue(toKeep);
                tensPlace /= 10;
                targetSize--;
                toKeep = (char)0;
                continue;
            }
            
            var toCompare = lineChars[index];

            if (toCompare <= toKeep) continue;
            
            toKeep = toCompare;
            keepIndex = index;
        }

        return result;
    }

    private static long ConverCharsToLong(IEnumerable<char> list)
    {
        long value = 0;
        long pow10 = 1;

        foreach (var c in list.Reverse())
        {
            value += ((long)char.GetNumericValue(c)) * pow10;
            pow10 *= 10;
        }

        return value;
    }

    private /*position*/ int GetFirstLargestInt(string batteryLine, int startInclusive, int endExclusive, out long foundValue)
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