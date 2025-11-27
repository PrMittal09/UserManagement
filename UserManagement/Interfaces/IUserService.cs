using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using UserManagement.Entities;
using UserManagement.Requests;
using UserManagement.Responses;

namespace UserManagement.Interfaces
{
    public interface IUserService
    {
        Task<User> CreateAsync(UserCreateRequest dto, CancellationToken ct);
        Task<User?> GetAsync(Guid id, CancellationToken ct);
        Task<IEnumerable<User>> ListAsync(int page, int size, CancellationToken ct);
        Task<User> UpdateAsync(Guid id, UserUpdateRequest dto, CancellationToken ct);
        Task DeleteAsync(Guid id, CancellationToken ct);
    }
}
