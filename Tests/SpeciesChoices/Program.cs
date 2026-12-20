using ATIS.Models;
using ATIS.Views.Base;

var species = new[]
{
    new Tbl75Species { SpeciesId = 1, GenusId = 2, SpeciesName = "alba", Subspecies = "minor" },
    new Tbl75Species { SpeciesId = 2, GenusId = 1, SpeciesName = "zeta", Divers = "var. x" },
    new Tbl75Species { SpeciesId = 3, GenusId = 3, SpeciesName = "beta" }
};
var genera = new Dictionary<int, string?> { [1] = "Acer", [2] = "Zea" };
var choices = SpeciesChoice.Create(species, genera);

if (choices.Count != 3 ||
    choices[0] != new SpeciesChoice(2, "Acer zeta var. x") ||
    choices[1] != new SpeciesChoice(3, "beta") ||
    choices[2] != new SpeciesChoice(1, "Zea alba minor"))
    throw new InvalidOperationException("Species choices should combine names and sort them by display name.");

Console.WriteLine("Species choices checks passed.");
