using MySql.Data.MySqlClient;
using System.Data;

namespace AzerothEditor.Services;

public static class DatabaseService
{
    private static MySqlConnection? _connection;
    private static string? _connectionString;
    public static bool IsConnected => !string.IsNullOrEmpty(_connectionString);

    public static async Task ConnectAsync(string connectionString)
    {
        _connectionString = connectionString;
        
        if (_connection != null)
        {
            await DisconnectAsync();
        }

        _connection = new MySqlConnection(connectionString);
        await _connection.OpenAsync();
    }

    public static async Task DisconnectAsync()
    {
        if (_connection != null)
        {
            if (_connection.State == ConnectionState.Open)
            {
                await _connection.CloseAsync();
            }
            _connection.Dispose();
            _connection = null;
        }
        
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
    
    private static MySqlConnection CreateConnection()
    {
        if (string.IsNullOrEmpty(_connectionString))
            throw new InvalidOperationException("数据库未配置连接字符串");
        return new MySqlConnection(_connectionString);
    }

    public static async Task<DataTable> ExecuteQueryAsync(string query, params MySqlParameter[] parameters)
    {
        using var conn = CreateConnection();
        await conn.OpenAsync();
        
        using var cmd = new MySqlCommand(query, conn);
        cmd.Parameters.AddRange(parameters);

        using var adapter = new MySqlDataAdapter(cmd);
        var dt = new DataTable();
        dt.BeginLoadData();
        await Task.Run(() => adapter.Fill(dt));
        dt.EndLoadData();
        return dt;
    }

    public static async Task<int> ExecuteNonQueryAsync(string query, params MySqlParameter[] parameters)
    {
        using var conn = CreateConnection();
        await conn.OpenAsync();
        
        using var cmd = new MySqlCommand(query, conn);
        cmd.Parameters.AddRange(parameters);
        return await cmd.ExecuteNonQueryAsync();
    }

    public static async Task<object?> ExecuteScalarAsync(string query, params MySqlParameter[] parameters)
    {
        using var conn = CreateConnection();
        await conn.OpenAsync();
        
        using var cmd = new MySqlCommand(query, conn);
        cmd.Parameters.AddRange(parameters);
        return await cmd.ExecuteScalarAsync();
    }
    
    public static void ForceGc()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }
}
