using Customers.Api.Data;
using Customers.Api.Dtos;
using Customers.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Customers.Api.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;
        public CustomerService(AppDbContext dbContext)
            {
                _context = dbContext; 
            }
        public async  Task<CustomerDto> CreateAsync(CreateCustomerRequest request, CancellationToken ct)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            if(await _context.Customers.AnyAsync(c=> c.Email ==  email,ct))
                  throw new DuplicateWaitObjectException(email);

           var customer = new Customer
           {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = email,

           };
            _context .Customers.Add(customer);
            await _context.SaveChangesAsync(ct);
            return new CustomerDto (customer.Id, customer.FirstName, customer.LastName, customer.Email);
        }

        public async  Task<bool> DeleteAsync(Guid id, CancellationToken ct)
        {
            var customer = await _context.Customers.FirstOrDefaultAsync(c=> c.Id == id , ct);
            if(customer == null) return false;

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync(ct);
            return false;
        }

        public async Task<PagedResult<CustomerDto>> GetAllAsync(int page, int pageSize, CancellationToken ct)
        {
            page = Math.Max(page,1);

            pageSize = Math.Clamp(pageSize, 1,100);

            var query = _context.Customers.AsNoTracking().OrderBy(c => c.LastName).ThenBy(c=> c.Id);
            var total = await query.CountAsync(ct); 
            var items  = await  query
                                 .Skip((page -1) * pageSize)
                                 .Take(pageSize)
                                 .Select(c => new CustomerDto(c.Id, c.FirstName, c.LastName, c.Email))
                                 .ToListAsync(ct);
            return new PagedResult<CustomerDto>(items,page , pageSize, total);
          
        }
        public async   Task<CustomerDto?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            return await _context.Customers.
                              AsNoTracking()
                              .Where(c=> c.Id == id)
                              .Select(c => new  CustomerDto(c.Id, c.FirstName,c.LastName,c.Email))
                              .FirstOrDefaultAsync(ct);
        }

        public async Task<CustomerDto> UpdateAsync(Guid id, UpdateCustomerRequest request, CancellationToken ct)
        {
           var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id );
            if(customer is null)
            {
               return null;
            }

            customer.FirstName =  request.FirstName.Trim();
            customer.LastName = request.LastName.Trim();
            
            await _context.SaveChangesAsync(ct);

            return new CustomerDto(customer.Id, customer.FirstName , customer.LastName, customer.Email);

        }
    }
}
