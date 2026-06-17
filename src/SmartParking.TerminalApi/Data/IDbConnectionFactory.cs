using System.Data;

namespace SmartParking.TerminalApi.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
