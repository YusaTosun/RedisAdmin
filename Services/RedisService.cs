using StackExchange.Redis;

namespace RedisAdmin.Web.Services
{
    public class RedisService
    {
        private readonly IConnectionMultiplexer _connectionMultiplexer;

        public RedisService(IConfiguration configuration)
        {
            var connectionString = configuration.GetSection("Redis:ConnectionString").Value;
            _connectionMultiplexer = ConnectionMultiplexer.Connect(connectionString);
        }

        public IDatabase GetDatabase()
        {
            return _connectionMultiplexer.GetDatabase();
        }

        public IServer GetServer()
        {
            var endpoints = _connectionMultiplexer.GetEndPoints();
            return _connectionMultiplexer.GetServer(endpoints.First());
        }
    }
}
