using Enterprise.Logging.Abstractions;
using Enterprise.Logging.Models;
using Enterprise.Logging.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var loggingOptions = builder.Configuration.GetSection("Logging").Get<LoggingOptions>() ?? new LoggingOptions();


builder.Services.AddSingleton(loggingOptions);

builder.Services.AddSingleton<IEnterpriseLogger, EnterpriseLogger>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});


var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();