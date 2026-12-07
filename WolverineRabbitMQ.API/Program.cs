using Microsoft.EntityFrameworkCore;
using Wolverine;
using Wolverine.RabbitMQ;
using WolverineRabbitMQ.API.Interfaces;
using WolverineRabbitMQ.API.Services;
using WolverineRabbitMQ.Application.Users;
using WolverineRabbitMQ.Domain.Models;
using WolverineRabbitMQ.Infrastructure;
using WolverineRabbitMQ.Infrastructure.DBContext;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddInfrastructureServices();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddDbContext<ApplicationDBContext>(conf =>
{
    conf.UseInMemoryDatabase("WalvorineDB");
});

builder.Services
    .AddFluentEmail("ahmetdilli@gmail.com")
    .AddSmtpSender("localhost", 25);


builder.Host.UseWolverine(conf =>
{
    conf.Discovery
    .IncludeAssembly(typeof(User).Assembly)
    .IncludeAssembly(typeof(UserCreateCommand).Assembly);

    conf.ServiceLocationPolicy = JasperFx.CodeGeneration.Model.ServiceLocationPolicy.AllowedButWarn;

    var raabitMqCon = builder.Configuration.GetConnectionString("rabbitMq");
    conf.UseRabbitMq(raabitMqCon!).AutoProvision();

    conf.PublishMessage<UserRegistered>().ToRabbitQueue("create-queu");
    conf.ListenToRabbitQueue("create-queu");

});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(config =>
    {
        config.SwaggerEndpoint("/swagger/v1/swagger.json", "GenericUnitOfWork.API v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
