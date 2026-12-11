using MassTransit;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Shipping.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddAuthorization();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection is missing.");

builder.Services.AddDbContext<ShippingDbContext>(options => options.UseSqlServer(connectionString));

var rabbitMq = builder.Configuration.GetSection("RabbitMQ");

var rabbitHost = rabbitMq["Host"] ?? throw new InvalidOperationException("RabbitMQ Host missing.");

var rabbitVirtualHost = rabbitMq["VirtualHost"] ?? "/";

var rabbitUsername = rabbitMq["Username"] ?? throw new InvalidOperationException("RabbitMQ Username missing.");

var rabbitPassword = rabbitMq["Password"] ?? throw new InvalidOperationException("RabbitMQ Password missing.");

builder.Services.AddMassTransit(x =>
{
    x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("shipping", false));

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitHost, rabbitVirtualHost, h =>
        {
            h.Username(rabbitUsername);
            h.Password(rabbitPassword);
        });

        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.DarkMode = true;
        //options.Theme = ScalarTheme.Mars;
        options.WithTheme(ScalarTheme.DeepSpace);
        options.WithTitle("Shipping Service");
        options.DefaultHttpClient = new();
        options.WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
        options.WithSearchHotKey("k");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
