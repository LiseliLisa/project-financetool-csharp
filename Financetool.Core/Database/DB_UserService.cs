using Financetool.Core.Models;
using Financetool.Core.Records;
using Microsoft.Data.Sqlite;

namespace Financetool.Core.Database;

public class DB_UserService
{
    private readonly string _connectionString = "Data Source=financetool.sqlite";

    public async Task<UserPasswordData?> GetPassword(int userId)
    {
        return await GetUserById(
            "SELECT id, password FROM Users WHERE id = @id",
            userId,
            reader => new UserPasswordData(
                reader.GetInt32(reader.GetOrdinal("id")),
                reader.GetString(reader.GetOrdinal("password"))
            )
        );
    }
    
    private async Task<T?> GetUserById<T>(
        string sql, 
        int id, 
        Func<SqliteDataReader, T> mapRow) where T : class
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return mapRow(reader);
        }

        return null;
    }
}