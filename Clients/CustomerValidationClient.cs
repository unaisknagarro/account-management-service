using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AccountManagementService.Middleware;
using AccountManagementService.Models;

namespace AccountManagementService.Clients;

public sealed class CustomerValidationClient(HttpClient httpClient) : ICustomerValidationClient
{
    public async Task<CustomerDetails?> ValidateCustomerAsync(
        CustomerDetails customer,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await httpClient.GetAsync(
                $"api/customers/{customer.Id:D}",
                cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new ApiException(
                    StatusCodes.Status503ServiceUnavailable,
                    "The customer service is unavailable.");
            }

            var canonical = await response.Content.ReadFromJsonAsync<CustomerServiceResponse>(
                cancellationToken: cancellationToken);
            if (canonical is null ||
                canonical.Id != customer.Id ||
                !string.Equals(canonical.Name.Trim(), customer.Name.Trim(), StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(canonical.Email.Trim(), customer.Email.Trim(), StringComparison.OrdinalIgnoreCase) ||
                (customer.Phone is not null &&
                 !string.Equals(canonical.Phone?.Trim(), customer.Phone.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                return null;
            }

            return new CustomerDetails(canonical.Id, canonical.Name, canonical.Email, canonical.Phone);
        }
        catch (HttpRequestException exception)
        {
            throw new ApiException(
                StatusCodes.Status503ServiceUnavailable,
                "The customer service is unavailable.",
                exception);
        }
        catch (TaskCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ApiException(
                StatusCodes.Status503ServiceUnavailable,
                "The customer service request timed out.",
                exception);
        }
        catch (JsonException exception)
        {
            throw new ApiException(
                StatusCodes.Status503ServiceUnavailable,
                "The customer service returned an invalid response.",
                exception);
        }
    }

    private sealed class CustomerServiceResponse
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string? Phone { get; init; }
    }
}
