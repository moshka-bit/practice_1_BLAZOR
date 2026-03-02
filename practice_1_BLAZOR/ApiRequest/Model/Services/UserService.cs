using System.Net.Http.Json;
using System.Text.Json;

namespace practice_1_BLAZOR.ApiRequest.Model.Services;

public class UserService
{
    private readonly HttpClient _httpClient;
    
    public UserService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    
    public AuthorizationUserData CurrentUser { get; private set; }

    public async Task LoadUserAsync(AuthorizationUser authorizationUser)
    {
        CurrentUser = await GetUserAsync(authorizationUser);
    }

    private async Task<AuthorizationUserData> GetUserAsync(AuthorizationUser authorizationUser)
    {
        var url = "authUser";

        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, authorizationUser);
            
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return new AuthorizationUserData();
            }

            var options = new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true
            };
            
            var authData = JsonSerializer.Deserialize<AuthorizationUserData>(responseContent, options);
            
            return authData?.status == true ? authData : new AuthorizationUserData();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetUserAsync: {ex.Message}");
            return new AuthorizationUserData();
        }
    }
}