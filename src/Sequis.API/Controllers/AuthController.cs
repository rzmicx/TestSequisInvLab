using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Sequis.Application.DTOs;
using Sequis.Domain.Entities;
using Sequis.Infrastructure.Persistence;
using Sequis.Infrastructure.Services;
namespace Sequis.API.Controllers;
[ApiController,Route("api/auth")]
public class AuthController(AppDbContext db,PasswordHasher<AppUser> hasher,TokenService tokens,IConfiguration config):ControllerBase
{
 [HttpPost("register"), EnableRateLimiting("auth")]
 public async Task<IActionResult> Register(RegisterRequest request)
 {
  if(!ModelState.IsValid) return ValidationProblem(ModelState);
  if(!Regex.IsMatch(request.Password,"^(?=.*[A-Za-z])(?=.*\\d).{8,128}$")){ModelState.AddModelError("password","Password must contain at least one letter and one digit.");return ValidationProblem(ModelState);}
  var normalized=request.Username.ToLowerInvariant();
  if(await db.Users.AnyAsync(x=>x.Username.ToLower()==normalized)) return Conflict(new ProblemDetails{Title="Username already exists",Status=409});
  var user=new AppUser{Username=normalized}; user.PasswordHash=hasher.HashPassword(user,request.Password);
  db.Users.Add(user); await db.SaveChangesAsync(); return StatusCode(201,new UserResponse(user.Id,user.Username));
 }
 [HttpPost("login"), EnableRateLimiting("auth")]
 public async Task<IActionResult> Login(LoginRequest request)
 {
  var user=await db.Users.SingleOrDefaultAsync(x=>x.Username.ToLower()==request.Username.ToLower());
  if(user is null || hasher.VerifyHashedPassword(user,user.PasswordHash,request.Password)==PasswordVerificationResult.Failed) return Unauthorized(new ProblemDetails{Title="Invalid username or password",Status=401});
  return Ok(await Issue(user));
 }
 [HttpPost("refresh")]
 public async Task<IActionResult> Refresh(RefreshRequest request)
 {
  var hash=tokens.HashToken(request.RefreshToken); var stored=await db.RefreshTokens.Include(x=>x.User).SingleOrDefaultAsync(x=>x.TokenHash==hash);
  if(stored is null) return Unauthorized();
  if(!stored.IsActive){var all=await db.RefreshTokens.Where(x=>x.UserId==stored.UserId && x.RevokedAt==null).ToListAsync(); all.ForEach(x=>x.RevokedAt=DateTime.UtcNow); await db.SaveChangesAsync(); return Unauthorized();}
  stored.RevokedAt=DateTime.UtcNow; await db.SaveChangesAsync(); return Ok(await Issue(stored.User!));
 }
 [HttpPost("logout"),Microsoft.AspNetCore.Authorization.Authorize]
 public async Task<IActionResult> Logout(RefreshRequest request)
 {
  var hash=tokens.HashToken(request.RefreshToken); var token=await db.RefreshTokens.SingleOrDefaultAsync(x=>x.TokenHash==hash);
  if(token is not null && token.RevokedAt is null){token.RevokedAt=DateTime.UtcNow;await db.SaveChangesAsync();} return NoContent();
 }
 private async Task<TokenResponse> Issue(AppUser user)
 {
  var refresh=tokens.CreateRefreshToken(); db.RefreshTokens.Add(new RefreshToken{UserId=user.Id,TokenHash=tokens.HashToken(refresh),ExpiresAt=DateTime.UtcNow.AddDays(7)}); await db.SaveChangesAsync();
  return new TokenResponse(tokens.CreateAccessToken(user),refresh,DateTime.UtcNow.AddMinutes(15));
 }
}
