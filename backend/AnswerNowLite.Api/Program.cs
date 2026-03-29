using AnswerNowLite.Api.GraphQL.ErrorHandling;
using AnswerNowLite.Api.GraphQL.Mutations;
using AnswerNowLite.Api.GraphQL.Queries;
using AnswerNowLite.Business.Services;
using AnswerNowLite.Data.Context;
using AnswerNowLite.Data.Repositories;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

//PostgresSQL
builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>();

builder.Services.AddErrorFilter<GraphQLErrorFilter>();

builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();

var app = builder.Build();

app.MapGraphQL();

app.Run();

