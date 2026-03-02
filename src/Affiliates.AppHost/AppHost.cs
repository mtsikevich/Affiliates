var builder = DistributedApplication.CreateBuilder(args);
var rabbitMq = builder.AddRabbitMQ("rabbit");

builder.AddProject<Projects.Affiliates_Api>("Affiliates-Api")
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq);
builder.AddProject<Projects.Affiliates_Notifications>("Affiliates-Notifications")
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq);

builder.Build().Run();