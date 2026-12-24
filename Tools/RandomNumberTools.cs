using System.ComponentModel;
using Microsoft.Extensions.Logging;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace McpTest.Tools;

/// <summary>
/// MCP tools that generate random numbers.
/// </summary>
public class RandomNumberTools(ILogger<RandomNumberTools> logger)
{
    [McpServerTool]
    [Description("Generates a random integer in the range [min, max) and returns it inside a short sentence that also states the range used. Call it when the user asks for a random number. Both arguments are optional: without them the range is 0 to 100. Fails with an error if max is not greater than min.")]
    public string GetRandomNumber(
        [Description("Lower bound of the range, inclusive. Defaults to 0.")] int min = 0,
        [Description("Upper bound of the range, exclusive, so it is never returned. Must be greater than min. Defaults to 100.")] int max = 100)
    {
        if (max <= min)
        {
            throw new McpException($"Invalid range: max ({max}) must be greater than min ({min}).");
        }

        logger.LogInformation("Generating random number between {Min} and {Max}.", min, max);
        return $"Generated random number: {Random.Shared.Next(min, max)} (range: {min} to {max}, upper bound excluded).";
    }
}
