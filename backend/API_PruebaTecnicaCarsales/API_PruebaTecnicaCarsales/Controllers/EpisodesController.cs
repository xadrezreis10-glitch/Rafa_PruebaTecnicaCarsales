using API_PruebaTecnicaCarsales.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace API_PruebaTecnicaCarsales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EpisodesController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public EpisodesController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        [HttpGet]
        public async Task<IActionResult> GetEpisodes([FromQuery] int page = 1)
        {
            var apiUrl = $"https://rickandmortyapi.com/api/episode?page={page}";

            try
            {
                var response = await _httpClient.GetAsync(apiUrl);

                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, "Error al obtener los episodios.");

                var json = await response.Content.ReadAsStringAsync();
                var episodes = JsonSerializer.Deserialize<JsonElement>(json);

                return Ok(episodes);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, new { message = "Error de conexión con la API externa", error = ex.Message });
            }
        }
    }
}
