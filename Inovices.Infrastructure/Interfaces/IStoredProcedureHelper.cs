using Microsoft.Data.SqlClient;

namespace Inovices.Infrastructure.Interfaces
{
    public interface IStoredProcedureHelper
    {
        List<T> ExecuteReader<T>(string procedureName, Func<SqlDataReader, T> map, Dictionary<string, object>? parameters = null);
        int ExecuteNonQuery(string procedureName, Dictionary<string, object>? parameters = null);
        object? ExecuteScalar(string procedureName, Dictionary<string, object>? parameters = null);
    }
}
