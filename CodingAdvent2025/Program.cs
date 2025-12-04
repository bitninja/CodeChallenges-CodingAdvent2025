// See https://aka.ms/new-console-template for more information

using CodingAdvent2025;
using Microsoft.Extensions.Logging;

using var loggerFactory = LoggerFactory.Create(builder =>
{
    builder
        .AddSimpleConsole(options =>
        {
            options.SingleLine = true;
        })
        .SetMinimumLevel(LogLevel.Information);
});

new Day01(loggerFactory.CreateLogger<Day01>()).Run();
new Day02(loggerFactory.CreateLogger<Day02>()).Run();
new Day03(loggerFactory.CreateLogger<Day03>()).Run();
