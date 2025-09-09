using Inovices.Infrastructure.Data;
using Inovices.Infrastructure.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Inovices.Infrastructure.Helpers
{
    public class StoredProcedureHelper(IAppDbContext db) : IStoredProcedureHelper
    {
        private readonly IAppDbContext _db = db;

        /// <summary>
        /// Executes a stored procedure that returns rows.
        /// </summary>
        public List<T> ExecuteReader<T>(string procedureName, Func<SqlDataReader, T> map, Dictionary<string, object>? parameters = null)
        {
            var results = new List<T>();

            using (SqlConnection conn = _db.GetConnection())
            using (SqlCommand cmd = new(procedureName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    results.Add(map(reader));
                }
            }

            return results;
        }

        /// <summary>
        /// Executes a stored procedure that doesn’t return rows (INSERT, UPDATE, DELETE).
        /// </summary>
        public int ExecuteNonQuery(string procedureName, Dictionary<string, object>? parameters = null)
        {
            using (SqlConnection conn = _db.GetConnection())
            using (SqlCommand cmd = new(procedureName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }

                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Executes a stored procedure that returns a single value (scalar).
        /// </summary>
        public object? ExecuteScalar(string procedureName, Dictionary<string, object>? parameters = null)
        {
            using (SqlConnection conn = _db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(procedureName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }

                return cmd.ExecuteScalar();
            }
        }
    }
}
