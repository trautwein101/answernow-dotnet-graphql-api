namespace AnswerNowLite.Api.GraphQL.Inputs
{
    public class CreateQuestionInput
    {
        public string Title { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

        public int UserId { get; set; }

    }
}
