using Domain;
using Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace API_PruebaTecnicaCarsales.Infrastructure.ApiClients
{
    public class RickAndMortyApiClient : IRickAndMortyApiClient
    {
        private readonly HttpClient _httpClient;

        public RickAndMortyApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PagedResult<Episode>> GetEpisodesAsync(int page = 1)
        {
            var response = await _httpClient.GetAsync($"https://rickandmortyapi.com/api/episode?page={page}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            var info = doc.RootElement.GetProperty("info");
            var results = doc.RootElement.GetProperty("results");

            var episodes = results.EnumerateArray().Select(e => new Episode
            {
                Id = e.GetProperty("id").GetInt32(),
                Name = e.GetProperty("name").GetString(),
                AirDate = e.GetProperty("air_date").GetString(),
                EpisodeCode = e.GetProperty("episode").GetString()
            }).ToList();

            return new PagedResult<Episode>
            {
                Count = info.GetProperty("count").GetInt32(),
                Pages = info.GetProperty("pages").GetInt32(),
                Next = info.GetProperty("next").GetString(),
                Prev = info.GetProperty("prev").GetString(),
                Results = episodes
            };
        }
    }
}
