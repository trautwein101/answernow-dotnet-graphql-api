using AnswerNowLite.Business.DTOs;
using AnswerNowLite.Data.Entities;
using AnswerNowLite.Data.Repositories;
using Microsoft.Extensions.Logging;
using AnswerNowLite.Business.Exceptions;

namespace AnswerNowLite.Business.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly IQuestionRepository _questionRepository;
        private readonly ILogger<QuestionService> _logger;

        public QuestionService(IQuestionRepository questionRepository, ILogger<QuestionService> logger)
        {
            _questionRepository = questionRepository;
            _logger = logger;
        }

        public async Task<List<QuestionDto>> GetQuestionsAsync()
        {
            var questions = await _questionRepository.GetAllAsync();
            return questions.Select(MapToDto).ToList();
        }

       public async Task<QuestionDto?> GetByIdAsync(int id)
        {

            var question = await _questionRepository.GetByIdAsync(id);

            if (question == null)
            {
                _logger.LogWarning("Question not found. QuestionId={QuestionId}", id);
                throw new NotFoundAppException($"Question {id} was not found.");
            }

            return MapToDto(question);

        }


        public async Task<QuestionDto> UpdateQuestionAsync(UpdateQuestionDto input)
        {

            var question = await _questionRepository.GetByIdAsync(input.Id);

            if (question == null)
            {
                _logger.LogWarning("Question not found. QuestionId={QuestionId}", input.Id);
                throw new NotFoundAppException($"Question {input.Id} was not found.");
            }

            question.Title = input.Title;
            question.Body = input.Body;
            question.DateUpdated = DateTime.UtcNow;

            var updated = await _questionRepository.UpdateAsync(question);

            return MapToDto(updated);

        }

        public async Task<bool> DeleteQuestionAsync(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);

            if (question == null)
            {
                _logger.LogWarning("Delete failed. Question not found. QuestionId={QuestionId}", id);
                throw new NotFoundAppException($"Question {id} was not found.");
            }

            await _questionRepository.DeleteAsync(question.Id);

            return true;
        }


        public async Task<QuestionDto> CreateQuestionAsync(CreateQuestionDto input)
        {
            var question = new QuestionEntity
            {
                Title = input.Title,
                Body = input.Body,
                UserId = input.UserId,
                IsFlagged = false,
                IsDeleted = false,
                DateCreated = DateTime.UtcNow,
                DateUpdated = DateTime.UtcNow
            };

            var createdQuestion = await _questionRepository.CreateAsync(question);

            return MapToDto(createdQuestion);

        }





        private static QuestionDto MapToDto(QuestionEntity question)
        {
            return new QuestionDto
            {
                Id = question.Id,
                Title = question.Title,
                Body = question.Body,
                UserId = question.UserId,
                IsFlagged = question.IsFlagged,
                IsDeleted = question.IsDeleted,
                DateCreated = question.DateCreated,
                DateUpdated = question.DateUpdated
            };
        }

    }
}
