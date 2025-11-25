using EmployeeManagementAPI.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace EmployeeManagementAPI.Services;

public class EmployeeService
{
    private readonly IMongoCollection<Employee> _employeeCollection;

    public EmployeeService(IOptions<MongoDBSettings> mongoSettings)
    {
        var settings = mongoSettings.Value;

        var client = new MongoClient(settings.ConnectionURI);
        var database = client.GetDatabase(settings.DatabaseName);

        _employeeCollection = database.GetCollection<Employee>(settings.CollectionName);
    }

    public async Task<List<Employee>> GetAllAsync() =>
        await _employeeCollection.Find(_ => true).ToListAsync();

    public async Task<Employee?> GetByIdAsync(int id) =>
        await _employeeCollection.Find(emp => emp.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Employee emp)
    {
        // Auto-assign incremental Id if needed
        var lastEmployee = await _employeeCollection.Find(_ => true)
                                                    .SortByDescending(e => e.Id)
                                                    .FirstOrDefaultAsync();

        emp.Id = (lastEmployee?.Id ?? 0) + 1;

        await _employeeCollection.InsertOneAsync(emp);
    }

    public async Task<bool> UpdateAsync(int id, Employee updatedEmp)
    {
        var result = await _employeeCollection.ReplaceOneAsync(emp => emp.Id == id, updatedEmp);
        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var result = await _employeeCollection.DeleteOneAsync(emp => emp.Id == id);
        return result.DeletedCount > 0;
    }
}
