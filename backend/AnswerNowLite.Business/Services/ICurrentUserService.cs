using AnswerNowLite.Business.Models;

namespace AnswerNowLite.Business.Services
{
    public interface ICurrentUserService
    {
        Task<CurrentUser> GetAsync();
    }
}