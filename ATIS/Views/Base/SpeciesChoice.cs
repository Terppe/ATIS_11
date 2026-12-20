using ATIS.Models;

namespace ATIS.Views.Base;

public sealed record SpeciesChoice(int SpeciesId, string DisplayName)
{
    public static List<SpeciesChoice> Create(
        IEnumerable<Tbl75Species> species,
        IReadOnlyDictionary<int, string?> genusLookup)
    {
        return species.Select(item =>
        {
            genusLookup.TryGetValue(item.GenusId, out var genusName);
            var name = string.Join(" ", new[] { genusName, item.SpeciesName, item.Subspecies, item.Divers }
                .Where(part => !string.IsNullOrWhiteSpace(part)));
            return new SpeciesChoice(item.SpeciesId, name);
        }).OrderBy(choice => choice.DisplayName, StringComparer.CurrentCultureIgnoreCase).ToList();
    }
}
