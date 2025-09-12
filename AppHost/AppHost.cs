var builder = DistributedApplication.CreateBuilder(args);

// Add Auth API
var authApi = builder.AddProject<Projects.Auth_Api>("auth-api");

// Add API Gateway
builder.AddProject<Projects.Auth_ApiGateway>("auth-apigateway");

// Add Auth Notification
builder.AddProject<Projects.Auth_Notification>("auth-notification");

builder.Build().Run();