namespace Customers.Api.Models
{
    public class Customer
    {
        public Guid Id { get; set; } 
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public DateTime CreatedDate { get;set; } = DateTime.UtcNow;
        public byte[] RowVersion { get;set; } = [];

    }
}
