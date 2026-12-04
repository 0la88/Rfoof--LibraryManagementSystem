using Rfoof_1.Models;

namespace Rfoof_1.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
    }
}