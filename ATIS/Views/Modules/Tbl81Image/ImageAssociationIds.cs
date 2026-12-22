namespace ATIS.Views.Modules.Tbl81Image;

internal readonly record struct ImageAssociationIds(int? Species, int? Food, int? Disease, int? Miscellaneous, int? UserProfile = null)
{
    internal string DisplayName(Func<int, int, string?> lookup)
    {
        var ids = new[] { Species, Food, Disease, Miscellaneous, UserProfile };
        return string.Join("; ", ids.Select((id, index) => (id, index))
            .Where(x => x.id > 0)
            .Select(x => lookup(x.index, x.id!.Value) ?? $"ID {x.id}"));
    }

    internal (int Index, int Id)? SingleSelection()
    {
        var ids = new[] { Species, Food, Disease, Miscellaneous, UserProfile };
        var selected = ids.Select((id, index) => (id, index)).Where(x => x.id > 0).ToList();
        return selected.Count == 1 ? (selected[0].index, selected[0].id!.Value) : null;
    }

    internal static ImageAssociationIds FromSelection(int index, int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id));

        return index switch
        {
            0 => new(id, 0, 0, 0),
            1 => new(0, id, 0, 0),
            2 => new(0, 0, id, 0),
            3 => new(0, 0, 0, id),
            4 => new(null, null, null, null, id),
            _ => throw new ArgumentOutOfRangeException(nameof(index))
        };
    }
}
