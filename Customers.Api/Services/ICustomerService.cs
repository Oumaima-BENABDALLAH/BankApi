using Customers.Api.Dtos;
using System.Collections.Generic;

namespace Customers.Api.Services
{
    public interface ICustomerService
    {
           Task < PagedResult<CustomerDto>>  GetAllAsync (int page , int PageSize,   CancellationToken ct);
           Task<CustomerDto?> GetByIdAsync (Guid id,CancellationToken ct);
           Task<CustomerDto> CreateAsync (CreateCustomerRequest request,CancellationToken ct);
           Task<CustomerDto> UpdateAsync (Guid id, UpdateCustomerRequest request,CancellationToken ct);
           Task<bool> DeleteAsync (Guid id , CancellationToken ct);

    }
}
