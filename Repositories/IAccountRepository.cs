using AccountManagementService.Models;

namespace AccountManagementService.Repositories;

public interface IAccountRepository
{
    Account? GetById(Guid accountId);
    Account DepositForCustomer(CustomerDetails customer, decimal amount);
    AccountOperationResult Withdraw(Guid accountId, CustomerDetails customer, decimal amount);
    bool Delete(Guid accountId);
}

public enum AccountOperationStatus
{
    Success,
    AccountNotFound,
    InsufficientFunds,
    BalanceLimitExceeded
}

public sealed record AccountOperationResult(AccountOperationStatus Status, Account? Account);
