using Books;
using GraphQLDemo;
using GraphQLDemo.GraphQL;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services
    .AddSingleton(new List<Book>
    {
        new Book { Id = 1, Title = "The Hobbit", Author = "J.R.R. Tolkien" },
        new Book { Id = 2, Title = "1984", Author = "George Orwell" }
    })  // Shared in-memory list for demo
    .AddGraphQLServer()
    .AddQueryType<BookQuery>()
    .AddMutationType<BookMutation>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGraphQL("/graphql");

app.Run();
