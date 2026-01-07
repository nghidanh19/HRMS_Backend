using HRMS_Backend.Configurations;
using HRMS_Backend.Models;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace HRMS_Backend.Services
{
    public class EmployeeService
    {
        private readonly IMongoCollection<Employee> _employeesCollection;

        public EmployeeService(IOptions<HRMSDatabaseSettings> settings)
        {
            var mongoClient = new MongoClient(settings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(settings.Value.DatabaseName);
            
            _employeesCollection = mongoDatabase.GetCollection<Employee>(settings.Value.CollectionName);
        }

        public async Task<List<Employee>> GetAsync(string? search = null, string? department = null)
        {
            var builder = Builders<Employee>.Filter;
            var filter = builder.Empty;

            if (!string.IsNullOrEmpty(search))
            {
                filter &= builder.Regex("FullName", new BsonRegularExpression(search, "i"));
            }

            if (!string.IsNullOrEmpty(department))
            {
                filter &= builder.Eq("Department", department);
            }

            return await _employeesCollection.Find(filter).ToListAsync();
        }

        public async Task<Employee?> GetAsync(string id) =>
            await _employeesCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Employee newEmployee) =>
            await _employeesCollection.InsertOneAsync(newEmployee);

        public async Task UpdateAsync(string id, Employee updatedEmployee) =>
            await _employeesCollection.ReplaceOneAsync(x => x.Id == id, updatedEmployee);

        public async Task RemoveAsync(string id) =>
            await _employeesCollection.DeleteOneAsync(x => x.Id == id);
    }
}