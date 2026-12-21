using ATIS.Views.Modules.Tbl81Image;

for (var index = 0; index < 4; index++)
{
    var ids = ImageAssociationIds.FromSelection(index, 42);
    if (ids.SingleSelection() != (index, 42))
        throw new InvalidOperationException($"Association type {index} did not round-trip.");
}

if (new ImageAssociationIds(null, 0, null, 0).SingleSelection() != null ||
    new ImageAssociationIds(1, 2, 0, 0).SingleSelection() != null)
    throw new InvalidOperationException("Missing or multiple associations must require a selection.");

try
{
    ImageAssociationIds.FromSelection(0, 0);
    throw new InvalidOperationException("An invalid ID must be rejected.");
}
catch (ArgumentOutOfRangeException)
{
}

try
{
    ImageAssociationIds.FromSelection(4, 42);
    throw new InvalidOperationException("An invalid type must be rejected.");
}
catch (ArgumentOutOfRangeException)
{
}

Console.WriteLine("Image association checks passed.");
