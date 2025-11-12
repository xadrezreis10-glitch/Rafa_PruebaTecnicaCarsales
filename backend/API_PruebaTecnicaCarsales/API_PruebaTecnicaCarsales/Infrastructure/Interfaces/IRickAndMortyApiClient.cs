using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public interface IRickAndMortyApiClient
    {
        Task<PagedResult<Episode>> GetEpisodesAsync(int page = 1);
    }
}
