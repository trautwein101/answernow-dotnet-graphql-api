namespace AnswerNowLite.Api.GraphQL.Types
{
    public class MeType
    {
        public bool IsAuthenticated { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public string? Role { get; set; }
        public bool IsAdmin { get; set; }
    }

}
