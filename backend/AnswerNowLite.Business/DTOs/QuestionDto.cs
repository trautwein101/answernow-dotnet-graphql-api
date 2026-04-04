namespace AnswerNowLite.Business.DTOs
{
    public class QuestionDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

        public int UserId { get; set; }

        public bool IsFlagged { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime DateUpdated { get; set; }

        public bool CanEdit { get; set; }

        public bool CanDelete { get; set; }

        public string? OwnerUserName { get; set; }

    }
}
