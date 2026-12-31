using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Mappings;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Service;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infra.Service
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;
        private readonly IValidator<CreateCustomerDto> _validator;
        private readonly IValidator<CustomerListQuery> _listValidator;

        public CustomerService(
            ICustomerRepository repository,
            IValidator<CreateCustomerDto> validator,
            IValidator<CustomerListQuery> listValidator)
        {
            _repository = repository;
            _validator = validator;
            _listValidator = listValidator;
        }

        public async Task<PagedResult<CustomerDto>> GetListAsync(
            CustomerListQuery query,
            CancellationToken cancellationToken = default)
        {
            await _listValidator.ValidateAndThrowAsync(query, cancellationToken);
            var page = await _repository.GetListAsync(query, cancellationToken);
            var items = page.Items.Select(customer => customer.ToDto()).ToList();

            return new PagedResult<CustomerDto>(items, page.Page, page.PageSize, page.TotalCount);
        }

        public async Task<CustomerDto> CustomerAsync(
            CreateCustomerDto dto,
            CancellationToken cancellationToken = default)
        {
            await _validator.ValidateAndThrowAsync(dto, cancellationToken);

            var customer = new Customer
            {
                Name = dto.Name.Trim(),
                Phone = dto.Phone.Trim(),
                Email = dto.Email.Trim(),
                IsActive = true
            };

            var savedCustomer = await _repository.AddAsync(customer, cancellationToken);
            return savedCustomer.ToDto();
        }

        public async Task<CustomerDto> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var customer = await _repository.GetByIdAsync(id, cancellationToken)
             ?? throw new NotFoundException("Customer not found.");
            return customer.ToDto();
        }

        public async Task<CustomerDto> SetActiveAsync(
            int id,
            UpdateCustomerActiveDto dto,
            CancellationToken cancellationToken = default)
        {
            var customer = await _repository.GetByIdAsync(id, cancellationToken)
             ?? throw new NotFoundException("Customer not found.");

           
            customer.IsActive = dto.IsActive;
            await _repository.SaveChangesAsync(cancellationToken);

            return customer.ToDto();
        }

        public async Task<CustomerDto> UpdateAsync(
            int id,
            CreateCustomerDto dto,
            CancellationToken cancellationToken = default)
        {
            await _validator.ValidateAndThrowAsync(dto, cancellationToken);

            var customer = await _repository.GetByIdAsync(id, cancellationToken)
             ?? throw new NotFoundException("Customer not found.");

           

            customer.Name = dto.Name.Trim();
            customer.Phone = dto.Phone.Trim();
            customer.Email = dto.Email.Trim();

            await _repository.SaveChangesAsync(cancellationToken);

            return customer.ToDto();
        }

        public async Task DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            if (await _repository.DeactivateIfNoTripsAsync(id, cancellationToken))
            {
                return;
            }

            var customer = await _repository.GetByIdAsync(id, cancellationToken);

            if (customer is null)
            {
                throw new NotFoundException("Customer not found.");
            }

            throw new ConflictException("Customer has trips, deactivate it instead.");
        }
    }
}
