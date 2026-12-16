namespace Customers.Api.Middleware
{
    public class DuplicateEmailException(string email) :Exception($"Un client avec ce email {email} est déjà existe");
}
