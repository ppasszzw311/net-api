namespace NET_API.Config;

public class DbConnConfig
{
    // sqlite3 setting
    public bool? UseSqlite { get; set; }
    public string? SqlitePath { get; set; }

    // PostgreSQL setting
    public string Host { get; set; } = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";
    public int Port { get; set; } = int.Parse(Environment.GetEnvironmentVariable("DB_PORT") ?? "5432");
    public string Database { get; set; } = Environment.GetEnvironmentVariable("DB_NAME") ?? "net_api";
    public string Username { get; set; } = Environment.GetEnvironmentVariable("DB_USER") ?? "net_api_user";
    public string Password { get; set; } = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "net_api_password";

    public string GetConnectionString(string? basePath = null)
    {
        if (UseSqlite == true)
        {
            if (string.IsNullOrWhiteSpace(SqlitePath))
                throw new InvalidOperationException("Please set Database:SqlitePath before using SQLite.");

            var dbPath = SqlitePath;
            if (!Path.IsPathFullyQualified(dbPath))
            {
                dbPath = Path.GetFullPath(Path.Combine(basePath ?? Directory.GetCurrentDirectory(), dbPath));
            }

            var dbDirectory = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrWhiteSpace(dbDirectory))
            {
                Directory.CreateDirectory(dbDirectory);
            }

            return $"Data Source={dbPath}";
        }

        return $"Host={Host};Port={Port};Database={Database};Username={Username};Password={Password};";
    }
}
