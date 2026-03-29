using AnswerNowLite.Api.GraphQL.Inputs;
using AnswerNowLite.Business.DTOs;
using AnswerNowLite.Business.Services;

namespace AnswerNowLite.Api.GraphQL.Mutations
{
    public class Mutation
    {
      public async Task<QuestionDto> CreateQuestion(
          CreateQuestionInput input,
          [Service] IQuestionService questionService)
        {

            var dto = new CreateQuestionDto
            {
                Title = input.Title,
                Body = input.Body,
                UserId = input.UserId
            };

            return await questionService.CreateQuestionAsync(dto);
        }


        public async Task<QuestionDto> UpdateQuestion(
            UpdateQuestionInput input,
            [Service] IQuestionService questionService)
        {
            var dto = new UpdateQuestionDto
            {
                Id = input.Id,
                Title = input.Title,
                Body = input.Body
            };

            return await questionService.UpdateQuestionAsync(dto);
        }


        public async Task<bool> DeleteQuestion(
            int id,
            [Service] IQuestionService questionService)
        {
            return await questionService.DeleteQuestionAsync(id);
        }

    }
}
