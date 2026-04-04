using AnswerNowLite.Api.GraphQL.ErrorHandling;
using AnswerNowLite.Api.GraphQL.Mutations;
using AnswerNowLite.Api.GraphQL.Queries;
using AnswerNowLite.Api.Services;
using AnswerNowLite.Business.Services;
using AnswerNowLite.Data.Context;
using AnswerNowLite.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Negotiate;

var builder = WebApplication.CreateBuilder(args);

//Authentication
builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
    .AddNegotiate();
builder.Services.AddAuthorization();


//CORS
//GraphQL usually uses POST, and preflight requests often use OPTIONS, so this is important.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularUi", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
}
);


//PostgresSQL
builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

//GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>();

builder.Services.AddErrorFilter<GraphQLErrorFilter>();

builder.Services.AddHttpContextAccessor();

// repositories
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

//Services
builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();


var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();

app.UseCors("AngularUi");


app.MapGet("/debug-user", (HttpContext httpContext) =>
{
    return Results.Json(new
    {
        IsAuthenticated = httpContext.User?.Identity?.IsAuthenticated,
        Name = httpContext.User?.Identity?.Name,
        AuthenticationType = httpContext.User?.Identity?.AuthenticationType
    });
});


app.MapGraphQL();

app.Run();

