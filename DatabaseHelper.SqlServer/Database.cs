using System.Data;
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
        throw new NotImplementedException();
    }

    public object ExecuteScalar(string commandText, CommandType commandType, params SqlParameter[] parameters)
    {
        throw new NotImplementedException();
    }

    public SqlDataReader ExecuteReader(string commandText, CommandType commandType, params SqlParameter[] parameters)
    {
        throw new NotImplementedException();
    }

    public void Dispose()
    {
       
    }
}