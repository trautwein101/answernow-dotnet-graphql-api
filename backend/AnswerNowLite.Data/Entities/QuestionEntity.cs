
namespace AnswerNowLite.Data.Entities
{
    public class QuestionEntity
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

        public int UserId { get; set; }

        public bool IsFlagged { get; set; } = false;

        public bool IsDeleted { get; set; } = false;

        public DateTime DateCreated { get; set; }

        public DateTime DateUpdated { get; set; }

        public UserEntity? User { get; set; }

    }
}
