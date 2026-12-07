using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var userName = builder.AddParameter("rabbitmq-username","admin");
var password = builder.AddParameter("rabbitmq-password","1234", secret: true);

var rabbitMQ = builder.AddRabbitMQ("rabbitMq", userName, password)
    .WithManagementPlugin()
    .WithLifetime(ContainerLifetime.Persistent);

builder.AddProject<WolverineRabbitMQ_API>("webapi")
    .WithReference(rabbitMQ)
    .WaitFor(rabbitMQ);

builder.Build().Run();
