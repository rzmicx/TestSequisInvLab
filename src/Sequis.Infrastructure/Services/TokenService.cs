using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Sequis.Application.Interfaces;
using Sequis.Domain.Entities;
namespace Sequis.Infrastructure.Services;
public sealed class TokenService(IConfiguration configuration) : ITokenService
{
 public string CreateAccessToken(AppUser user)
 {
  var keyText=configuration["Jwt:SigningKey"] ?? throw new InvalidOperationException("Jwt:SigningKey is required");
  var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyText));
  var creds=new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
  var claims=new[]{new Claim(JwtRegisteredClaimNames.Sub,user.Id.ToString()),new Claim(JwtRegisteredClaimNames.UniqueName,user.Username),new Claim("token_type","access")};
  return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(configuration["Jwt:Issuer"],configuration["Jwt:Audience"],claims,expires:DateTime.UtcNow.AddMinutes(15),signingCredentials:creds));
 }
 public string CreateRefreshToken()=>Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
 public string HashToken(string token)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
