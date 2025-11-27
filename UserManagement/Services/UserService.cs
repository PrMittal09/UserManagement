using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Entities;
using UserManagement.Interfaces;
using UserManagement.Requests;

namespace UserManagement.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;

        public UserService(AppDbContext db) { _db = db; }

        public async Task<User> CreateAsync(UserCreateRequest dto, CancellationToken ct)
        {
            var (hash, salt) = AuthService.HashPassword(dto.Password);
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = dto.Username.Trim(),
                Email = dto.Email.Trim().ToLowerInvariant(),
                PasswordHash = hash,
                PasswordSalt = salt,
                CreatedAt = DateTime.UtcNow
            };

            if (dto.RoleIds?.Any() == true)
            {
                var roles = await _db.Roles.Where(r => dto.RoleIds!.Contains(r.Id)).ToListAsync(ct);
                user.UserRoles = roles.Select(r => new UserRole { UserId = user.Id, RoleId = r.Id }).ToList();
            }

            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);
            return user;
        }

        public Task<User?> GetAsync(Guid id, CancellationToken ct) =>
            _db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).FirstOrDefaultAsync(u => u.Id == id, ct);

        public async Task<IEnumerable<User>> ListAsync(int page, int size, CancellationToken ct) =>
            await _db.Users
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * size).Take(size)
                .ToListAsync(ct);

        public async Task<User> UpdateAsync(Guid id, UserUpdateRequest dto, CancellationToken ct)
        {
            var user = await _db.Users.Include(u => u.UserRoles).FirstOrDefaultAsync(u => u.Id == id, ct)
                       ?? throw new KeyNotFoundException("User not found");

            if (!string.IsNullOrWhiteSpace(dto.Email))
                user.Email = dto.Email.Trim().ToLowerInvariant();

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                var (hash, salt) = AuthService.HashPassword(dto.Password);
                user.PasswordHash = hash;
                user.PasswordSalt = salt;
            }

            if (dto.RoleIds != null)
            {
                var existing = _db.UserRoles.Where(ur => ur.UserId == id);
                _db.UserRoles.RemoveRange(existing);
                var roles = await _db.Roles.Where(r => dto.RoleIds.Contains(r.Id)).ToListAsync(ct);
                user.UserRoles = roles.Select(r => new UserRole { UserId = id, RoleId = r.Id }).ToList();
            }

            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            return user;
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct)
        {
            var user = await _db.Users.FindAsync(id);
            if (user is null) return;
            _db.Users.Remove(user);
            await _db.SaveChangesAsync(ct);
        }
    }
}
