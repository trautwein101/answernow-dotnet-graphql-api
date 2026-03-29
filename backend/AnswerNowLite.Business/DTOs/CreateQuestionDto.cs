namespace AnswerNowLite.Business.DTOs
{
    public class CreateQuestionDto
    {
        public string Title { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

        public int UserId { get; set; }

    }
}
