using System.Data;

namespace HimmelbarProjekt.DB
{
    public interface IDatabaseFactory
    {
        IDbConnection CreateConnection();
    }
}
