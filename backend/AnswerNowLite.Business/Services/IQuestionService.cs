using AnswerNowLite.Business.DTOs;

namespace AnswerNowLite.Business.Services
{
    public interface IQuestionService
    {
        Task<List<QuestionDto>> GetQuestionsAsync();

        Task<QuestionDto?> GetByIdAsync(int id);

        Task<QuestionDto> CreateQuestionAsync(CreateQuestionDto input);

        Task<QuestionDto> UpdateQuestionAsync(UpdateQuestionDto input);

        Task<bool> DeleteQuestionAsync(int id);

        Task<PagedResult<QuestionDto>> GetPagedQuestionsAsync(int pageNumber, int pageSize);

    }
}