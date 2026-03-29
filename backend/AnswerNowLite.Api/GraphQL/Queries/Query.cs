using AnswerNowLite.Business.Services;
using AnswerNowLite.Business.DTOs;


namespace AnswerNowLite.Api.GraphQL.Queries
{
    public class Query
    {

        //resolver
        public async Task<List<QuestionDto>> GetQuestions(
            [Service] IQuestionService questionService)
        {
            return await questionService.GetQuestionsAsync();
        }

        public async Task<QuestionDto?> GetQuestionById(
            int id,
            [Service] IQuestionService questionService)
        {
            return await questionService.GetByIdAsync(id);
        }

    }
}
