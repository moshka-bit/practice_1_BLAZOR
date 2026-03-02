using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using practice_1_BLAZOR.ApiRequest.Model;

namespace practice_1_BLAZOR.ApiRequest;

public class RequestApi
{
    private readonly HttpClient _httpClient;
    
    public RequestApi(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<UserData> GetAllUsersAsync()
    {
        var url = "/getAllUsers";

        try
        {
            var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
            
            var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                return new UserData();
            }

            if (string.IsNullOrEmpty(responseContent))
                return new UserData();
        
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        
            var userData = JsonSerializer.Deserialize<UserData>(responseContent, options);
            
        
            return userData ?? new UserData();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка в GetAllUsersAsync: {ex.Message}");
            return new UserData();
        }
    }

    public async Task<UserAddData> AddNewUser(ReqDataUser user)
    {
        var url = "/RegistrationNewUser";

        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, user);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();

            var userAddData = JsonSerializer.Deserialize<UserAddData>(responseContent, 
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return userAddData ?? new UserAddData();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in AddNewUser: {ex.Message}");
            return new UserAddData();
        }
    }

    public async Task<PutUserData> PutExistingUser(int userId, PutUser user)
    {
        var url = $"putNewUser?id={userId}";

        try
        {
            var response = await _httpClient.PutAsJsonAsync(url, user);
            response.EnsureSuccessStatusCode();
        
            var responseContent = await response.Content.ReadAsStringAsync();

            var userPutData = JsonSerializer.Deserialize<PutUserData>(responseContent, 
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        
            return userPutData ?? new PutUserData();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in PutExistingUser: {ex.Message}");
            return new PutUserData();
        }
    }

    public async Task<DeleteUserData> DeleteUser(int userId)
    {
        var url = $"deleteUser?id={userId}";

        try
        {
            var response = await _httpClient.DeleteAsync(url);
            response.EnsureSuccessStatusCode();
            
            var responseContent = await response.Content.ReadAsStringAsync();

            var userDeleteData = JsonSerializer.Deserialize<DeleteUserData>(responseContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            return userDeleteData ?? new DeleteUserData();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in DeleteUser: {ex.Message}");
            return new DeleteUserData();
        }
    }

    public async Task<NewUserWithRoleData> AddNewUserByAdmin(NewUserWithRole newUserWithRole)
    {
        var url = "createNewUser";

        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, newUserWithRole);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();

            var userAddData = JsonSerializer.Deserialize<NewUserWithRoleData>(responseContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return userAddData ?? new NewUserWithRoleData();
        }
        catch  (Exception ex)
        {
            Console.WriteLine($"Error in AddNewUserByAdmin: {ex.Message}");
            return new NewUserWithRoleData();
        }
    }
}