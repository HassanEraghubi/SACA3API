using System.Net.Http.Json;
using TVMazeAPI.Models;

namespace TVMazeAPI.Services;

public class TvMazeService
{
    private readonly HttpClient http;

    public TvMazeService(HttpClient http)
    {
        this.http = http;
    }

    public async Task<List<ScheduleItem>> GetScheduleAsync(DateOnly date)
    {
        var items = await http.GetFromJsonAsync<List<ScheduleItem>>($"schedule?country=GB&date={date:yyyy-MM-dd}");

        return items ?? new();
    }

    public async Task<List<SearchResult>> SearchShowsAsync(string query)
    {
        string escapedQuery = Uri.EscapeDataString(query);
        var results = await http.GetFromJsonAsync<List<SearchResult>>($"search/shows?q={escapedQuery}");

        return results ?? new();
    }

    public async Task<Show?> GetShowAsync(int id)
    {
        var show = await http.GetFromJsonAsync<Show>($"shows/{id}");
        return show;
    }

    public async Task<List<CastMember>> GetCastAsync(int id)
    {
        var cast = await http.GetFromJsonAsync<List<CastMember>>($"shows/{id}/cast");

        return cast ?? new();
    }

    public async Task<List<Episode>> GetEpisodesAsync(int id)
    {
        var episodes = await http.GetFromJsonAsync<List<Episode>>($"shows/{id}/episodes");

        return episodes ?? new();
    }
}