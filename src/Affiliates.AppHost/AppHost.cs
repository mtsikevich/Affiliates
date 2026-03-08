var builder = DistributedApplication.CreateBuilder(args);

var rabbitMqUser = builder.AddParameter("username", secret: true);
var rabbitMqPassword = builder.AddParameter("password", secret: true);
var rabbitMq = builder.AddRabbitMQ("rabbit", rabbitMqUser, rabbitMqPassword)
    .WithManagementPlugin();

builder.AddProject<Projects.Affiliates_Api>("Affiliates-Api")
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq);
builder.AddProject<Projects.Affiliates_Notifications>("Affiliates-Notifications")
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq);

builder.Build().Run();