using ManageEventBackend.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ManageEventBackend.Services
{
    public class MongoService
    {
        private readonly IMongoDatabase _database;

        public MongoService(IConfiguration config)
        {
            var connectionString = config["MongoDbSettings:ConnectionString"];
            var databaseName = config["MongoDbSettings:DatabaseName"];
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<Event> Events => _database.GetCollection<Event>("events");
        public IMongoCollection<User> Users => _database.GetCollection<User>("users");
        public IMongoCollection<Registration> Registrations => _database.GetCollection<Registration>("registrations");
    }
}