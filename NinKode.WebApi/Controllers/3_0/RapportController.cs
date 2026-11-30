using Microsoft.AspNetCore.Mvc;
using NiN3.Infrastructure.Services;

//using Swashbuckle.AspNetCore.Annotations;
using System.Text;

namespace NiN3.WebApi.Controllers
{
    /// <summary>
    /// Tilbyr endepunkter for å hente rapportdata for versjon 3.0.
    /// </summary>
    [ApiVersion("3.0")]
    [ApiVersion("3.0-v2026")]
    [ApiController]
    //[Route("v3.0/rapporter"), Tags("Rapporter")]
    [Route("{version:regex(^v):apiVersion}/rapporter"), Tags("Rapporter")]
    public class RapportController : ControllerBase
    {
        private readonly IRapportService _rapportService;
        private readonly IConfiguration _configuration;

        public RapportController(IRapportService rapportService, IConfiguration configuration)
        {
            _rapportService = rapportService;
            _configuration = configuration;
        }

        /// <summary>
        /// Henter kodeoversikten for versjon 3.0 som en CSV-fil.
        /// </summary>
        /// <returns>En UTF-8-kodet CSV-fil med filnavnet kodeoversikt.csv.</returns>
        [HttpGet("kodeoversikt")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult Kodeoversikt()
        {
            string kodeoversiktcsv = _rapportService.MakeKodeoversiktCSV("3.0");
            byte[] csvBytes = Encoding.UTF8.GetBytes(kodeoversiktcsv);
            byte[] bom = Encoding.UTF8.GetPreamble();
            //byte[] bom = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.ANSICodePage).GetPreamble();
            var result = bom.Concat(csvBytes).ToArray();
            return File(result, "text/csv; charset=utf-8", "kodeoversikt.csv");            
        }

        /// <summary>
        /// Laster ned en tabulatordelt CSV-fil med kartleggingsoversikt for versjon 3.0.
        /// </summary>
        /// <returns>En CSV-fil kodet som UTF-8 med BOM, med filnavnet «drupalimport_kartleggingsenheter.csv».</returns>
        [HttpGet("drupalimport")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult Drupalimport()
        {
            string kodeoversiktcsv = _rapportService.MakeKartleggingsoversiktCSV("3.0", '\t'.ToString());
            byte[] csvBytes = Encoding.UTF8.GetBytes(kodeoversiktcsv);
            byte[] bom = Encoding.UTF8.GetPreamble();
            //byte[] bom = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.ANSICodePage).GetPreamble();
            var result = bom.Concat(csvBytes).ToArray();
            return File(result, "text/csv; charset=utf-8", "drupalimport_kartleggingsenheter.csv");
        }

        /*
        [HttpGet("kodeoversiktExcel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult KodeoversiktExcel()
        {
            string kodeoversiktcsv = _rapportService.MakeKodeoversiktCSV("3.0", ",");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                // Assuming that your CSV data is comma separated and has a header row
                var lines = kodeoversiktcsv.Split('\n');
                for (int i = 0; i < lines.Length; i++)
                {
                    var cells = lines[i].Split(',');
                    for (int j = 0; j < cells.Length; j++)
                    {
                        worksheet.Cells[i + 1, j + 1].Value = cells[j];
                    }
                }

                var stream = new MemoryStream();
                package.SaveAs(stream);

                // Reset the position of the stream to ensure correct reading
                stream.Position = 0;

                // Return the Excel file
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "kodeoversikt.xlsx");
            }
        }*/

        /// <summary>
        /// Henter rapportdata for versjon 3.0.
        /// </summary>
        /// <returns>Excel-filen «nin3_0.xlsx» som en nedlastbar fil.</returns>
        [HttpGet("exceldata")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetRapportData()
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "report_data/3_0", "nin3_0.xlsx");
            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "nin3_0.xlsx");
        }

        /// <summary>
        /// Henter datoen for dataene.
        /// </summary>
        /// <returns>Et HTTP 200-svar med datoen for dataene.</returns>
        [HttpGet("dataDateTime")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetDataDate()
        {
            return Ok(_rapportService.GetDataDate());
        }
    }
}
