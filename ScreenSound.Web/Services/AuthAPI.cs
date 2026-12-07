using Microsoft.AspNetCore.Components.Authorization;
using ScreenSound.Shared.DTOs.Responses;
using System.Net.Http.Json;
using System.Security.Claims;

namespace ScreenSound.Web.Services;

public class AuthAPI : AuthenticationStateProvider
{
    private bool autenticado = false;
    private readonly HttpClient _httpClient;

    public AuthAPI(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("API");
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var pessoa = new ClaimsPrincipal();
        var response = await _httpClient.GetAsync("auth/manage/info");

        if (response.IsSuccessStatusCode)
        {
            var info = await response.Content.ReadFromJsonAsync<InfoPessoaResponse>();

            if (info is not null)
            {
                Claim[] dados =
                [
                    new Claim(ClaimTypes.Name, info.Email ?? string.Empty),
                    new Claim(ClaimTypes.Email, info.Email ?? string.Empty)
                ];

                var identity = new ClaimsIdentity(dados, "cookies");
                pessoa = new ClaimsPrincipal(identity); 
            }
        }

        return new AuthenticationState(pessoa);
    }

    public async Task<AuthResponse?> LoginAsync(string email, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("auth/login?useCookies=true", new { email, password });

        if (response.IsSuccessStatusCode)
        {
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
            return new AuthResponse(true, []);
        }
        else
        {
            return new AuthResponse(false, ["Login ou senha inválidos"]);
        }
    }

    public async Task LogoutAsync()
    {
        await _httpClient.PostAsync("auth/logout", null);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var state = await GetAuthenticationStateAsync();
        return state.User.Identity?.IsAuthenticated ?? false;
    }
}
