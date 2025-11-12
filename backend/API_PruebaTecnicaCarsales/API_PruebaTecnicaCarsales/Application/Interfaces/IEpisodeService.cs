using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API_PruebaTecnicaCarsales.Application.Interfaces
{
    public interface IEpisodeService
    {
        Task<PagedResult<Episode>> GetEpisodesAsync(int page = 1);
    }
}
