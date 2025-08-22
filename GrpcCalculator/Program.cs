using Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<CalculatorService>();
app.MapGet("/", () => "Calculator gRPC Service is running! Use a gRPC client to test the endpoints.");
app.Run();
