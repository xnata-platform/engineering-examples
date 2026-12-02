using StockDomain;

// 2. This console assembly can derive from the open Accepted descendant.
Outcome result = new WarehouseAccepted(5, "North");
Console.WriteLine($"Runtime case: {result.GetType().Name}");
Console.WriteLine(Describe(result));

// 3. This exhaustive switch handles the subtype through its Accepted base.
static string Describe(Outcome outcome) => outcome switch
{
    Accepted(var units) => $"Accepted units: {units}",
    Rejected => "Rejected"
};

// 4. Seal Accepted in the domain library if external extension must be prevented.
public record WarehouseAccepted(int Units, string Warehouse) : Accepted(Units);
