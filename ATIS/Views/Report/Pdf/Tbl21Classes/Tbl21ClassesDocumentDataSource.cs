using System.Collections.ObjectModel;
using ATIS.Interfaces;
using ATIS.Models;
using ATIS.Services;

//    Tbl21ClassesDocumentDataSourceSkriptdatum:  26.08.2026   18:32    

namespace ATIS.Views.Report.Pdf.Tbl21Classes;

public abstract class Tbl21ClassesDocumentDataSource : ObservableObject
{
    private static Tbl03Regnum? _regnumSingle;
    private static Tbl06Phylum? _phylumSingle;
    private static Tbl12Subphylum? _subphylumSingle;
    private static Tbl18Superclass? _superclassSingle;
    private static Tbl21Class _classSingle = new();

    //    Part 1    

    private static bool IsVisibleTaxonName(string? name)
    {
        return !string.IsNullOrWhiteSpace(name) && !name.Contains('#');
    }

    public static async Task<Tbl21ClassesPdfModel?> GetClassDetailsAsync(int classId)
    {
        var dataService = App.GetService<IDataService>();

        ClearAllCollections();

        var classSingle = await dataService.GetClassByIdAsync(classId);
        if (classSingle == null)
            return null;

        _classSingle = classSingle;

        if (_classSingle.SuperclassId != 0)
            _superclassSingle = await dataService.GetSuperclassByIdAsync(_classSingle.SuperclassId);

        if (_superclassSingle?.SubphylumId is int subphylumId && subphylumId != 0)
            _subphylumSingle = await dataService.GetSubphylumByIdAsync(subphylumId);

        if (_subphylumSingle?.PhylumId is int phylumId && phylumId != 0)
            _phylumSingle = await dataService.GetPhylumByIdAsync(phylumId);

        if (_phylumSingle?.RegnumId is int regnumId && regnumId != 0)
            _regnumSingle = await dataService.GetRegnumByIdAsync(regnumId);
        SubclassesCollection = new ObservableCollection<Tbl24Subclass>(
                    (await dataService.GetSubclassesByClassIdAsync(classId))
                    .Where(x => IsVisibleTaxonName(x.SubclassName)));

        ExpertsCollection = new ObservableCollection<Tbl90Reference>(
            await dataService.GetExpertReferencesByClassIdAsync(classId));

        SourcesCollection = new ObservableCollection<Tbl90Reference>(
            await dataService.GetSourceReferencesByClassIdAsync(classId));

        AuthorsCollection = new ObservableCollection<Tbl90Reference>(
            await dataService.GetAuthorReferencesByClassIdAsync(classId));

        CommentsCollection = new ObservableCollection<Tbl93Comment>(
            await dataService.GetCommentsByClassIdAsync(classId));

        await OfflineTranslationFields.TranslateAsync(
            App.GetService<OfflineTranslationService>(),
            new ITranslatableTaxon?[] { _classSingle, _superclassSingle },
            ExpertsCollection,
            SourcesCollection,
            AuthorsCollection,
            CommentsCollection);

        return new Tbl21ClassesPdfModel
        {
            ClassName = _classSingle.ClassName,
            CountId = _classSingle.CountId,
            Synonym = _classSingle.Synonym,
            Author = _classSingle.Author,
            AuthorYear = _classSingle.AuthorYear,
            Info = _classSingle.Info,
            Valid = _classSingle.Valid,
            ValidYear = _classSingle.ValidYear,
            EngName = _classSingle.EngName,
            GerName = _classSingle.GerName,
            FraName = _classSingle.FraName,
            PorName = _classSingle.PorName,
            Memo = _classSingle.Memo,
            Writer = _classSingle.Writer,
            WriterDate = _classSingle.WriterDate,
            Updater = _classSingle.Updater,
            UpdaterDate = _classSingle.UpdaterDate,

            RegnumTree = _regnumSingle is null
                ? null
                : GenrateModels.GenRegnums.GenerateRegnums(_regnumSingle),
            PhylumTree = _phylumSingle is null
                ? null
                : GenrateModels.GenPhylums.GeneratePhylums(_phylumSingle),
            SubphylumTree = _subphylumSingle is null
                ? null
                : GenrateModels.GenSubphylums.GenerateSubphylums(_subphylumSingle),
            SuperclassTree = _superclassSingle is null
                ? null
                : GenrateModels.GenSuperclasses.GenerateSuperclasses(_superclassSingle),
            ClassTree = GenrateModels.GenClasses.GenerateClasses(_classSingle)
        };
    }

    #region "Collections"
    public static ObservableCollection<Tbl03Regnum> RegnumsCollection { get; set; } = new();
    public static ObservableCollection<Tbl06Phylum> PhylumsCollection { get; set; } = new();
    public static ObservableCollection<Tbl12Subphylum> SubphylumsCollection { get; set; } = new();
    public static ObservableCollection<Tbl18Superclass> SuperclassesCollection { get; set; } = new();
    public static ObservableCollection<Tbl21Class> ClassesCollection { get; set; } = new();
    public static ObservableCollection<Tbl24Subclass> SubclassesCollection { get; set; } = new();

    public static ObservableCollection<Tbl90Reference> AuthorsCollection { get; set; } = new();

    public static ObservableCollection<Tbl90Reference> SourcesCollection { get; set; } = new();

    public static ObservableCollection<Tbl90Reference> ExpertsCollection { get; set; } = new();

    public static ObservableCollection<Tbl93Comment> CommentsCollection { get; set; } = new();
    #endregion "Collections"               

    public static void ClearAllCollections()
    {
        _classSingle = new Tbl21Class();
        _superclassSingle = null;
        _subphylumSingle = null;
        _phylumSingle = null;
        _regnumSingle = null;

        SubclassesCollection?.Clear();
        ClassesCollection?.Clear();
        SuperclassesCollection?.Clear();
        SubphylumsCollection?.Clear();
        PhylumsCollection?.Clear();
        RegnumsCollection?.Clear();

        ExpertsCollection?.Clear();
        SourcesCollection?.Clear();
        AuthorsCollection?.Clear();
        CommentsCollection?.Clear();
    }
}
