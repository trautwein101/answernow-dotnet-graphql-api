using AnswerNowLite.Api.GraphQL.Types;
using AnswerNowLite.Business.Services;
using AnswerNowLite.Business.DTOs;

namespace AnswerNowLite.Api.GraphQL.Queries
{
    public class Query
    {

        //resolver
        public async Task<MeType> Me([Service] ICurrentUserService currentUserService)
        {
            var currentUser = await currentUserService.GetAsync();

            return new MeType
            {
                IsAuthenticated = currentUser.IsAuthenticated,
                UserId = currentUser.UserId,
                UserName = currentUser.UserName,
                Role = currentUser.Role?.ToString(),
                IsAdmin = currentUser.IsAdmin
            };
        }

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

        public async Task<PagedResult<QuestionDto>> GetQuestionsPaged(
                int pageNumber,
                int pageSize,
                [Service] IQuestionService questionService)
        {
            return await questionService.GetPagedQuestionsAsync(pageNumber, pageSize);
        }


    }
}
