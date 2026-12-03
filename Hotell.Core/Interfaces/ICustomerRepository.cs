using Hotell.Core.Models;

namespace Hotell.Core.Interface;

public interface ICustomerRepoitory
{
    List<Customer> GetAllCustomers();
    Customer? GetCustomerById(int id);
    void AddCustomer(Customer customer);
    void UpdateCustomer(Customer customer);
}