using Sequis.API.Middleware;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Sequis.Domain.Entities;
using Sequis.Infrastructure.Persistence;
using Sequis.Infrastructure.Services;
var builder=WebApplication.CreateBuilder(args);
var jwtKey=builder.Configuration["Jwt:SigningKey"];
if(string.IsNullOrWhiteSpace(jwtKey)||Encoding.UTF8.GetByteCount(jwtKey)<32)throw new InvalidOperationException("Jwt:SigningKey must be configured and at least 32 bytes.");
builder.Services.AddControllers();builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o=>{o.SwaggerDoc("v1",new OpenApiInfo{Title="Sequis Insurance Application API",Version="v1"});o.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme{In=ParameterLocation.Header,Name="Authorization",Type=SecuritySchemeType.Http,Scheme="bearer",BearerFormat="JWT",Description="Enter access token"});o.AddSecurityRequirement(new OpenApiSecurityRequirement{{new OpenApiSecurityScheme{Reference=new OpenApiReference{Type=ReferenceType.SecurityScheme,Id="Bearer"}},Array.Empty<string>()}});});
builder.Services.AddDbContext<AppDbContext>(o=>o.UseNpgsql(builder.Configuration.GetConnectionString("Default"), npgsql=>npgsql.UseSnakeCaseNamingConvention()));
builder.Services.AddScoped<PasswordHasher<AppUser>>();builder.Services.AddScoped<TokenService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>{o.TokenValidationParameters=new TokenValidationParameters{ValidateIssuer=true,ValidIssuer=builder.Configuration["Jwt:Issuer"],ValidateAudience=true,ValidAudience=builder.Configuration["Jwt:Audience"],ValidateIssuerSigningKey=true,IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),ValidateLifetime=true,ClockSkew=TimeSpan.Zero};o.Events=new JwtBearerEvents{OnTokenValidated=ctx=>{if(ctx.Principal?.FindFirst("token_type")?.Value!="access")ctx.Fail("Access token required");return Task.CompletedTask;}};});
builder.Services.AddAuthorization();builder.Services.AddRateLimiter(o=>{o.RejectionStatusCode=429;o.AddPolicy("auth",ctx=>RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString()??"unknown",_=>new FixedWindowRateLimiterOptions{PermitLimit=10,Window=TimeSpan.FromMinutes(1),QueueLimit=0}));});
builder.Services.AddCors(o=>o.AddPolicy("frontend",p=>p.WithOrigins(builder.Configuration["Frontend:Origin"]??"http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
var app=builder.Build();
using(var scope=app.Services.CreateScope()){var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();await db.Database.EnsureCreatedAsync();}
app.UseMiddleware<ProblemDetailsMiddleware>();app.UseRouting();app.UseRateLimiter();app.UseCors("frontend");app.UseAuthentication();app.UseAuthorization();app.UseSwagger();app.UseSwaggerUI();app.MapControllers();app.Run();
public partial class Program { }
