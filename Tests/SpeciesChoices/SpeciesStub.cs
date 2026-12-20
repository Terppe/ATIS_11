namespace ATIS.Models;

public sealed class Tbl75Species
{
    public int SpeciesId { get; set; }
    public int GenusId { get; set; }
    public string? SpeciesName { get; set; }
    public string? Subspecies { get; set; }
    public string? Divers { get; set; }
}
