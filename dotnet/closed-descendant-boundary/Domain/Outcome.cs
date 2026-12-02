namespace StockDomain;

// 1. Only direct descendants are restricted to this assembly.
public closed record Outcome;
public record Accepted(int Units) : Outcome;
public record Rejected : Outcome;
