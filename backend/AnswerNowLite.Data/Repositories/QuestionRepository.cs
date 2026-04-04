using AnswerNowLite.Data.Context;
using AnswerNowLite.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AnswerNowLite.Data.Repositories
{
    public class QuestionRepository : IQuestionRepository
    {

        private readonly AppDbContext _dbContext;

        public QuestionRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<QuestionEntity>> GetAllAsync()
        {

            var cutoffDate = DateTime.UtcNow.AddDays(-90);

            return await _dbContext.Questions
                .AsNoTracking()
                .Include(q => q.User)
                .Where(q => !q.IsDeleted && q.DateCreated >= cutoffDate)
                .OrderByDescending(q => q.DateCreated)
                .ToListAsync();
        }


        public async Task<QuestionEntity?> GetByIdAsync(int id)
        {
            return await _dbContext.Questions
                    .AsNoTracking()
                    .FirstOrDefaultAsync(q => q.Id == id);

        }


        public async Task<QuestionEntity> CreateAsync(QuestionEntity question)
        {
            _dbContext.Questions.Add(question);

            await _dbContext.SaveChangesAsync();

            return question;

        }


        public async Task<QuestionEntity> UpdateAsync(QuestionEntity question)
        {
            _dbContext.Questions.Update(question);
            await _dbContext.SaveChangesAsync();

            return question;

        }
        public async Task<bool> DeleteAsync(int id)
        {
           var question = await _dbContext.Questions
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null)
                throw new Exception("Question not found");

            question.IsDeleted = true;
            question.DateUpdated = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public IQueryable<QuestionEntity> GetQueryable()
        {
            return _dbContext.Questions
                .AsNoTracking()
                .Include(q => q.User)
                .AsQueryable();
        }

    }
}
