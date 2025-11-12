using API_PruebaTecnicaCarsales.Application.Interfaces;
using Domain;
using Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API_PruebaTecnicaCarsales.Application.Services
{
    public class EpisodeService : IEpisodeService
    {
        private readonly IRickAndMortyApiClient _apiClient;

        public EpisodeService(IRickAndMortyApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<PagedResult<Episode>> GetEpisodesAsync(int page = 1)
        {
            return await _apiClient.GetEpisodesAsync(page);
        }
    }
}
