using Comments.Server.Interfaces;
using Comments.Server.Services;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var factory = new ConnectionFactory
{
    HostName = "20.165.190.64",
    Port = 5672,
    UserName = "Lloyder",
    Password = "f2BpA24SpVF@@Qe",
    VirtualHost = "/"
};

var connection = await factory.CreateConnectionAsync();

builder.Services.AddSingleton<IConnection>(connection);

builder.Services.AddSingleton<RabbitMqPublisher>();

builder.Services.AddHostedService<RabbitMqConsumer>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ICommentService, CommentService>(); 
builder.Services.AddMemoryCache(); 
builder.Services.AddScoped<CaptchaService>();
builder.Services.AddScoped<FileService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
