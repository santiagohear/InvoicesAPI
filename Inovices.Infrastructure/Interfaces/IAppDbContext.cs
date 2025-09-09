using Microsoft.Data.SqlClient;

namespace Inovices.Infrastructure.Interfaces
{
    public interface IAppDbContext
    {
        SqlConnection GetConnection();
        void CloseConnection();
    }
}
