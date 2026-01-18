using System.Text.Json;
using StackExchange.Redis;
using System.Globalization;

namespace RedisAdmin.Web.Services
{
    public abstract class BaseRedisRepository<T> : IRedisRepository<T> where T : class
    {
        protected readonly RedisService _redisService;
        protected readonly IDatabase _db;
        protected readonly string _entityName;

        public BaseRedisRepository(RedisService redisService, string entityName)
        {
            _redisService = redisService;
            _db = _redisService.GetDatabase();
            _entityName = entityName;
        }

        // Keys
        protected string Key(int id) => $"{_entityName}:{id}";
        protected string KeyAll() => $"{_entityName}:all";
        protected string KeyIdCounter() => $"global:next{char.ToUpper(_entityName[0]) + _entityName.Substring(1)}Id";

        public virtual IEnumerable<T> GetAll()
        {
            var server = _redisService.GetServer();
            var keys = server.Keys(pattern: $"{_entityName}:*");
            // Note: In a real prod app with millions of keys, SCAN should be used carefully or SETs should be used for indexing.
            // Here we will use our 'all' set index to get IDs.

            var allIds = _db.SetMembers(KeyAll());
            var list = new List<T>();

            foreach (var redisValue in allIds)
            {
                if (int.TryParse(redisValue, out int id))
                {
                    var entity = GetById(id);
                    if (entity != null)
                    {
                        list.Add(entity);
                    }
                }
            }

            return list;
        }

        public virtual T? GetById(int id)
        {
            var hashEntries = _db.HashGetAll(Key(id));
            if (hashEntries.Length == 0) return null;

            var entity = Activator.CreateInstance<T>();
            var properties = typeof(T).GetProperties();

            foreach (var property in properties)
            {
                var entry = hashEntries.FirstOrDefault(x => x.Name == property.Name);
                if (!entry.Value.IsNull)
                {
                    if (property.PropertyType == typeof(int))
                    {
                        property.SetValue(entity, (int)entry.Value);
                    }
                    else if (property.PropertyType == typeof(decimal))
                    {
                        property.SetValue(entity, (decimal)entry.Value);
                    }
                    else if (property.PropertyType == typeof(DateTime))
                    {
                        property.SetValue(entity, DateTime.Parse(entry.Value.ToString(), CultureInfo.InvariantCulture));
                    }
                    else if (property.PropertyType == typeof(string))
                    {
                        property.SetValue(entity, entry.Value.ToString());
                    }
                }
            }
            return entity;
        }

        public virtual void Create(T entity)
        {
            var idProperty = typeof(T).GetProperty("Id");
            if (idProperty == null) throw new InvalidOperationException("Entity must have an Id property");

            // Generate ID
            var newId = (int)_db.StringIncrement(KeyIdCounter());
            idProperty.SetValue(entity, newId);

            // Save to Hash
            SaveToHash(entity, newId);

            // Add to Index
            _db.SetAdd(KeyAll(), newId);
        }

        public virtual void Update(T entity)
        {
            var idProperty = typeof(T).GetProperty("Id");
            if (idProperty == null) throw new InvalidOperationException("Entity must have an Id property");

            var id = (int)idProperty.GetValue(entity);

            // Check if exists
            if (!_db.KeyExists(Key(id))) return;

            SaveToHash(entity, id);
        }

        public virtual void Delete(int id)
        {
            _db.KeyDelete(Key(id));
            _db.SetRemove(KeyAll(), id);
        }

        protected void SaveToHash(T entity, int id)
        {
            var properties = typeof(T).GetProperties();
            var hashEntries = new List<HashEntry>();

            foreach (var property in properties)
            {
                var value = property.GetValue(entity);
                if (value != null)
                {
                    string strValue;
                    if (value is decimal dec)
                    {
                        strValue = dec.ToString(CultureInfo.InvariantCulture);
                    }
                    else if (value is DateTime dt)
                    {
                        strValue = dt.ToString(CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        strValue = value.ToString();
                    }

                    hashEntries.Add(new HashEntry(property.Name, strValue));
                }
            }

            _db.HashSet(Key(id), hashEntries.ToArray());
        }
    }
}
