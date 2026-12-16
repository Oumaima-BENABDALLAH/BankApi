namespace Customers.Api.Dtos
{
    public record  PagedResult<T> (IReadOnlyList<T> items , int page , int lengPage, int total);
   
}
