using Tasks;
using TaskMutations;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services
    .AddSingleton(new List<Tasks.Task>
    {
        new Tasks.Task { Id = 1, Title = "Write a blog post", IsCompleted = false },
        new Tasks.Task { Id = 2, Title = "Read a book", IsCompleted = true }
    })  // Shared in-memory list for demo
    .AddGraphQLServer()
    .AddQueryType<TaskQuery>()
    .AddMutationType<TaskMutation>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGraphQL("/graphql");

app.Run();
