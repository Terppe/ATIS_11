using ATIS.Views.Modules.Tbl81Image;

for (var index = 0; index < 5; index++)
{
    var ids = ImageAssociationIds.FromSelection(index, 42);
    if (ids.SingleSelection() != (index, 42))
        throw new InvalidOperationException($"Association type {index} did not round-trip.");
    var labels = new[] { "Acer alba", "Food", "Disease", "Miscellaneous", "test@example.com" };
    if (ids.DisplayName((type, id) => id == 42 ? labels[type] : null) != labels[index])
        throw new InvalidOperationException($"Association type {index} displayed the wrong name.");
}

var profileImage = ImageAssociationIds.FromSelection(4, 42);
if (profileImage.Species != null || profileImage.Food != null ||
    profileImage.Disease != null || profileImage.Miscellaneous != null ||
    ImageAssociationIds.FromSelection(1, 42).UserProfile != null ||
    new ImageAssociationIds(null, null, null, null, 42).SingleSelection() != (4, 42) ||
    new ImageAssociationIds(1, null, null, null, 42).SingleSelection() != null)
    throw new InvalidOperationException("UserProfile pictures must have one exclusive association.");

if (new ImageAssociationIds(1, 2, null, 0).DisplayName((type, id) => $"{type}:{id}") != "0:1; 1:2" ||
    new ImageAssociationIds(null, 42, 0, null).DisplayName((type, id) => null) != "ID 42")
    throw new InvalidOperationException("Existing associations must remain visible, including unresolved IDs.");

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
    ImageAssociationIds.FromSelection(5, 42);
    throw new InvalidOperationException("An invalid type must be rejected.");
}
catch (ArgumentOutOfRangeException)
{
}

Console.WriteLine("Image association checks passed.");
