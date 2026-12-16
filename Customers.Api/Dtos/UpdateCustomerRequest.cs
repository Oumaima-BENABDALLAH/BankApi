using System.ComponentModel.DataAnnotations;

namespace Customers.Api.Dtos
{
    public record  UpdateCustomerRequest(  [Required, MaxLength(100)] string FirstName, [Required, MaxLength(100)] string LastName );

}
