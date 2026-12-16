using System.ComponentModel.DataAnnotations;

namespace Customers.Api.Dtos
{
    public record CreateCustomerRequest([Required , MaxLength(100)] string FirstName, [Required, MaxLength(100)]string LastName, [Required , EmailAddress, MaxLength(200)]string Email);


}
