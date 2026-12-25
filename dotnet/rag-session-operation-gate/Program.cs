using Microsoft.Data.Sqlite;

internal static class Program
{
    private static async Task Main()
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        using var db = new SqliteConnection("Data Source=:memory:"); db.Open();
        Execute(db, "CREATE TABLE counter(value INTEGER); INSERT INTO counter VALUES(0)");
        var read = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var resume = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        // [1] Each command can finish successfully while a logical operation loses its state.
        var stale = ReadThenWriteLater();
        await read.Task.WaitAsync(deadline.Token);
        Increment(db); // Second operation reads 0 and writes 1.
        resume.SetResult(); await stale;
        Require(Read(db) == 1, "Expected lost update from split operation.");
        Execute(db, "UPDATE counter SET value=0");
        var gate = new Lock();
        // [2] FIX: one critical section owns the entire synchronous resource operation.
        await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => Task.Run(() =>
        {
            lock (gate) Increment(db);
        })));
        Require(Read(db) == 2, "Expected two complete operations.");
        Console.WriteLine("Split operation: counter=1. Whole-operation gate: counter=2.");

        async Task ReadThenWriteLater()
        {
            var value = Read(db); read.SetResult();
            await resume.Task.WaitAsync(deadline.Token);
            Execute(db, $"UPDATE counter SET value={value + 1}");
        }
    }

    private static long Read(SqliteConnection db)
    {
        using var command = db.CreateCommand(); command.CommandText = "SELECT value FROM counter";
        return (long)command.ExecuteScalar()!;
    }
    private static void Execute(SqliteConnection db, string sql)
    { using var command = db.CreateCommand(); command.CommandText = sql; command.ExecuteNonQuery(); }
    private static void Increment(SqliteConnection db) => Execute(db, $"UPDATE counter SET value={Read(db) + 1}");
    private static void Require(bool ok, string detail)
    { if (!ok) throw new InvalidOperationException(detail); }
}
// [3] Lost update models operation scope, not a claim that the read-only RAG index mutates.
// Lock protects one process; asynchronous operations need an async-compatible owner.
// Database atomic updates/transactions are needed when multiple connections/processes write.
