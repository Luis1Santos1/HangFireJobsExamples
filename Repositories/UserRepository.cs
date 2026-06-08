using Dapper;
using HangFireJobsExamples.Repositories.Interfaces;
using System.Data;

namespace HangFireJobsExamples.Repositories
{
    public class UserRepository(IDbConnection dbConnection) : IUserRepository
    {
        public void UserInsert(string name, string email)
        {
            var sql = @"
                IF NOT EXISTS (
                    SELECT 1 
                    FROM Users 
                    WHERE Email = @Email
                )
                BEGIN
                    INSERT INTO Users (Name, Email) 
                    VALUES (@Name, @Email);
                END
            ";

            dbConnection.Execute(sql, new
            {
                Name = name,
                Email = email
            });
        }
    }
}