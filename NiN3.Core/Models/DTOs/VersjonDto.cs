using NiN3.Core.Models.DTOs.type;
using NiN3.Core.Models.DTOs.variabel;

namespace NiN3.Core.Models.DTOs
{
    /// <summary>En versjon med tilhørende typer og variabler.</summary>
    public class VersjonDto
    {
        /// <summary>Navnet på versjonen.</summary>
        public string Navn { get; set; }
        /// <summary>Typer i versjonen.</summary>
        public ICollection<TypeDto> Typer { get; set; } = new List<TypeDto>();
        /// <summary>Variabler i versjonen.</summary>
        public ICollection<VariabelDto> Variabler { get; set; } = new List<VariabelDto>();
    }
}
