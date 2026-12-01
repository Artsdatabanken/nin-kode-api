using System.ComponentModel;

namespace NiN3.Core.Models.Enums
{
    /// <summary>
    /// Represents a class category in the NiN classification system.
    /// </summary>
    public enum KlasseEnum
    {
        //[Description("")]
        //Default,
        [Description("Type")]
        T,
        [Description("Hovedtypegruppe")]
        HTG,
        [Description("Hovedtype")]
        HT,
        [Description("Grunntype")]
        GT,
        [Description("Kartleggingsenhet")]
        KE,
        [Description("Variabel")]
        V,
        [Description("Variabelnavn")]
        VN,
        [Description("Variabeltrinn")]
        VT,
        [Description("Alle")]
        ALL,
        Default
    }
}
