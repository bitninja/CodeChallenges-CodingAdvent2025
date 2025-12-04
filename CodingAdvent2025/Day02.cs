using Microsoft.Extensions.Logging;

namespace CodingAdvent2025;

public class Day02(ILogger logger)
{
    public void Run(string? input = null)
    {
        var productIds = (input ?? File.ReadAllText("Inputs\\day_02_input.txt")).Split(",");

        logger.LogInformation("Part 1: " + CalculateInvalidIDSum(productIds));
        logger.LogInformation("Part 2: " + CalculateAdvancedInvalidIDSum(productIds));
    }

    public long CalculateInvalidIDSum(IEnumerable<string> productIds) => SumOverInvalidIDs( productIds, v=>SymByN(v, 2));
    public long CalculateAdvancedInvalidIDSum(IEnumerable<string> productIds) => SumOverInvalidIDs( productIds, HasMultipleRepeats);
    private long SumOverInvalidIDs(IEnumerable<string> productIds, Func<long, bool> isValid) => productIds.SelectMany(p=>FindInvalidIDs(p, isValid)).Sum(); 
    
    private IEnumerable<long> FindInvalidIDs(string productId, Func<long, bool> isValid)
    {
        var parts = productId.Split('-');
        var start = long.Parse(parts[0]);
        var end = long.Parse(parts[1]);

        for (long i = start; i <= end; i++)
        {
            if (!isValid(i)) continue;
            
            yield return i;
        }
    }

    protected static int GetDigitCount(long val)
    {
        var length = 1;
        var tmp = val;
        while((tmp /= 10) != 0) length++;
        return length;
    }

    bool SymByN(long val, int n)
    {
        var length = GetDigitCount(val);
        
        // Must be evenly divisible by the supplied value of n.
        if (length % n != 0) return false;
        
        var partLen = length / n;

        var shift10 = 1;
        for(var i = 0; i < partLen; i++) shift10 *= 10;

        var part = val;
        long lastMod = -1;

        do
        {
            var mod = part % shift10;
            if (lastMod < 0)
            {
                lastMod = mod;
            }
            else if (lastMod != mod)
            {
                return false;
            }

            part /= shift10;
        } while (part != 0);

        return true;
    }

    private bool HasMultipleRepeats(long val)
    {
        for (var i = 2; i <= GetDigitCount(val); i++)
        {
            if (SymByN(val, i)) return true;
        }

        return false;
    }
}