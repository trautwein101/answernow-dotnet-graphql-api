using AnswerNowLite.Data.Entities;

namespace AnswerNowLite.Data.Repositories
{
    public interface IUserRepository
    {
        Task<UserEntity?> GetByUserNameAsync(string userName);
    }
}
