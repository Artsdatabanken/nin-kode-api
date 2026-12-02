using Microsoft.AspNetCore.Mvc;
using NiN3.Core.Models.DTOs;
using NiN3.Core.Models.DTOs.type;
using NiN3.Core.Models.DTOs.variabel;
using NiN3.Infrastructure.Services;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NiN3.WebApi.Controllers
{
    /// <summary>
    /// Tilbyr API-endepunkter for å hente variabelkoder, klasser, variabelnavn og måleskalaer for versjon 3.0.
    /// </summary>
    [ApiVersion("3.0")]
    [ApiVersion("3.0-v2027")]
    [ApiVersion("3.0-v2026", Deprecated = true)]
    [ApiController]
    [Route("{version:regex(^v):apiVersion}/variabler"), Tags("Variabelkoder")]
    public class VariabelApiController : Controller
    {



        private readonly IVariabelApiService _variabelApiService;
        private readonly IConfiguration _configuration;
        private string _versjon = "3.0";
        //private string _versjon = ApiVersion.ToString();
        

        public VariabelApiController(IVariabelApiService variabelApiService, IConfiguration configuration)
        {
            _variabelApiService = variabelApiService;
            _configuration = configuration;
        }
        //This code is a method that is used to get all 'Variabel'-codes from a service.
        /// <summary>
        /// Henter alle Variabel-koder for versjon 3.0.
        /// </summary>
        /// <returns>Et HTTP 200-svar med en samling VersjonDto.</returns>
        [HttpGet] //This is an attribute that indicates that this method will handle HTTP GET requests.
        [Route("allekoder")] //This is an attribute that specifies the route for the method.
        [ProducesResponseType(typeof(IEnumerable<VersjonDto>), StatusCodes.Status200OK)] //This is an attribute that specifies the type of response that will be returned from the method.
        public IActionResult GetAll() //This is the method that will handle the request.
        {
            var versjon = _variabelApiService.AllCodes("3.0"); //This line calls the AllCodes() method of the _typeApiService.
            return Ok(versjon); //This line returns an OK response with the data from the AllCodes() method.
        }

        /// <summary>
        /// Henter klassetypen(e) knyttet til en kortkode.
        /// </summary>
        /// <param name="kortkode">Kortkoden til objektet.</param>
        /// <returns>Et HTTP 200-svar med klassetypen(e), HTTP 400 dersom kortkoden mangler, eller HTTP 404 dersom kortkoden er
        /// ugyldig.</returns>
        [HttpGet]
        [Route("klasse/{kortkode}")]
        [Description("Henter klassetypen til objektet som kortkoden er tilknyttet")]
        [ProducesResponseType(typeof(IEnumerable<KlasseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult HentKlasse([Required] string kortkode = "AD-TE")
        {
            var variabelklasseDto = _variabelApiService.GetVariabelKlasse(kortkode, _versjon);
            if (variabelklasseDto != null)
            {
                return Ok(variabelklasseDto);
            }
            else
            {
                return NotFound("Ugyldig kortkode");
            }
        }

        /// <summary>
        /// Henter variabelen som samsvarer med kortkoden.
        /// </summary>
        /// <param name="kortkode">Variabelens kortkode. Standardverdien er «B-M».</param>
        /// <returns>Et 200-svar med variabelen hvis kortkoden er gyldig, ellers et 404-svar.</returns>
        [HttpGet]
        [Route("kodeForVariabel/{kortkode}")]
        [ProducesResponseType(typeof(IEnumerable<VariabelDto>), StatusCodes.Status200OK)]
        public IActionResult HentKodeForVariabel([Required] string kortkode = "B-M")
        {
            var variabelDto = _variabelApiService.GetVariabelByKortkode(kortkode, _versjon);
            if (variabelDto != null)
            {
                return Ok(variabelDto);
            }

            return NotFound("Ugyldig kortkode");
        }

        /// <summary>
        /// Henter variabelnavn for en kortkode.
        /// </summary>
        /// <param name="kortkode">Kortkoden det skal hentes variabelnavn for.</param>
        /// <returns>Et resultat med variabelnavnene hvis kortkoden er gyldig, ellers 404 Not Found.</returns>
        [HttpGet]
        [Route("kodeForVariabelnavn/{kortkode}")]
        [ProducesResponseType(typeof(IEnumerable<VariabelDto>), StatusCodes.Status200OK)]
        public IActionResult HentKodeForVariabelnavn([Required] string kortkode = "AD-TE")
        {
            var variabelnavnDto = _variabelApiService.GetVariabelnavnByKortkode(kortkode, _versjon);
            if (variabelnavnDto != null)
            {
                return Ok(variabelnavnDto);
            }

            return NotFound("Ugyldig kortkode");
        }

        /// <summary>
        /// Henter måleskalaen med det angitte navnet.
        /// </summary>
        /// <param name="maaleskalaNavn">Navnet på måleskalaen som skal hentes. Standardverdien er «BK-SI».</param>
        /// <returns>Et HTTP 200-svar med måleskalaen hvis navnet er gyldig, ellers et HTTP 404-svar.</returns>
        [HttpGet]
        [Route("maaleskala/{maaleskalaNavn}")]
        [ProducesResponseType(typeof(IEnumerable<MaaleskalaDto>), StatusCodes.Status200OK)]
        public IActionResult HentMaaleskala([Required] string maaleskalaNavn = "BK-SI")
        {
            var maaleskalaDto = _variabelApiService.GetMaaleskalaByMaaleskalanavn(maaleskalaNavn, _versjon);
            if (maaleskalaDto != null)
            {
                return Ok(maaleskalaDto);
            }
            return NotFound("Ugyldig navn");
        }
    }
}