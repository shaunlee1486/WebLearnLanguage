using Npgsql;

namespace YK.Migration;

/// <summary>
/// Custom SQL migration runner. Executes scripts in the following order:
/// 1. db/Scripts/*.sql (DDL — numbered, transactional, tracked in rh_version table)
/// 2. db/SeedData/*.sql (reference data — idempotent via ON CONFLICT DO NOTHING)
/// 3. db/SampleData/*.sql (dev/staging only — skipped in Production)
/// </summary>
public class Program
{
    public static async Task<int> Main(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Default")
            ?? GetArg(args, "--connection-string")
            ?? "Host=localhost;Port=5432;Database=yk_languagelearn;Username=yk_user;Password=ChangeMe_StrongPassword!";

        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? GetArg(args, "--environment")
            ?? "Development";

        Console.WriteLine("═══════════════════════════════════════════");
        Console.WriteLine("  YK.LanguageLearn — Database Migration    ");
        Console.WriteLine($"  Environment: {environment}");
        Console.WriteLine("═══════════════════════════════════════════");

        var baseDir = FindSqlDirectory();
        Console.WriteLine($"  SQL directory: {baseDir}");
        Console.WriteLine();

        try
        {
            await using var conn = new NpgsqlConnection(connectionString);
            await conn.OpenAsync();
            Console.WriteLine("✅ Connected to PostgreSQL");

            await EnsureVersionTableAsync(conn);

            await RunFolderAsync(conn, baseDir, "Scripts",    required: true);
            await RunFolderAsync(conn, baseDir, "SeedData",   required: true);

            if (!string.Equals(environment, "Production", StringComparison.OrdinalIgnoreCase))
                await RunFolderAsync(conn, baseDir, "SampleData", required: false);

            Console.WriteLine();
            Console.WriteLine("✅ Migration completed successfully.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Error.WriteLine($"\n❌ Migration FAILED: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Console.ResetColor();
            return 1;
        }
    }

    // ── Version table ──────────────────────────────────────────────────────────
    private static async Task EnsureVersionTableAsync(NpgsqlConnection conn)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS yk_applied_scripts (
                script_name     text        NOT NULL PRIMARY KEY,
                applied_at_utc  timestamptz NOT NULL DEFAULT NOW(),
                checksum        text        NULL
            );
            """;
        await cmd.ExecuteNonQueryAsync();
    }

    // ── Run folder ─────────────────────────────────────────────────────────────
    private static async Task RunFolderAsync(NpgsqlConnection conn, string baseDir, string folder, bool required)
    {
        var dir = Path.Combine(baseDir, folder);
        if (!Directory.Exists(dir))
        {
            if (required) throw new DirectoryNotFoundException($"Required migration folder not found: {dir}");
            Console.WriteLine($"   ⚠  Folder {folder} not found — skipping.");
            return;
        }

        var scripts = Directory.GetFiles(dir, "*.sql", SearchOption.TopDirectoryOnly)
            .OrderBy(f => Path.GetFileName(f))
            .ToArray();

        Console.WriteLine($"   📂 {folder} — {scripts.Length} scripts");

        foreach (var script in scripts)
        {
            var name = Path.GetFileName(script);
            if (await IsAlreadyAppliedAsync(conn, name))
            {
                Console.WriteLine($"      ✓  {name} (already applied)");
                continue;
            }

            var sql = await File.ReadAllTextAsync(script);
            Console.Write($"      ▸  {name} ...");

            await using var tx = await conn.BeginTransactionAsync();
            try
            {
                await using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = sql;
                cmd.CommandTimeout = 120;
                await cmd.ExecuteNonQueryAsync();

                await MarkAppliedAsync(conn, tx, name);
                await tx.CommitAsync();
                Console.WriteLine(" ✅");
            }
            catch
            {
                await tx.RollbackAsync();
                Console.WriteLine(" ❌");
                throw;
            }
        }
    }

    private static async Task<bool> IsAlreadyAppliedAsync(NpgsqlConnection conn, string scriptName)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT 1 FROM yk_applied_scripts WHERE script_name = @name";
        cmd.Parameters.AddWithValue("name", scriptName);
        var result = await cmd.ExecuteScalarAsync();
        return result is not null;
    }

    private static async Task MarkAppliedAsync(NpgsqlConnection conn, NpgsqlTransaction tx, string scriptName)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "INSERT INTO yk_applied_scripts (script_name) VALUES (@name) ON CONFLICT DO NOTHING";
        cmd.Parameters.AddWithValue("name", scriptName);
        await cmd.ExecuteNonQueryAsync();
    }

    // ── Helpers ────────────────────────────────────────────────────────────────
    private static string FindSqlDirectory()
    {
        // Prefer db/ next to the executable (Docker image)
        var next = Path.Combine(AppContext.BaseDirectory, "db");
        if (Directory.Exists(next)) return next;
        // Fall back to project root db/ (dotnet run from project dir)
        var proj = Path.Combine(Directory.GetCurrentDirectory(), "db");
        if (Directory.Exists(proj)) return proj;
        throw new DirectoryNotFoundException("Cannot find the 'db' directory with SQL scripts. Expected next to executable or in working directory.");
    }

    private static string? GetArg(string[] args, string key)
    {
        var idx = Array.IndexOf(args, key);
        return idx >= 0 && idx + 1 < args.Length ? args[idx + 1] : null;
    }
}
