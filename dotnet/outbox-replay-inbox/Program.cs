using Microsoft.Data.Sqlite;

using var db = new SqliteConnection("Data Source=:memory:"); db.Open();
Execute("CREATE TABLE inbox(id TEXT PRIMARY KEY); CREATE TABLE effects(id TEXT)");
const string messageId = "event-42";
// [1] Relay publishes, then crashes before marking processed: same ID is replayed.
var naiveEffects = 0;
foreach (var _ in new[] { messageId, messageId }) naiveEffects++;
Require(naiveEffects == 2, "Expected duplicate effects without inbox.");

// [2] FIX: inbox claim and the local business effect share one transaction.
Process(messageId, failBeforeCommit: true);
Require(Count("inbox") == 0 && Count("effects") == 0, "Failed attempt must roll back claim too.");
Process(messageId, false);
Process(messageId, false);
Require(Count("inbox") == 1 && Count("effects") == 1, "Replay must not repeat committed effect.");
Console.WriteLine("Replay: naive effects=2; transactional inbox effects=1; failed claim rolled back.");

void Process(string id, bool failBeforeCommit)
{
    using var transaction = db.BeginTransaction();
    var inserted = Execute("INSERT INTO inbox VALUES($id) ON CONFLICT(id) DO NOTHING", transaction, id);
    if (inserted == 0) { transaction.Commit(); return; }
    Execute("INSERT INTO effects VALUES($id)", transaction, id);
    if (failBeforeCommit) transaction.Rollback(); else transaction.Commit();
}
int Execute(string sql, SqliteTransaction? transaction = null, string? id = null)
{
    using var command = db.CreateCommand(); command.CommandText = sql; command.Transaction = transaction;
    if (id is not null) command.Parameters.AddWithValue("$id", id);
    return command.ExecuteNonQuery();
}
long Count(string table)
{
    using var command = db.CreateCommand(); command.CommandText = "SELECT COUNT(*) FROM " + table;
    return (long)command.ExecuteScalar()!;
}
void Require(bool ok, string detail) { if (!ok) throw new InvalidOperationException(detail); }
// [3] Local SQL effects only: this does not make an external HTTP charge atomic.
