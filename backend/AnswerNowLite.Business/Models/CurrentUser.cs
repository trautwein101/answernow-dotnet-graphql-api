using AnswerNowLite.Data.Enums;

namespace AnswerNowLite.Business.Models
{
    public class CurrentUser
    {

        public bool IsAuthenticated { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public UserRole? Role { get; set; }

        public bool IsAdmin => Role == UserRole.Admin;


    }
}
