using Customers.Api.Dtos;
using Customers.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Customers.Api.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customer;
        public CustomersController(ICustomerService customer) 
            {
              _customer = customer;
            }

        [HttpGet]

        public async Task <ActionResult<PagedResult<CustomerDto>>> GetAll (int page , int PageSize, CancellationToken ct)
        {
            return await _customer.GetAllAsync(page,PageSize,ct);
        }



        [HttpPost]
        public async Task <ActionResult<CustomerDto>> Create(CreateCustomerRequest request ,CancellationToken ct)
        {
            return await _customer.CreateAsync(request,ct);
        }



        [HttpGet("{id:guid}")]
        public async Task <ActionResult<CustomerDto>> GetById(Guid id,  CancellationToken ct)
        {
            var customer =  await _customer.GetByIdAsync(id,ct);
            if (customer is null)
            {
                return NotFound();
            }
            return Ok(customer);
        }




        [HttpPut ("{id:guid}")]
        public async Task<ActionResult<CustomerDto>> Update ( Guid id, UpdateCustomerRequest request ,CancellationToken ct)
        {
            return await _customer.UpdateAsync(id,request,ct);
        }

        [HttpDelete ("{id:guid}")]

        public async Task<IActionResult> Delete (Guid id , CancellationToken ct)
        {
            return await _customer.DeleteAsync(id,ct) ? NoContent(): NotFound();
        }






        //[HttpGet]
        //public async Task <ActionResult<PagedResult<CustomerDto>>> GetAll(int page = 1, int pageSize = 20 , CancellationToken ct = default )
        //    {
        //      return await _customer.GetAllAsync(page,pageSize,ct);
        //    }
        //[HttpGet("{id:guid}")]
        //public async Task<ActionResult<CustomerDto>> GetById (Guid id , CancellationToken ct)
        //{
        //    return await _customer.GetByIdAsync(id, ct);
        //}
        //[HttpPost]
        //public async Task<ActionResult<CustomerDto>> Create (CreateCustomerRequest request ,CancellationToken ct)
        //{
        //    var dto = await _customer.CreateAsync(request, ct);
        //    return Ok(dto);
        //}
        //[HttpPut("{id:guid}")]

        //public async Task <ActionResult<CustomerDto>> Update (Guid id , UpdateCustomerRequest request ,CancellationToken ct)
        //{
        //    return await _customer.UpdateAsync(id,request,ct);
        //}
        //[HttpDelete("{id:guid}")]
        //public async Task <IActionResult> Delete (Guid id , CancellationToken ct)
        //{
        //    return await _customer.DeleteAsync(id,ct) ? NoContent():NotFound();
        //}
    }
}
