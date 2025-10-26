using CustomersApi.Models;

namespace CustomersApi.Interfaces
{
    public interface ICustomer
    {
        Task AddCustomerAsync(Customer customer);
    }
}
