using AccountManagementService.Clients;
using AccountManagementService.Middleware;
using AccountManagementService.Models;
using AccountManagementService.Repositories;

namespace AccountManagementService.Services;

public sealed class AccountService(
    IAccountRepository accountRepository,
    ICustomerValidationClient customerValidationClient) : IAccountService
{
    public async Task<Account> DepositAsync(
        CustomerDetails customer,
        decimal amount,
        CancellationToken cancellationToken)
    {
        ValidateAmount(amount);
        var validatedCustomer = await ValidateCustomerAsync(customer, cancellationToken);
        try
        {
            return accountRepository.DepositForCustomer(validatedCustomer, amount);
        }
        catch (InvalidOperationException exception)
        {
            throw new ApiException(StatusCodes.Status409Conflict, exception.Message, exception);
        }
    }

    public async Task<Account> WithdrawAsync(
        Guid accountId,
        CustomerDetails customer,
        decimal amount,
        CancellationToken cancellationToken)
    {
        ValidateAmount(amount);
        var validatedCustomer = await ValidateCustomerAsync(customer, cancellationToken);
        var account = accountRepository.GetById(accountId);
        if (account is null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Account was not found.");
        }

        if (account.Customer.Id != validatedCustomer.Id)
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "The customer does not own this account.");
        }

        var result = accountRepository.Withdraw(accountId, validatedCustomer, amount);
        return result.Status switch
        {
            AccountOperationStatus.Success => result.Account!,
            AccountOperationStatus.AccountNotFound => throw new ApiException(
                StatusCodes.Status404NotFound,
                "Account was not found."),
            AccountOperationStatus.InsufficientFunds => throw new ApiException(
                StatusCodes.Status409Conflict,
                "The account has insufficient funds."),
            _ => throw new InvalidOperationException("Unexpected account withdrawal result.")
        };
    }

    public Account? GetAccount(Guid accountId) => accountRepository.GetById(accountId);

    public bool DeleteAccount(Guid accountId) => accountRepository.Delete(accountId);

    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0 || amount > 999_999_999_999.99m || amount != decimal.Round(amount, 2))
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                "Amount must be positive and have no more than two decimal places.");
        }
    }

    private async Task<CustomerDetails> ValidateCustomerAsync(
        CustomerDetails customer,
        CancellationToken cancellationToken)
    {
        if (customer.Id == Guid.Empty)
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "A valid customer ID is required.");
        }

        var validatedCustomer = await customerValidationClient.ValidateCustomerAsync(customer, cancellationToken);
        return validatedCustomer ?? throw new ApiException(
            StatusCodes.Status400BadRequest,
            "Customer details are invalid or do not match the customer service record.");
    }
}
