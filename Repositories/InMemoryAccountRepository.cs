using AccountManagementService.Models;

namespace AccountManagementService.Repositories;

public sealed class InMemoryAccountRepository : IAccountRepository
{
    private const decimal MaximumBalance = 999_999_999_999.99m;
    private readonly object _syncRoot = new();
    private readonly Dictionary<Guid, Account> _accounts = [];
    private readonly Dictionary<Guid, Guid> _accountIdsByCustomerId = [];

    public Account? GetById(Guid accountId)
    {
        lock (_syncRoot)
        {
            return _accounts.GetValueOrDefault(accountId);
        }
    }

    public Account DepositForCustomer(CustomerDetails customer, decimal amount)
    {
        lock (_syncRoot)
        {
            var now = DateTimeOffset.UtcNow;
            if (_accountIdsByCustomerId.TryGetValue(customer.Id, out var existingAccountId))
            {
                var existing = _accounts[existingAccountId];
                if (amount > MaximumBalance - existing.Balance)
                {
                    throw new InvalidOperationException("Account balance limit exceeded.");
                }

                var updated = existing with
                {
                    Customer = customer,
                    Balance = existing.Balance + amount,
                    UpdatedAt = now
                };
                _accounts[updated.Id] = updated;
                return updated;
            }

            var account = new Account(Guid.NewGuid(), customer, amount, now, now);
            _accounts.Add(account.Id, account);
            _accountIdsByCustomerId.Add(customer.Id, account.Id);
            return account;
        }
    }

    public AccountOperationResult Withdraw(Guid accountId, CustomerDetails customer, decimal amount)
    {
        lock (_syncRoot)
        {
            if (!_accounts.TryGetValue(accountId, out var existing))
            {
                return new AccountOperationResult(AccountOperationStatus.AccountNotFound, null);
            }

            if (existing.Balance < amount)
            {
                return new AccountOperationResult(AccountOperationStatus.InsufficientFunds, existing);
            }

            var updated = existing with
            {
                Customer = customer,
                Balance = existing.Balance - amount,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            _accounts[updated.Id] = updated;
            return new AccountOperationResult(AccountOperationStatus.Success, updated);
        }
    }

    public bool Delete(Guid accountId)
    {
        lock (_syncRoot)
        {
            if (!_accounts.Remove(accountId, out var account))
            {
                return false;
            }

            _accountIdsByCustomerId.Remove(account.Customer.Id);
            return true;
        }
    }
}
