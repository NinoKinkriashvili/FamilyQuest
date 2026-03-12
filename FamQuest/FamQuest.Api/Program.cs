using FamQuest.Infrastructure;
using FamQuest.Core.Application;

var builder = WebApplication.CreateBuilder(args);

// შრეების რეგისტრაცია
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
