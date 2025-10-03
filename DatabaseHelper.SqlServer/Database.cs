using System.Data;
using Microsoft.Data.SqlClient;

namespace DatabaseHelper.SqlServer;

//დავამატოთ ტრანზაქციების მხარდაჭერა.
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
        using var command = CreateOpenCommand(commandText, commandType, parameters);
        return command.ExecuteNonQuery();
    }

    public int ExecuteNonQuery(string commandText, params SqlParameter[] parameters)
    {
        return ExecuteNonQuery(commandText, CommandType.Text, parameters);
    }

    public object? ExecuteScalar(string commandText, CommandType commandType, params SqlParameter[] parameters)
    {
        using var command = CreateOpenCommand(commandText, commandType, parameters);
        return command.ExecuteScalar();
    }

    public object? ExecuteScalar(string commandText, params SqlParameter[] parameters)
    {
        return ExecuteScalar(commandText, CommandType.Text, parameters);
    }

    public SqlDataReader ExecuteReader(string commandText, CommandType commandType, params SqlParameter[] parameters)
    {
        using var command = CreateOpenCommand(commandText, commandType, parameters);
        return command.ExecuteReader(CommandBehavior.CloseConnection);
    }

    public SqlDataReader ExecuteReader(string commandText, params SqlParameter[] parameters)
    {
        return ExecuteReader(commandText, CommandType.Text, parameters);
    }

    private SqlCommand CreateOpenCommand(string commandText, CommandType commandType, params SqlParameter[] parameters)
    {
        var command = GetCommand(commandText, commandType, parameters);
        if (command.Connection.State != ConnectionState.Open)
            command.Connection.Open();
        return command;
    }

    public void Dispose()
    {

    }
}