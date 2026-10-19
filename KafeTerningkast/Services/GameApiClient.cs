using System.Net.Http.Json;
using KafeTerningkast.Shared.Models;

namespace KafeTerningkast.Services;

public class GameApiClient
{
    private readonly HttpClient _httpClient;

    public GameApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    
    public async Task<List<BoardGame>?> GetGamesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<BoardGame>>("api/games");
    }

    public async Task<BoardGame?> GetGameByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"api/games/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        
        return await response.Content.ReadFromJsonAsync<BoardGame>();
    }

    public async Task UpdateGameAsync(int id, BoardGame game)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/games/{id}", game);
        
        response.EnsureSuccessStatusCode();
    }
    
    public async Task<BoardGame?> CreateGameAsync(BoardGame game)
    {
        var response = await _httpClient.PostAsJsonAsync("api/games", game);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<BoardGame>();
    }

    public async Task DeleteGameAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/games/{id}");
        
        response.EnsureSuccessStatusCode();
    }
}