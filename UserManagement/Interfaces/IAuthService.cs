using System.Threading;
using System.Threading.Tasks;
using UserManagement.Responses;

namespace UserManagement.Interfaces
{
    public interface IAuthService
    {
        Task<TokenResponse> LoginAsync(string usernameOrEmail, string password, CancellationToken ct);
        Task<TokenResponse> RefreshAsync(string refreshToken, CancellationToken ct);
    }
}
