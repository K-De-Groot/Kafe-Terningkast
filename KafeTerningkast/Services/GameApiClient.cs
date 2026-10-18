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
}