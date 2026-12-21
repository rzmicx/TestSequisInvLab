using Sequis.Domain.Entities;
namespace Sequis.Application.Interfaces;
public interface ITokenService { string CreateAccessToken(AppUser user); string CreateRefreshToken(); string HashToken(string token); }
