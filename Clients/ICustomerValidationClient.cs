using AccountManagementService.Models;

namespace AccountManagementService.Clients;

public interface ICustomerValidationClient
{
    Task<CustomerDetails?> ValidateCustomerAsync(CustomerDetails customer, CancellationToken cancellationToken);
}
