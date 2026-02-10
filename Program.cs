using GoAI.Api.AI;
using GoAI.Api.Data;
using GoAI.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// 🔥 ADD CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowAnyOrigin();
    });
});

builder.Services.AddControllers();

builder.Services.AddScoped<TripRepository>();
builder.Services.AddScoped<PlannerService>();
builder.Services.AddSingleton<GeminiClient>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// 🔥 USE CORS
app.UseCors("FrontendPolicy");

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
