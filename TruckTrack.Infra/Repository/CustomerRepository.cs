using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repository;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<Customer> AddAsync(
            Customer customer,
            CancellationToken cancellationToken = default)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync(cancellationToken);

            return customer;
        }

        public async Task<Customer?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _context.Customers.FindAsync(
                new object[] { id },
                cancellationToken);
        }

        public async Task<bool> DeactivateIfNoTripsAsync(
            int customerId,
            CancellationToken cancellationToken = default)
        {
            var affectedRows = await _context.Customers
                .Where(c => c.Id == customerId && !c.Trips.Any())
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(c => c.IsActive, false),
                    cancellationToken);

            return affectedRows > 0;
        }

        public async Task<PagedResult<Customer>> GetListAsync(
            CustomerListQuery query,
            CancellationToken cancellationToken = default)
        {
            var customers = _context.Customers.AsNoTracking();

            if (query.IsActive.HasValue)
            {
                customers = customers.Where(c => c.IsActive == query.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim()
                    .Replace("!", "!!")
                    .Replace("%", "!%")
                    .Replace("_", "!_");

                var pattern = $"%{search}%";

                customers = customers.Where(c =>
                    EF.Functions.ILike(c.Name, pattern, "!") ||
                    EF.Functions.ILike(c.Phone, pattern, "!") ||
                    EF.Functions.ILike(c.Email, pattern, "!"));
            }

            var totalCount = await customers.CountAsync(cancellationToken);
            var offset = ((long)query.Page - 1) * query.PageSize;

            if (offset >= totalCount)
            {
                return new PagedResult<Customer>(
                    [], query.Page, query.PageSize, totalCount);
            }

            var descending = string.Equals(
                query.SortDir, "desc", StringComparison.OrdinalIgnoreCase);

            var sorted = query.SortBy.ToLowerInvariant() switch
            {
                "id" => descending
                    ? customers.OrderByDescending(c => c.Id)
                    : customers.OrderBy(c => c.Id),

                "phone" => descending
                    ? customers.OrderByDescending(c => c.Phone)
                    : customers.OrderBy(c => c.Phone),

                "email" => descending
                    ? customers.OrderByDescending(c => c.Email)
                    : customers.OrderBy(c => c.Email),

                "isactive" => descending
                    ? customers.OrderByDescending(c => c.IsActive)
                    : customers.OrderBy(c => c.IsActive),

                _ => descending
                    ? customers.OrderByDescending(c => c.Name)
                    : customers.OrderBy(c => c.Name)
            };

            var page = await sorted
                .ThenBy(c => c.Id)
                .Skip((int)offset)
                .Take(query.PageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<Customer>(
                page, query.Page, query.PageSize, totalCount);
        }
    }
}
