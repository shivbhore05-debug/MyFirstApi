using Dapper;
using MyFirstApi.Data;
using MYFirstApi.Entity;
using System.Data;

namespace MyFirstApi.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetUserByEmailAsync(string email);
        Task<bool> UserExistsByEmailAsync(string email);
        Task<int> CreateUserAsync(User user);
        Task<int> UpdateUserAsync(User user);
    }

    public class UserRepository : IUserRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UserRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            const string sql = @"
                SELECT Id, Name, Email, Password 
                FROM AccountUsers 
                WHERE Email = @Email";

            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
            }
        }

        public async Task<bool> UserExistsByEmailAsync(string email)
        {
            const string sql = @"
                SELECT COUNT(1) 
                FROM AccountUsers 
                WHERE Email = @Email";

            using (var connection = _connectionFactory.CreateConnection())
            {
                var count = await connection.ExecuteScalarAsync<int>(sql, new { Email = email });
                return count > 0;
            }
        }

        public async Task<int> CreateUserAsync(User user)
        {
            const string sql = @"
                INSERT INTO AccountUsers (Id, Name, Email, Password) 
                VALUES (@Id, @Name, @Email, @Password)";

            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.ExecuteAsync(sql, new
                {
                    user.Id,
                    user.Name,
                    user.Email,
                    user.Password
                });
            }
        }

        public async Task<int> UpdateUserAsync(User user)
        {
            const string sql = @"
                UPDATE AccountUsers 
                SET Name = @Name, Email = @Email, Password = @Password 
                WHERE Id = @Id";

            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.ExecuteAsync(sql, new
                {
                    user.Id,
                    user.Name,
                    user.Email,
                    user.Password
                });
            }
        }
    }
}
