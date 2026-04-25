using Microsoft.EntityFrameworkCore;
using LoyaltyPointSystem.Backend.Extensions;
using LoyaltyPointSystem.Backend.Features.Rules.V1;
using LoyaltyPointSystem.Backend.Features.Rewards.V1;
using LoyaltyPointSystem.Backend.Features.Redemptions.V1;
using LoyaltyPointSystem.Backend.Features.Systems.V1;
using LoyaltyPointSystem.Backend.Features.Accounts.V1;
using LoyaltyPointSystem.Database.AppDbContext;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MsSqlConnection"))
        .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));
builder.Services.AddErrorMappings();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
        policy.WithOrigins(allowedOrigins ?? [])
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddScoped<IRuleService, RuleService>();
builder.Services.AddScoped<IRewardService, RewardService>();
builder.Services.AddScoped<ISystemService, SystemService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IRedemptionService, RedemptionService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.MapControllers();

app.Run();