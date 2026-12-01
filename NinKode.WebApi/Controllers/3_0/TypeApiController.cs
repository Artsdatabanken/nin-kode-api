using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NiN3.Core.Models.DTOs;
using NiN3.Core.Models.DTOs.type;
using NiN3.Infrastructure.Services;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NiN3.WebApi.Controllers
{
    /// <summary>
    /// API-kontroller for å hente typekoder og tilhørende hierarki for versjon 3.0.
    /// </summary>
    [ApiVersion("3.0")]
    [ApiVersion("3.0-v2027")]
    [ApiVersion("3.0-v2026", Deprecated = true)]
    [ApiController]
    [Route("{version:regex(^v):apiVersion}/typer"), Tags("Typekoder")]
    public class TypeApiController : Controller
    {
        private readonly ITypeApiService _typeApiService;
        /*private readonly ILogger _logger;*/
        private readonly IConfiguration _configuration;

        private string _versjon =  "3.0";
        //private readonly int _cacheDuration;
        //<summary>
        // This constructor initializes the TypeApiController class with the necessary services,
        // logger, and configuration. The ITypeApiService, ILogger,
        // and IConfiguration parameters are injected into the constructor
        // and assigned to the corresponding private fields. 
        // This allows the TypeApiController to access the services, logger, and configuration when needed.
        //</summary>
        public TypeApiController(ITypeApiService typeApiService, /*ILogger logger,*/ IConfiguration configuration/*, IOptions<CacheSettings> cacheSettings*/)
        {
            _typeApiService = typeApiService;
            /*_logger = logger;*/
            _configuration = configuration;
            //_cacheDuration = cacheSettings.Value.Duration;
        }

        /// <summary>Henter typekoder med tilhørende hierarki.</summary>
        /// <param name="typeName">Valgfritt navn på typen som skal hentes.</param>
        /// <response code="200">Versjonen med tilhørende typekoder.</response>
        [HttpGet]
        [Route("allekoder")]
        //[OutputCache(Duration = 0/*_cacheDuration*/)]// 24 timer // almost no use in serverside-cache here,
        //browser side rendering is the penalty here
        [ProducesResponseType(typeof(IEnumerable<VersjonDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync(string typeName = null)
        {
            var versjon = await _typeApiService.AllCodesAsync("3.0",typeName);
            Response.Headers.Add("Cache-Control", "max-age=3600");
            return Ok(versjon);
        }

        /// <summary>
        /// Henter klassetypen som kortkoden er knyttet til.
        /// </summary>
        /// <param name="kortkode">kortkoden for en typeklasse-objekt (Type, Hovedtypegruppe, Hovedtype, Grunntype, Kartleggingsenhet). Standardverdien er «C-PE-NA».</param>
        /// <returns>Et 200-svar med klassetypen hvis kortkoden finnes, ellers et 404-svar.</returns>
        [HttpGet]
        [Route("klasse/{kortkode}")]
        [Description("Henter klassetypen til objektet som kortkoden er tilknyttet")]
        [ProducesResponseType(typeof(IEnumerable<KlasseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult HentKlasse([Required] string kortkode = "C-PE-NA")
        {
            var typeklasseDto = _typeApiService.GetTypeklasse(kortkode, _versjon);
            if (typeklasseDto != null)
            {
                return Ok(typeklasseDto);
            }
            else
            {
                return NotFound("Ugyldig kortkode");
            }
        }

        /// <summary>
        /// Henter typen som samsvarer med kortkoden.
        /// </summary>
        /// <param name="kortkode">Kortkoden til typen som skal hentes.</param>
        /// <returns>Et 200-svar med typen hvis kortkoden er gyldig, ellers et 404-svar.</returns>
        [HttpGet]
        [Route("kodeforType/{kortkode}")]
        [ProducesResponseType(typeof(IEnumerable<TypeDto>), StatusCodes.Status200OK)]
        public IActionResult hentkodeForType([Required] string kortkode = "A-LV-EL")
        {
            var typeDto = _typeApiService.GetTypeByKortkode(kortkode, _versjon);
            if (typeDto != null)
            {
                return Ok(typeDto);
            }
            else
            {
                return NotFound("Ugyldig kortkode");
            }
        }

        /// <summary>
        /// Henter hovedtypegruppen for en kortkode.
        /// </summary>
        /// <param name="kortkode">Kortkoden til hovedtypegruppen.</param>
        /// <returns>Et 200-svar med hovedtypegruppen hvis kortkoden er gyldig, ellers et 404-svar.</returns>
        [HttpGet]
        [Route("kodeforHovedtypegruppe/{kortkode}")]
        [ProducesResponseType(typeof(IEnumerable<HovedtypegruppeDto>), StatusCodes.Status200OK)]
        public IActionResult hentkodeForHovedtypegruppe([Required] string kortkode = "FL-G")
        {
            var hovedtypegruppe = _typeApiService.GetHovedtypegruppeByKortkode(kortkode, _versjon);

            if (hovedtypegruppe != null)
            {
                return Ok(hovedtypegruppe);
            }

            return NotFound("Ugyldig kortkode");
        }

        /// <summary>
        /// Henter hovedtypen som samsvarer med kortkoden.
        /// </summary>
        /// <param name="kortkode">Kortkoden til hovedtypen. Standardverdien er «NA-TI01».</param>
        /// <returns>Et 200-svar med hovedtypen hvis kortkoden er gyldig, ellers et 404-svar.</returns>
        [HttpGet]
        [Route("kodeForHovedtype/{kortkode}")]
        [ProducesResponseType(typeof(IEnumerable<HovedtypeDto>), StatusCodes.Status200OK)]
        public IActionResult HentKodeForHovedtype([Required] string kortkode = "NA-TI01")
        { 
            var hovedtype = _typeApiService.GetHovedtypeByKortkode(kortkode, _versjon);
            if (hovedtype != null)
            {
                return Ok(hovedtype);
            }

            return NotFound("Ugyldig kortkode");
        }

        /// <summary>
        /// Henter grunntypen som er knyttet til en kortkode.
        /// </summary>
        /// <param name="kortkode">Kortkoden som skal slås opp. Standardverdien er «I01-006».</param>
        /// <returns>Et 200-svar med grunntypen hvis kortkoden finnes, ellers et 404-svar.</returns>
        [HttpGet]
        [Route("kodeforGrunntype/{kortkode}")]
        [ProducesResponseType(typeof(IEnumerable<GrunntypeDto>), StatusCodes.Status200OK)]
        public IActionResult hentkodeForGrunntype([Required] string kortkode = "I01-006")
        {
            var grunntype = _typeApiService.GetGrunntypeByKortkode(kortkode, _versjon);
            if (grunntype != null)
            {
                return Ok(grunntype);
            }
            return NotFound("Ugyldig kortkode");
        }

        /// <summary>
        /// Henter kartleggingsenheten som samsvarer med kortkoden.
        /// </summary>
        /// <param name="kortkode">Kortkoden til kartleggingsenheten. Standardverdien er «LA01-M005-13».</param>
        /// <param name="includeHierarchy">Angir om hierarkiet skal inkluderes i resultatet.</param>
        /// <returns>Et 200-svar med kartleggingsenheten hvis kortkoden er gyldig, ellers et 404-svar.</returns>
        [HttpGet]
        [Route("kodeforKartleggingsenhet/{kortkode}")]
        [ProducesResponseType(typeof(IEnumerable<KartleggingsenhetDto>), StatusCodes.Status200OK)]
        public IActionResult hentkodeForKartleggingsenhet([Required] string kortkode = "LA01-M005-13", [FromQuery] bool includeHierarchy = false)
        {
            var kartleggingsenhet = _typeApiService.GetKartleggingsenhetByKortkode(kortkode, _versjon, includeHierarchy);
            if (kartleggingsenhet != null)
            {
                return Ok(kartleggingsenhet);
            }
            return NotFound("Ugyldig kortkode");
        }

        /// <summary>
        /// Henter kartleggingsenheten med hierarki for angitt kortkode.
        /// </summary>
        /// <param name="kortkode">Kortkoden til kartleggingsenheten.</param>
        /// <returns>Et 200-svar med kartleggingsenheten og hierarkiet hvis kortkoden er gyldig, ellers et 404-svar.</returns>
        [HttpGet]
        [Route("kodeforKartleggingsenhet/{kortkode}/hierarchy")]
        [ProducesResponseType(typeof(KartleggingsenhetDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult HentKodeForKartleggingsenhetWithHierarchy([Required] string kortkode = "LA01-M005-13")
        {
            var kartleggingsenhet = _typeApiService.GetAllKartleggingsenheterByKortkode(kortkode, _versjon, true);
            if (kartleggingsenhet != null)
            {
                return Ok(kartleggingsenhet);
            }
            return NotFound("Ugyldig kortkode");
        }

        /// <summary>
        /// Henter kartleggingsenheter.
        /// </summary>
        /// <param name="scale">Målestokk for kartleggingsenhetene. Gyldige verdier er M005, M010, M020, M050 og M100, eller 1:5000,
        /// 1:10000, 1:20000, 1:50000 og 1:100000. Hvis ikke angitt, returneres enheter for alle målestokker.</param>
        /// <param name="includeHierarchy">Angir om hierarkiet skal inkluderes.</param>
        /// <param name="page">Sidenummeret som skal hentes.</param>
        /// <param name="pageSize">Antall enheter per side.</param>
        /// <returns>Et 200-svar med kartleggingsenhetene, eller et 400-svar hvis målestokken er ugyldig.</returns>
        [HttpGet]
        [Route("kartleggingsenheter")]
        [ProducesResponseType(typeof(IEnumerable<KartleggingsenhetDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetKartleggingsenheter(
            [FromQuery] string scale = null,
            [FromQuery] bool includeHierarchy = false,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 100)
        {
            if (!string.IsNullOrEmpty(scale) && !IsValidScale(scale))
            {
                return BadRequest($"Invalid scale. Valid values are: M005, M010, M020, M050, M100 (or 1:5000, 1:10000, 1:20000, 1:50000, 1:100000)");
            }

            var kartleggingsenheter = _typeApiService.GetKartleggingsenheter(_versjon, scale, includeHierarchy, page, pageSize);
            return Ok(kartleggingsenheter);
        }

        private bool IsValidScale(string scale)
        {
            var validScales = new[] { "M005", "M010", "M020", "M050", "M100", "1:5000", "1:10000", "1:20000", "1:50000", "1:100000" };
            return validScales.Contains(scale, StringComparer.OrdinalIgnoreCase);
        }


    }
}
