using AnswerNowLite.Business.Exceptions;
using HotChocolate;

namespace AnswerNowLite.Api.GraphQL.ErrorHandling
{
    public class GraphQLErrorFilter : IErrorFilter
    {
        public IError OnError(IError error)
        {
            if (error.Exception is NotFoundAppException ex)
            {
                return error
                    .WithMessage(ex.Message)
                    .WithCode("NOT_FOUND");
            }

            return error;
        }
    }
}