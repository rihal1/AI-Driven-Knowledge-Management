using Claudia;
using KnowledgeNoteServiceApi.Repositories;
using KnowledgeNoteServiceApi.Services;
using KnowledgeServiceApi.MiddleWares;
using KnowledgeServiceApi.Repositories;
using KnowledgeServiceApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();
// Add services to the container.
builder.Services.AddHealthChecks();
var isDevelopmentEnv = builder.Environment.IsDevelopment();
builder.Services.AddControllers();
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
options.SwaggerDoc("v1", new()
{
    Version = "v1",
    Title = "KnowledgeNoteServiceApi Api"
}));
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
})

// Adding Jwt Bearer  
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = false
                    //ValidAudience = builder.Configuration["JWT:ValidAudience"],
                    //ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
                    //ValidateIssuerSigningKey = !isDevelopmentEnv,
                    //ClockSkew = TimeSpan.Zero,
                    //IssuerSigningKey = isDevelopmentEnv ? null : new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secret"]))
                };
            });

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SqlServer"));
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireClaim("role", "Admin"));
});
builder.Services.AddScoped<IKnowledgeNoteRepository, KnowledgeNoteRepository>();
builder.Services.AddScoped<IKnowledgeService, KnowledgeService>();
builder.Services.AddSingleton(sp =>
{
    var apiKey = builder.Configuration["Claude:ApiKey"]
                 ?? throw new InvalidOperationException("Claude API key not configured");

    return new Anthropic { ApiKey = apiKey };
});

builder.Services.AddScoped<ILLMClient, ClaudeClient>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "KnowledgeNoteService Api v1");
    });
}
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapHealthChecks("/api/health");

app.UseEndpoints(endpoints =>
{
    if (app.Environment.IsDevelopment())
    {
        endpoints.MapControllers().AllowAnonymous(); // All controllers in this mapping are anonymous
    }
    else
    {
        endpoints.MapControllers();
    }
});
//app.MapControllers(); 

app.Run();
