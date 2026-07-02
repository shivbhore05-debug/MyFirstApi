using Dapper;
using MyFirstApi.Data;
using MyFirstApi.Entities;
using System.Data;

namespace MyFirstApi.Repositories
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllEmployeesAsync();
        Task<Employee> GetEmployeeByIdAsync(Guid id);
        Task<Employee> GetEmployeeByEmailAsync(string email);
        Task<bool> EmployeeExistsByEmailAsync(string email);
        Task<int> CreateEmployeeAsync(Employee employee);
        Task<int> UpdateEmployeeAsync(Employee employee);
        Task<int> DeleteEmployeeAsync(Guid id);
    }

    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public EmployeeRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            const string sql = @"
                SELECT Id, Name, EmailAddress, Department, Position, DOB, CreatedDate, LastModifiedDate 
                FROM Employees";

            using (var connection = _connectionFactory.CreateConnection())
            {
                var employees = await connection.QueryAsync<Employee>(sql);
                return employees.ToList();
            }
        }

        public async Task<Employee> GetEmployeeByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT Id, Name, EmailAddress, Department, Position, DOB, CreatedDate, LastModifiedDate 
                FROM Employees 
                WHERE Id = @Id";

            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<Employee>(sql, new { Id = id });
            }
        }

        public async Task<Employee> GetEmployeeByEmailAsync(string email)
        {
            const string sql = @"
                SELECT Id, Name, EmailAddress, Department, Position, DOB, CreatedDate, LastModifiedDate 
                FROM Employees 
                WHERE EmailAddress = @Email";

            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<Employee>(sql, new { Email = email });
            }
        }

        public async Task<bool> EmployeeExistsByEmailAsync(string email)
        {
            const string sql = @"
                SELECT COUNT(1) 
                FROM Employees 
                WHERE EmailAddress = @Email";

            using (var connection = _connectionFactory.CreateConnection())
            {
                var count = await connection.ExecuteScalarAsync<int>(sql, new { Email = email });
                return count > 0;
            }
        }

        public async Task<int> CreateEmployeeAsync(Employee employee)
        {
            const string sql = @"
                INSERT INTO Employees (Id, Name, EmailAddress, Department, Position, DOB, CreatedDate, LastModifiedDate) 
                VALUES (@Id, @Name, @EmailAddress, @Department, @Position, @DOB, @CreatedDate, @LastModifiedDate)";

            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.ExecuteAsync(sql, new
                {
                    employee.Id,
                    employee.Name,
                    employee.EmailAddress,
                    employee.Department,
                    employee.Position,
                    employee.DOB,
                    employee.CreatedDate,
                    employee.LastModifiedDate
                });
            }
        }

        public async Task<int> UpdateEmployeeAsync(Employee employee)
        {
            const string sql = @"
                UPDATE Employees 
                SET Name = @Name, 
                    EmailAddress = @EmailAddress, 
                    Department = @Department, 
                    Position = @Position, 
                    DOB = @DOB, 
                    LastModifiedDate = @LastModifiedDate 
                WHERE Id = @Id";

            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.ExecuteAsync(sql, new
                {
                    employee.Id,
                    employee.Name,
                    employee.EmailAddress,
                    employee.Department,
                    employee.Position,
                    employee.DOB,
                    employee.LastModifiedDate
                });
            }
        }

        public async Task<int> DeleteEmployeeAsync(Guid id)
        {
            const string sql = @"
                DELETE FROM Employees 
                WHERE Id = @Id";

            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
