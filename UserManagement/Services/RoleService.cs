using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Entities;
using UserManagement.Interfaces;
using UserManagement.Requests;

namespace UserManagement.Services
{
    public class RoleService : IRoleService
    {
        private readonly AppDbContext _db;
        public RoleService(AppDbContext db) { _db = db; }

        public async Task<Role> CreateAsync(RoleCreateRequest dto, CancellationToken ct)
        {
            var role = new Role { Id = Guid.NewGuid(), Name = dto.Name.Trim(), Description = dto.Description };
            _db.Roles.Add(role);
            await _db.SaveChangesAsync(ct);
            return role;
        }

        public Task<Role?> GetAsync(Guid id, CancellationToken ct) => _db.Roles.FindAsync(id).AsTask();

        public async Task<IEnumerable<Role>> ListAsync(CancellationToken ct) =>
            await _db.Roles.OrderBy(r => r.Name).ToListAsync(ct);

        public async Task<Role> UpdateAsync(Guid id, RoleUpdateRequest dto, CancellationToken ct)
        {
            var role = await _db.Roles.FindAsync(id) ?? throw new KeyNotFoundException("Role not found");
            role.Description = dto.Description;
            await _db.SaveChangesAsync(ct);
            return role;
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct)
        {
            var role = await _db.Roles.FindAsync(id);
            if (role is null) return;
            _db.Roles.Remove(role);
            await _db.SaveChangesAsync(ct);
        }
    }
}
