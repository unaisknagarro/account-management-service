using AccountManagementService.Models;

namespace AccountManagementService.Services;

public interface IAccountService
{
    Task<Account> DepositAsync(CustomerDetails customer, decimal amount, CancellationToken cancellationToken);
    Task<Account> WithdrawAsync(Guid accountId, CustomerDetails customer, decimal amount, CancellationToken cancellationToken);
    Account? GetAccount(Guid accountId);
    bool DeleteAccount(Guid accountId);
}
