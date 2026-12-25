using Microsoft.Data.Sqlite;

using var db = new SqliteConnection("Data Source=:memory:");
db.Open();
Execute("CREATE TABLE orders(id INTEGER PRIMARY KEY); CREATE TABLE outbox(id INTEGER PRIMARY KEY)");
// [1] WRONG: the domain write commits before outbox persistence can fail.
Execute("INSERT INTO orders VALUES(1)");
try { throw new IOException("Injected failure before outbox write."); }
catch (IOException) { }
Require(Count("orders") == 1 && Count("outbox") == 0, "Expected split commit.");
Console.WriteLine("Separate commits: orders=1, outbox=0.");
Execute("DELETE FROM orders");

// [2] FIX: the same database transaction covers both writes.
using (var transaction = db.BeginTransaction())
{
    Execute("INSERT INTO orders VALUES(1)", transaction);
    Execute("INSERT INTO outbox VALUES(1)", transaction);
    transaction.Rollback(); // Inject failure after both writes, before commit.
}
Require(Count("orders") == 0 && Count("outbox") == 0, "Rollback must cover both.");
using (var transaction = db.BeginTransaction())
{
    Execute("INSERT INTO orders VALUES(1)", transaction);
    Execute("INSERT INTO outbox VALUES(1)", transaction);
    transaction.Commit();
}
Require(Count("orders") == 1 && Count("outbox") == 1, "Commit must cover both.");
Console.WriteLine("One transaction: rollback=0/0, commit=1/1.");

void Execute(string sql, SqliteTransaction? transaction = null)
{
    using var command = db.CreateCommand(); command.CommandText = sql;
    command.Transaction = transaction; command.ExecuteNonQuery();
}
long Count(string table)
{
    using var command = db.CreateCommand(); command.CommandText = "SELECT COUNT(*) FROM " + table;
    return (long)command.ExecuteScalar()!; // Table names are fixed fixture constants.
}
void Require(bool ok, string detail) { if (!ok) throw new InvalidOperationException(detail); }
// [3] SQLite proves local atomicity, not PostgreSQL/EF enlistment or distributed atomicity.
