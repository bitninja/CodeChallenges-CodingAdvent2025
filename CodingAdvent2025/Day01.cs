using Microsoft.Extensions.Logging;

namespace CodingAdvent2025;


public class Day01(ILogger logger)
{
    private static readonly int N = 100;

    public void Run(IList<string>? instructions = null)
    {
        instructions ??= File.ReadAllLines("Inputs\\day_01_input.txt");
        logger.LogInformation("Zero Count: " + GetZeroCount(instructions));
        logger.LogInformation("Zero Point Count: " + GetZeroCrossingCount(instructions));
    }

    public int GetZeroCount(IEnumerable<string> instructions)
    {
        var zeroCount = 0;
        ComputeInstructions(instructions, (pos, instruction) =>
        {
            pos = GetNext(pos, GetMove(instruction));
            if (pos == 0) zeroCount++;

            return pos;
        });
        
        return zeroCount;
    }

    public int GetZeroCrossingCount(IEnumerable<string> instructions)
    {
        var zeroPointCount = 0;

        ComputeInstructions(instructions, (pos, instruction) =>
        {
            var s = GetLineNumber(pos);
            var move = GetMove(instruction);
            pos += move;

            var dir = move > 0 ? 1 : -1;

            zeroPointCount +=
                (Math.Abs(move) + (s == 0 ? 0 : 1) * (Math.Abs(N - s) * ((1 - dir) / 2) + s * ((1 + dir) / 2))) / N;

            return pos;
        });
        
        return zeroPointCount;
    }

    private void ComputeInstructions(IEnumerable<string> instructions, Func<int, string, int> calculateNextPosition )
    {
        var pos = 50;
        logger.LogTrace("Start: " + pos);

        foreach (var line in instructions)
        {
            pos = calculateNextPosition(pos, line);
            logger.LogTrace(line + " -> " + pos);
        }
    }
    
    private static int GetMove(string instruction)
    {
        var amount = int.Parse(instruction[1..]);
        var direction = instruction[0] == 'L' ? -1 : 1;
        return amount * direction;
    }
    
    private static int GetLineNumber(int pos) => (pos % N + N) % N;
    
    private static int GetNext(int current, int move) => GetLineNumber(current + move);
}