using System.Data.SqlTypes;
using Financetool.Core.Models;
using Financetool.Core.Records;
using Microsoft.Data.Sqlite;

namespace Financetool.Core.Database;

public class DB_UserService
{
    private readonly string _connectionString = "Data Source=financetool.sqlite";

    public async Task<UserUsernameData?> GetUsername(int userId)
    {
        return await GetUserById(
            "SELECT id, username FROM Users WHERE id = @id",
            userId,
            reader => new UserUsernameData(
                reader.GetInt32(reader.GetOrdinal("id")),
                reader.GetString(reader.GetOrdinal("username"))
            )
        );
    }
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
        try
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
        }
        catch
        {
            throw new SqlNullValueException($"Cannot find user with id {id}");
        }
        return null;
    }
}