# AnswerNow - .NET GraphQL API

This project is a production-style backend built with:

- .NET 8 / .NET 10
- GraphQL (Hot Chocolate)
- Entity Framework Core
- PostgreSQL
- Layered Architecture (API / Business / Data)

## Features

- Full CRUD for Questions
- DTO-based service layer
- Repository pattern with EF Core
- Custom exception handling
- GraphQL error filtering
- Logging via ILogger

## Architecture

- **Api** → GraphQL endpoints
- **Business** → DTOs, Services, business logic
- **Data** → Entities, DbContext, Repositories

## Example Queries

### Get Questions
```graphql
query {
  questions {
    id
    title
    body
  }
}


### Create Questions
```graphql
mutation {
  createQuestion(
    input: {
      title: "What is GraphQL?"
      body: "Explain resolvers"
      userId: 1
    }
  ) {
    id
    title
  }
}


### Update Questions
mutation {
  updateQuestion(
    input: {
      id: 1
      title: "Updated title"
      body: "Updated body"
    }
  ) {
    id
    title
    body
  }
}

### Delete Questions
mutation {
  deleteQuestion(id: 1)
}


