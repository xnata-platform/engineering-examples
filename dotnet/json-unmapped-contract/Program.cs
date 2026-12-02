using System.Text.Json;
using System.Text.Json.Serialization;

// 1. A renamed request member is silently ignored by the default contract.
const string payload = """{"Quantity":3}""";
var permissive = JsonSerializer.Deserialize<Line>(payload)!;
Console.WriteLine($"Permissive Units: {permissive.Units}");

// 2. Reject unknown members when this API contract requires a closed shape.
var strict = new JsonSerializerOptions
{
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
};
try
{
    _ = JsonSerializer.Deserialize<Line>(payload, strict);
    throw new InvalidOperationException("Expected Quantity to be rejected.");
}
catch (JsonException)
{
    Console.WriteLine("Strict contract rejected Quantity.");
}

// 3. A correctly named member is accepted. Domain validation is a separate decision.
var valid = JsonSerializer.Deserialize<Line>("""{"Units":3}""", strict)!;
Console.WriteLine($"Strict Units: {valid.Units}");

sealed class Line
{
    public int Units { get; init; }
}
