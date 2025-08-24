using Microsoft.EntityFrameworkCore.Infrastructure;

internal class ServerVersion
{
    internal static Action<MySqlDbContextOptionsBuilder> AutoDetect(string? connectionString)
    {
        throw new NotImplementedException();
    }
}