using AnswerNowLite.Data.Entities;

namespace AnswerNowLite.Data.Repositories
{
    public interface IQuestionRepository
    {
        Task<List<QuestionEntity>> GetAllAsync();
        Task<QuestionEntity?> GetByIdAsync(int id);
        Task<QuestionEntity> CreateAsync(QuestionEntity question);
        Task<QuestionEntity> UpdateAsync(QuestionEntity question);
        Task<bool> DeleteAsync(int id);

    }
}
