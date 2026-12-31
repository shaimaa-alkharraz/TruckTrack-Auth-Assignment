using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repository;
using TruckTrack.Infra.Data;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infra.Repository
{
    public class UserRepository(AppDbContext db) : IUserRepository
    {
        public Task<bool> RoleExistsAsync(
            int roleId,
            CancellationToken cancellationToken = default)
        {
            return db.Roles.AnyAsync(role => role.Id == roleId, cancellationToken);
        }

        public async Task<(List<User> Items, int TotalCount)> GetListAsync(
            UserListQuery query,
            CancellationToken cancellationToken = default)
        {
            var users = db.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(query.Role))
            {
                users = users.Where(u => u.Role.Name == query.Role);
            }

            if (query.IsActive.HasValue)
            {
                users = users.Where(u => u.IsActive == query.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim()
                    .Replace("!", "!!")
                    .Replace("%", "!%")
                    .Replace("_", "!_");

                var pattern = $"%{search}%";

                users = users.Where(u =>
                    EF.Functions.ILike(u.FullName, pattern, "!") ||
                    EF.Functions.ILike(u.Email, pattern, "!") ||
                    EF.Functions.ILike(u.PhoneNumber, pattern, "!"));
            }

            var totalCount = await users.CountAsync(cancellationToken);
            var offset = ((long)query.Page - 1) * query.PageSize;

            if (offset >= totalCount)
            {
                return ([], totalCount);
            }

            var descending = string.Equals(
                query.SortDir, "desc", StringComparison.OrdinalIgnoreCase);

            IOrderedQueryable<User> SortBy<TKey>(Expression<Func<User, TKey>> field)
            {
                return descending
                    ? users.OrderByDescending(field)
                    : users.OrderBy(field);
            }

            var sorted = query.SortBy?.Trim().ToLowerInvariant() switch
            {
                "id" => SortBy(u => u.Id),
                "email" => SortBy(u => u.Email),
                "phone" or "phonenumber" => SortBy(u => u.PhoneNumber),
                "role" => SortBy(u => u.Role.Name),
                "roleid" => SortBy(u => u.RoleId),
                "isactive" => SortBy(u => u.IsActive),
                _ => SortBy(u => u.FullName)
            };

            var items = await sorted
                .ThenBy(u => u.Id)
                .Skip((int)offset)
                .Take(query.PageSize)
                .Include(u => u.Role)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public Task<List<User>> GetActiveDriversAsync(
    CancellationToken cancellationToken = default)
        {
            return db.Users
                .AsNoTracking()
                .Where(user => user.IsActive && user.Role.Name == "Driver")
                .OrderBy(user => user.FullName)
                .ThenBy(user => user.Id)
                .ToListAsync(cancellationToken);
        }
        public async Task<User?> GetByIdWithRoleAsync(int id, CancellationToken cancellationToken = default)
        {
            return await db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => db.SaveChangesAsync(cancellationToken);

        public Task<User?> GetByEmailAsync(string email)
        {
            return db.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> CreateAsync(User user)
        {
            try
            {
                db.Users.Add(user);
                await db.SaveChangesAsync();
                return user;
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException
                {
                    SqlState: PostgresErrorCodes.UniqueViolation
                })
            {
                throw new ConflictException(
                    "A user with this email already exists.");
            }
        }

        public async Task<List<User>> GetUsersByRoleAsync(string roleName)
        {
            return await db.Users
                .Include(u => u.Role)
                .Where(u => u.Role.Name == roleName && u.IsActive)
                .ToListAsync();

             }
        public Task SaveChangesAsync()
        {
           return db.SaveChangesAsync();
        }
    }
}