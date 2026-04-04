using AnswerNowLite.Business.DTOs;
using AnswerNowLite.Business.Exceptions;
using AnswerNowLite.Business.Models;
using AnswerNowLite.Data.Entities;
using AnswerNowLite.Data.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace AnswerNowLite.Business.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly IQuestionRepository _questionRepository;
        private readonly ILogger<QuestionService> _logger;
        private readonly ICurrentUserService _currentUserService;

        public QuestionService(
            IQuestionRepository questionRepository, 
            ILogger<QuestionService> logger,
            ICurrentUserService currentUserService)
        {
            _questionRepository = questionRepository;
            _logger = logger;
            _currentUserService = currentUserService;
        }

        public async Task<List<QuestionDto>> GetQuestionsAsync()
        {
            var questions = await _questionRepository.GetAllAsync();
            var currentUser = await _currentUserService.GetAsync();
            return questions.Select(q => MapToDto(q, currentUser)).ToList();
        }

       public async Task<QuestionDto?> GetByIdAsync(int id)
        {

            var question = await _questionRepository.GetByIdAsync(id);

            if (question == null)
            {
                _logger.LogWarning("Question not found. QuestionId={QuestionId}", id);
                throw new NotFoundAppException($"Question {id} was not found.");
            }

            var currentUser = await _currentUserService.GetAsync();
            return MapToDto(question, currentUser);

        }


        public async Task<QuestionDto> UpdateQuestionAsync(UpdateQuestionDto input)
        {

            var question = await _questionRepository.GetByIdAsync(input.Id);

            if (question == null)
            {
                _logger.LogWarning("Question not found. QuestionId={QuestionId}", input.Id);
                throw new NotFoundAppException($"Question {input.Id} was not found.");
            }

            var currentUser = await _currentUserService.GetAsync();

            if (!currentUser.IsAuthenticated || !currentUser.UserId.HasValue)
            {
                throw new UnauthorizedAccessException("User must be logged in.");
            }

            var isOwner = question.UserId == currentUser.UserId.Value;
            var isAdmin = currentUser.IsAdmin;

            if (!isOwner && !isAdmin)
            {
                throw new UnauthorizedAccessException("You are not allowed to edit this question.");
            }

            question.Title = input.Title;
            question.Body = input.Body;
            question.DateUpdated = DateTime.UtcNow;

            var updated = await _questionRepository.UpdateAsync(question);

            return MapToDto(updated, currentUser);

        }


        public async Task<bool> DeleteQuestionAsync(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);

            if (question == null)
            {
                _logger.LogWarning("Delete failed. Question not found. QuestionId={QuestionId}", id);
                throw new NotFoundAppException($"Question {id} was not found.");
            }

            var currentUser = await _currentUserService.GetAsync();

            if (!currentUser.IsAuthenticated || !currentUser.UserId.HasValue)
            {
                throw new UnauthorizedAccessException("User must be logged in.");
            }

            var isOwner = question.UserId == currentUser.UserId.Value;
            var isAdmin = currentUser.IsAdmin;

            if (!isOwner && !isAdmin)
            {
                throw new UnauthorizedAccessException("You are not allowed to delete this question.");
            }

            await _questionRepository.DeleteAsync(question.Id);

            return true;
        }


        public async Task<QuestionDto> CreateQuestionAsync(CreateQuestionDto input)
        {
            var currentUser = await _currentUserService.GetAsync();

            if (!currentUser.IsAuthenticated || !currentUser.UserId.HasValue)
            {
                throw new UnauthorizedAccessException("User must be logged in.");
            }

            var question = new QuestionEntity
            {
                Title = input.Title,
                Body = input.Body,
                UserId = currentUser.UserId.Value,
                IsFlagged = false,
                IsDeleted = false,
                DateCreated = DateTime.UtcNow,
                DateUpdated = DateTime.UtcNow
            };

            var createdQuestion = await _questionRepository.CreateAsync(question);

            return MapToDto(createdQuestion, currentUser);

        }


        public async Task<PagedResult<QuestionDto>> GetPagedQuestionsAsync(int pageNumber, int pageSize)
        {
            var query = _questionRepository.GetQueryable();

            var filteredQuery = query
                .Where(q => !q.IsDeleted)
                .OrderByDescending(q => q.DateCreated);

            var totalCount = await filteredQuery.CountAsync();

            var items = await filteredQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var currentUser = await _currentUserService.GetAsync();
            var mapped = items.Select(q => MapToDto(q, currentUser)).ToList();

            return new PagedResult<QuestionDto>
            {
                Items = mapped,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }



        private QuestionDto MapToDto(QuestionEntity question, CurrentUser currentUser)
        {

            var isOwner = currentUser.UserId.HasValue && question.UserId == currentUser.UserId.Value;
            var isAdmin = currentUser.IsAdmin;

            return new QuestionDto
            {
                Id = question.Id,
                Title = question.Title,
                Body = question.Body,
                UserId = question.UserId,
                IsFlagged = question.IsFlagged,
                IsDeleted = question.IsDeleted,
                DateCreated = question.DateCreated,
                DateUpdated = question.DateUpdated,

                CanEdit = isOwner || isAdmin,
                CanDelete = isOwner || isAdmin,
                OwnerUserName = question.User?.UserName
            };
        }


    }
}
