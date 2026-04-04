using AnswerNowLite.Data.Context;
using AnswerNowLite.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AnswerNowLite.Data.Repositories
{
    public class UserRepository : IUserRepository 
    {
        private readonly AppDbContext _dbContext;

        public UserRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<UserEntity?> GetByUserNameAsync(string userName)
        {
            return await _dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserName == userName && u.IsActive);
        }


    }
}
