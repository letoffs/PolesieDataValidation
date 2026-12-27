using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using PolesieDataValidation.Models;

namespace PolesieDataValidation.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    private const string ApiUrl =
        "http://localhost:4444/TransferSimulator/fullName";

    public ApiService()
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };
    }

    public async Task<FullNameResponse?> GetFullNameAsync(string fullName)
    {
        string requestUrl =
            $"{ApiUrl}?value={Uri.EscapeDataString(fullName)}";

        using HttpResponseMessage response =
            await _httpClient.GetAsync(requestUrl);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<FullNameResponse>();
    }

    public async Task<FullNameResponse?> ValidateFullNameAsync(string fullName)
    {
        if (!FullNameValidator.Validate(fullName, out string errorMessage))
        {
            throw new ArgumentException(errorMessage);
        }

        return await GetFullNameAsync(fullName);
    }
}