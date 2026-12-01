
using Microsoft.AspNetCore.Mvc;
using NiN3.Core.Models.Enums;
using NiN3.Infrastructure.Services;

namespace NiN3.WebApi.Controllers
{
    /// <summary>
    /// Endepunkter for søk i NiN-koder.
    /// </summary>
    [ApiVersion("3.0")]
    [ApiVersion("3.0-v2027")]
    [ApiVersion("3.0-v2026", Deprecated = true)]
    [ApiController]
    [Route("{version:regex(^v):apiVersion}/soek"), Tags("Søk")]
    public class SoekController : ControllerBase
    {
    private readonly ISearchService _searchService;

        public SoekController(ISearchService searchService)
        {
            _searchService = searchService;
        }

        /// <summary>
        /// Utfører et enkelt søk.
        /// </summary>
        /// <param name="searchTerm">Søkeordet.</param>
        /// <param name="klasseEnum">Klassen søket skal avgrenses til.</param>
        /// <param name="searchMethodEnum">Metoden som skal brukes til søket.</param>
        /// <returns>Et HTTP 200-svar med søkeresultatene.</returns>
        [HttpGet("enkeltSoek"), Tags("Enkelt søk")]
        public IActionResult SimpleSearch(string searchTerm, KlasseEnum klasseEnum, SearchMethodEnum searchMethodEnum)
        {
            var results = _searchService.SimpleSearch(searchTerm, klasseEnum, searchMethodEnum);
            return Ok(results);
        }
    }
}
