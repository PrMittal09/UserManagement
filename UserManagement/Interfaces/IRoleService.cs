using UserManagement.Entities;
using UserManagement.Requests;

namespace UserManagement.Interfaces
{
    public interface IRoleService
    {
        Task<Role> CreateAsync(RoleCreateRequest dto, CancellationToken ct);
        Task<Role?> GetAsync(Guid id, CancellationToken ct);
        Task<IEnumerable<Role>> ListAsync(CancellationToken ct);
        Task<Role> UpdateAsync(Guid id, RoleUpdateRequest dto, CancellationToken ct);
        Task DeleteAsync(Guid id, CancellationToken ct);
    }
}
