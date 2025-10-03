using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace DatabaseHelper.SqlServer;

public sealed class Database : IDisposable
{
    private readonly string _connectionString;

    public Database(string connectionString)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
    }

    public SqlConnection GetConnection()
    {
        return new SqlConnection(_connectionString);
    }

    public SqlCommand GetCommand(string commandText, CommandType commandType, params SqlParameter[] parameters)
    {
        var command = new SqlCommand
        {
            Connection = GetConnection(),
            CommandText = commandText,
            CommandType = commandType
        };
        command.Parameters.AddRange(parameters);
        return command;
    }

    public SqlCommand GetCommand(string commandText, params SqlParameter[] parameters)
    {
        return GetCommand(commandText, CommandType.Text, parameters);
    }

    public int ExecuteNonQuery(string commandText, CommandType commandType, params SqlParameter[] parameters)
    {
        using var command = GetCommand(commandText, commandType, parameters);
        using var connection = command.Connection;
        connection.Open();

        return command.ExecuteNonQuery();
    }

    public object ExecuteScalar(string commandText, CommandType commandType, params SqlParameter[] parameters)
    {
        using var command = GetCommand(commandText, commandType, parameters);
        using var connection = command.Connection;
        connection.Open();

        return command.ExecuteScalar();
    }

    public SqlDataReader ExecuteReader(string commandText, CommandType commandType, params SqlParameter[] parameters)
    {
        var command = GetCommand(commandText, commandType, parameters);
        var connection = command.Connection;
        connection.Open();

        return command.ExecuteReader(CommandBehavior.CloseConnection);
    }

    public void Dispose()
    {
       
    }
}