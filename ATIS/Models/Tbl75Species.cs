using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ATIS.Interfaces;
using ATIS.Views.Base;
using WinUI3Localizer;

namespace ATIS.Models;

public class Tbl75Species : ObservableObject, IDataService.IAuditable, IHierarchicalEntity
{
    private readonly Dictionary<string, List<string>> _errors = new();

    // ---------------------------------------------------------
    // PRIMARY KEY
    // ---------------------------------------------------------
    [Key] public int SpeciesId { get; set; }

    // ---------------------------------------------------------
    // SpeciesName (Pflicht)
    // ---------------------------------------------------------
    [StringLength(100)]
    private string? _speciesName;

    public string? SpeciesName
    {
        get => _speciesName;
        set
        {
            SetProperty(ref _speciesName, value);
            ValidateSpeciesName();
        }
    }

    [NotMapped] public string? SpeciesNameError { get; set; }
    [NotMapped] public bool HasSpeciesNameError { get; set; }

    // ---------------------------------------------------------
    // Subspecies
    // ---------------------------------------------------------
    [StringLength(100)]
    private string? _subspecies;

    public string? Subspecies
    {
        get => _subspecies;
        set
        {
            SetProperty(ref _subspecies, value);
            ValidateSubspecies();
        }
    }

    [NotMapped] public string? SubspeciesError { get; set; }
    [NotMapped] public bool HasSubspeciesError { get; set; }

    // ---------------------------------------------------------
    // Divers
    // ---------------------------------------------------------
    [StringLength(100)]
    private string? _divers;

    public string? Divers
    {
        get => _divers;
        set
        {
            SetProperty(ref _divers, value);
            ValidateDivers();
        }
    }

    [NotMapped] public string? DiversError { get; set; }
    [NotMapped] public bool HasDiversError { get; set; }

    // ---------------------------------------------------------
    // SpeciesFullName (computed)
    // ---------------------------------------------------------
    [NotMapped]
    public bool IsSubspecies => !string.IsNullOrWhiteSpace(Subspecies);

    [NotMapped]
    public string SpeciesFullName => string.Join(" ",
        new[] { SpeciesName, Subspecies, Divers }
            .Where(x => !string.IsNullOrWhiteSpace(x)));

    [NotMapped]
    public string GenusSpeciesName => string.Join(" ",
        new[] { Genus?.GenusName, SpeciesName }
            .Where(x => !string.IsNullOrWhiteSpace(x)));

    [NotMapped]
    public string GenusSpeciesFullName => string.Join(" ",
        new[] { Genus?.GenusName, SpeciesName, Subspecies, Divers }
            .Where(x => !string.IsNullOrWhiteSpace(x)));

    [NotMapped]
    public string SubspeciesDiversName => string.Join(" ",
        new[] { Subspecies, Divers }
            .Where(x => !string.IsNullOrWhiteSpace(x)));

    // ---------------------------------------------------------
    // GenusId (Pflicht)
    // ---------------------------------------------------------
    private int _genusId;

    public int GenusId
    {
        get => _genusId;
        set
        {
            SetProperty(ref _genusId, value);
            ValidateGenusId();
        }
    }

    public Tbl66Genus? Genus { get; set; }

    [NotMapped]
    public string? GenusName => Genus?.GenusName;



    [NotMapped] public string? GenusIdError { get; set; }
    [NotMapped] public bool HasGenusIdError { get; set; }

    private int? _suggestedGenusId;

    [NotMapped]
    public int? SuggestedGenusId
    {
        get => _suggestedGenusId;
        set
        {
            if (SetProperty(ref _suggestedGenusId, value))
                OnPropertyChanged(nameof(IsGenusSuggestion));
        }
    }

    [NotMapped]
    public bool IsGenusSuggestion => SuggestedGenusId.HasValue;

    // ---------------------------------------------------------
    // SpeciesgroupId
    // ---------------------------------------------------------
    private int? _speciesgroupId;
    public int? SpeciesgroupId
    {
        get => _speciesgroupId;
        set
        {
            if (SetProperty(ref _speciesgroupId, value))
                OnPropertyChanged(nameof(SpeciesgroupSelectionId));
        }
    }

    [NotMapped]
    public int SpeciesgroupSelectionId
    {
        get => SpeciesgroupId ?? 0;
        set => SpeciesgroupId = value == 0 ? null : value;
    }

    public Tbl68Speciesgroup? Speciesgroup { get; set; }

    private int? _suggestedSpeciesgroupId;

    [NotMapped]
    public int? SuggestedSpeciesgroupId
    {
        get => _suggestedSpeciesgroupId;
        set
        {
            if (SetProperty(ref _suggestedSpeciesgroupId, value))
                OnPropertyChanged(nameof(IsSpeciesgroupSuggestion));
        }
    }

    [NotMapped]
    public bool IsSpeciesgroupSuggestion => SuggestedSpeciesgroupId.HasValue;

    // ---------------------------------------------------------
    // CountId (Pflicht)
    // ---------------------------------------------------------
    private int _countId;
    public int CountId
    {
        get => _countId;
        set => SetProperty(ref _countId, value);
    }

    [NotMapped] public string? CountIdError { get; set; }
    [NotMapped] public bool HasCountIdError { get; set; }

    // ---------------------------------------------------------                  
    // Valid
    // ---------------------------------------------------------                  
    private bool? _valid;
    public bool? Valid
    {
        get => _valid;
        set => SetProperty(ref _valid, value);
    }

    // ---------------------------------------------------------
    // ValidYear
    // ---------------------------------------------------------
    [StringLength(4)]
    private string? _validYear;
    public string? ValidYear
    {
        get => _validYear;
        set
        {
            SetProperty(ref _validYear, value);
            ValidateValidYear();
        }
    }

    [NotMapped] public string? ValidYearError { get; set; }
    [NotMapped] public bool HasValidYearError { get; set; }

    // ---------------------------------------------------------
    // MemoSpecies
    // ---------------------------------------------------------
    [StringLength(1000)]
    private string? _memospecies;
    public string? MemoSpecies
    {
        get => _memospecies;
        set => SetProperty(ref _memospecies, value);
    }

    private string? _translatedMemoSpecies;
    [NotMapped]
    public string? TranslatedMemoSpecies
    {
        get => _translatedMemoSpecies;
        set
        {
            if (SetProperty(ref _translatedMemoSpecies, value))
                OnPropertyChanged(nameof(MemoSpeciesForDisplay));
        }
    }

    [NotMapped]
    public string? MemoSpeciesForDisplay => TranslatedMemoSpecies ?? MemoSpecies;

    // ---------------------------------------------------------
    // TradeName
    // ---------------------------------------------------------
    [StringLength(100)]
    private string? _tradeName;

    public string? TradeName
    {
        get => _tradeName;
        set
        {
            SetProperty(ref _tradeName, value);
            ValidateTradeName();
        }
    }

    [NotMapped] public string? TradeNameError { get; set; }
    [NotMapped] public bool HasTradeNameError { get; set; }

    // ---------------------------------------------------------
    // Author
    // ---------------------------------------------------------
    [StringLength(60)]
    public string? Author { get; set; }

    // ---------------------------------------------------------
    // AuthorYear
    // ---------------------------------------------------------
    [StringLength(4)]
    private string? _authorYear;

    public string? AuthorYear
    {
        get => _authorYear;
        set
        {
            SetProperty(ref _authorYear, value);
            ValidateAuthorYear();
        }
    }

    [NotMapped] public string? AuthorYearError { get; set; }
    [NotMapped] public bool HasAuthorYearError { get; set; }

    // ---------------------------------------------------------
    // Importer
    // ---------------------------------------------------------
    [StringLength(60)]
    private string? _importer;

    public string? Importer
    {
        get => _importer;
        set
        {
            SetProperty(ref _importer, value);
            ValidateImporter();
        }
    }

    [NotMapped] public string? ImporterError { get; set; }
    [NotMapped] public bool HasImporterError { get; set; }

    // ---------------------------------------------------------
    // ImportingYear
    // ---------------------------------------------------------
    [StringLength(4)]
    private string? _importingYear;

    public string? ImportingYear
    {
        get => _importingYear;
        set
        {
            SetProperty(ref _importingYear, value);
            ValidateImportingYear();
        }
    }

    [NotMapped] public string? ImportingYearError { get; set; }
    [NotMapped] public bool HasImportingYearError { get; set; }

    // ---------------------------------------------------------
    // TypeSpecies
    // ---------------------------------------------------------
    public bool? TypeSpecies { get; set; }

    // ---------------------------------------------------------
    // LNumber (nur Ziffern)
    // ---------------------------------------------------------
    [StringLength(10)] private string? _lNumber;

    public string? LNumber
    {
        get => _lNumber;
        set
        {
            SetProperty(ref _lNumber, value);
            ValidateLNumber();
        }
    }

    [NotMapped] public string? LNumberError { get; set; }
    [NotMapped] public bool HasLNumberError { get; set; }

    // ---------------------------------------------------------
    // LOrigin
    // ---------------------------------------------------------
    [StringLength(50)] private string? _lOrigin;

    public string? LOrigin
    {
        get => _lOrigin;
        set
        {
            SetProperty(ref _lOrigin, value);
            ValidateLOrigin();
        }
    }

    [NotMapped] public string? LOriginError { get; set; }
    [NotMapped] public bool HasLOriginError { get; set; }

    // ---------------------------------------------------------
    // LdaNumber (nur Ziffern)
    // ---------------------------------------------------------
    [StringLength(10)] private string? _ldaNumber;

    public string? LDANumber
    {
        get => _ldaNumber;
        set
        {
            SetProperty(ref _ldaNumber, value);
            ValidateLdaNumber();
        }
    }

    [NotMapped] public string? LDANumberError { get; set; }
    [NotMapped] public bool HasLDANumberError { get; set; }

    // ---------------------------------------------------------
    // LdaOrigin
    // ---------------------------------------------------------
    [StringLength(50)] private string? _ldaOrigin;

    public string? LDAOrigin
    {
        get => _ldaOrigin;
        set
        {
            SetProperty(ref _ldaOrigin, value);
            ValidateLdaOrigin();
        }
    }

    [NotMapped] public string? LDAOriginError { get; set; }
    [NotMapped] public bool HasLDAOriginError { get; set; }

    // ---------------------------------------------------------
    // BasinLength (> 0)
    // ---------------------------------------------------------
    public int? BasinLength { get; set; }

    // ---------------------------------------------------------
    // FishLength (> 0)
    // ---------------------------------------------------------
    public decimal? FishLength { get; set; }

    // ---------------------------------------------------------
    // Ernährungsformen
    // ---------------------------------------------------------
    public bool? Karnivore { get; set; }
    public bool? Herbivore { get; set; }
    public bool? Limnivore { get; set; }
    public bool? Omnivore { get; set; }

    // ---------------------------------------------------------
    // MemoFoods
    // ---------------------------------------------------------

    [StringLength(1000)]
    private string? _memofoods;
    public string? MemoFoods
    {
        get => _memofoods;
        set => SetProperty(ref _memofoods, value);
    }
    private string? _translatedMemoFoods;
    [NotMapped]
    public string? TranslatedMemoFoods
    {
        get => _translatedMemoFoods;
        set
        {
            if (SetProperty(ref _translatedMemoFoods, value))
                OnPropertyChanged(nameof(MemoFoodsForDisplay));
        }
    }

    [NotMapped]
    public string? MemoFoodsForDisplay => TranslatedMemoFoods ?? MemoFoods;

    // ---------------------------------------------------------
    // Difficult1–4
    // ---------------------------------------------------------
    public bool? Difficult1 { get; set; }
    public bool? Difficult2 { get; set; }
    public bool? Difficult3 { get; set; }
    public bool? Difficult4 { get; set; }

    // ---------------------------------------------------------
    // Region
    // ---------------------------------------------------------
    public bool? RegionTop { get; set; }
    public bool? RegionMiddle { get; set; }
    public bool? RegionBottom { get; set; }

    [StringLength(1000)]
    private string? _memoRegion;
    public string? MemoRegion
    {
        get => _memoRegion;
        set => SetProperty(ref _memoRegion, value);
    }
    private string? _translatedMemoRegion;
    [NotMapped]
    public string? TranslatedMemoRegion
    {
        get => _translatedMemoRegion;
        set
        {
            if (SetProperty(ref _translatedMemoRegion, value))
                OnPropertyChanged(nameof(MemoRegionForDisplay));
        }
    }

    [NotMapped]
    public string? MemoRegionForDisplay => TranslatedMemoRegion ?? MemoRegion;

    // ---------------------------------------------------------
    [StringLength(1000)]

    private string? _memoTech;
    public string? MemoTech
    {
        get => _memoTech;
        set => SetProperty(ref _memoTech, value);
    }
    private string? _translatedMemoTech;
    [NotMapped]
    public string? TranslatedMemoTech
    {
        get => _translatedMemoTech;
        set
        {
            if (SetProperty(ref _translatedMemoTech, value))
                OnPropertyChanged(nameof(MemoTechForDisplay));
        }
    }

    [NotMapped]
    public string? MemoTechForDisplay => TranslatedMemoTech ?? MemoTech;

    // ---------------------------------------------------------
    // Wasserwerte (Range)
    // ---------------------------------------------------------
    public decimal? Ph1 { get; set; }
    public decimal? Ph2 { get; set; }

    public int? Temp1 { get; set; }
    public int? Temp2 { get; set; }

    public int? Hardness1 { get; set; }
    public int? Hardness2 { get; set; }

    public int? CarboHardness1 { get; set; }
    public int? CarboHardness2 { get; set; }

    // ---------------------------------------------------------
    // Writer
    // ---------------------------------------------------------

    private string _writer = string.Empty;
    [StringLength(50)]
    public string Writer
    {
        get => _writer;
        set => SetProperty(ref _writer, value);
    }

    private DateTime _writerDate;
    public DateTime WriterDate
    {
        get => _writerDate;
        set => SetProperty(ref _writerDate, value);
    }

    // ---------------------------------------------------------
    // Updater
    // ---------------------------------------------------------

    private string _updater = string.Empty;
    [StringLength(50)]
    public string Updater
    {
        get => _updater;
        set => SetProperty(ref _updater, value);
    }

    private DateTime _updaterDate;
    public DateTime UpdaterDate
    {
        get => _updaterDate;
        set => SetProperty(ref _updaterDate, value);
    }


    // ---------------------------------------------------------
    // Memo-Felder
    // ---------------------------------------------------------
    [StringLength(1000)]

    private string? _memoHusbandry;
    public string? MemoHusbandry
    {
        get => _memoHusbandry;
        set => SetProperty(ref _memoHusbandry, value);
    }
    private string? _translatedMemoHusbandry;
    [NotMapped]
    public string? TranslatedMemoHusbandry
    {
        get => _translatedMemoHusbandry;
        set
        {
            if (SetProperty(ref _translatedMemoHusbandry, value))
                OnPropertyChanged(nameof(MemoHusbandryForDisplay));
        }
    }

    [NotMapped]
    public string? MemoHusbandryForDisplay => TranslatedMemoHusbandry ?? MemoHusbandry;

    // ---------------------------------------------------------
    [StringLength(1000)]

    private string? _memoBreeding;
    public string? MemoBreeding
    {
        get => _memoBreeding;
        set => SetProperty(ref _memoBreeding, value);
    }
    private string? _translatedMemoBreeding;
    [NotMapped]
    public string? TranslatedMemoBreeding
    {
        get => _translatedMemoBreeding;
        set
        {
            if (SetProperty(ref _translatedMemoBreeding, value))
                OnPropertyChanged(nameof(MemoBreedingForDisplay));
        }
    }

    [NotMapped]
    public string? MemoBreedingForDisplay => TranslatedMemoBreeding ?? MemoBreeding;

    // ---------------------------------------------------------
    [StringLength(1000)]

    private string? _memoBuilt;
    public string? MemoBuilt
    {
        get => _memoBuilt;
        set => SetProperty(ref _memoBuilt, value);
    }
    private string? _translatedMemoBuilt;
    [NotMapped]
    public string? TranslatedMemoBuilt
    {
        get => _translatedMemoBuilt;
        set
        {
            if (SetProperty(ref _translatedMemoBuilt, value))
                OnPropertyChanged(nameof(MemoBuiltForDisplay));
        }
    }

    [NotMapped]
    public string? MemoBuiltForDisplay => TranslatedMemoBuilt ?? MemoBuilt;

    // ---------------------------------------------------------
    [StringLength(1000)]

    private string? _memoColor;
    public string? MemoColor
    {
        get => _memoColor;
        set => SetProperty(ref _memoColor, value);
    }
    private string? _translatedMemoColor;
    [NotMapped]
    public string? TranslatedMemoColor
    {
        get => _translatedMemoColor;
        set
        {
            if (SetProperty(ref _translatedMemoColor, value))
                OnPropertyChanged(nameof(MemoColorForDisplay));
        }
    }

    [NotMapped]
    public string? MemoColorForDisplay => TranslatedMemoColor ?? MemoColor;

    // ---------------------------------------------------------
    [StringLength(1000)]

    private string? _memoSozial;
    public string? MemoSozial
    {
        get => _memoSozial;
        set => SetProperty(ref _memoSozial, value);
    }
    private string? _translatedMemoSozial;
    [NotMapped]
    public string? TranslatedMemoSozial
    {
        get => _translatedMemoSozial;
        set
        {
            if (SetProperty(ref _translatedMemoSozial, value))
                OnPropertyChanged(nameof(MemoSozialForDisplay));
        }
    }

    [NotMapped]
    public string? MemoSozialForDisplay => TranslatedMemoSozial ?? MemoSozial;

    // ---------------------------------------------------------
    [StringLength(1000)]

    private string? _memoDomorphism;
    public string? MemoDomorphism
    {
        get => _memoDomorphism;
        set => SetProperty(ref _memoDomorphism, value);
    }
    private string? _translatedMemoDomorphism;
    [NotMapped]
    public string? TranslatedMemoDomorphism
    {
        get => _translatedMemoDomorphism;
        set
        {
            if (SetProperty(ref _translatedMemoDomorphism, value))
                OnPropertyChanged(nameof(MemoDomorphismForDisplay));
        }
    }

    [NotMapped]
    public string? MemoDomorphismForDisplay => TranslatedMemoDomorphism ?? MemoDomorphism;
    // ---------------------------------------------------------
    [StringLength(1000)]

    private string? _memoSpecial;
    public string? MemoSpecial
    {
        get => _memoSpecial;
        set => SetProperty(ref _memoSpecial, value);
    }
    private string? _translatedMemoSpecial;
    [NotMapped]
    public string? TranslatedMemoSpecial
    {
        get => _translatedMemoSpecial;
        set
        {
            if (SetProperty(ref _translatedMemoSpecial, value))
                OnPropertyChanged(nameof(MemoSpecialForDisplay));
        }
    }

    [NotMapped]
    public string? MemoSpecialForDisplay => TranslatedMemoSpecial ?? MemoSpecial;

    // ---------------------------------------------------------
    public int? BasinHeight { get; set; }
    public decimal? PlantLength { get; set; }
    // ---------------------------------------------------------
    [StringLength(1000)]

    private string? _memoReproduction;
    public string? MemoReproduction
    {
        get => _memoReproduction;
        set => SetProperty(ref _memoReproduction, value);
    }
    private string? _translatedMemoReproduction;
    [NotMapped]
    public string? TranslatedMemoReproduction
    {
        get => _translatedMemoReproduction;
        set
        {
            if (SetProperty(ref _translatedMemoReproduction, value))
                OnPropertyChanged(nameof(MemoReproductionForDisplay));
        }
    }

    [NotMapped]
    public string? MemoReproductionForDisplay => TranslatedMemoReproduction ?? MemoReproduction;

    // ---------------------------------------------------------
    [StringLength(1000)]

    private string? _memoCulture;
    public string? MemoCulture
    {
        get => _memoCulture;
        set => SetProperty(ref _memoCulture, value);
    }
    private string? _translatedMemoCulture;
    [NotMapped]
    public string? TranslatedMemoCulture
    {
        get => _translatedMemoCulture;
        set
        {
            if (SetProperty(ref _translatedMemoCulture, value))
                OnPropertyChanged(nameof(MemoCultureForDisplay));
        }
    }

    [NotMapped]
    public string? MemoCultureForDisplay => TranslatedMemoCulture ?? MemoCulture;

    // ---------------------------------------------------------
    [StringLength(1000)]

    private string? _memoGlobal;
    public string? MemoGlobal
    {
        get => _memoGlobal;
        set => SetProperty(ref _memoGlobal, value);
    }
    private string? _translatedMemoGlobal;
    [NotMapped]
    public string? TranslatedMemoGlobal
    {
        get => _translatedMemoGlobal;
        set
        {
            if (SetProperty(ref _translatedMemoGlobal, value))
                OnPropertyChanged(nameof(MemoGlobalForDisplay));
        }
    }

    [NotMapped]
    public string? MemoGlobalForDisplay => TranslatedMemoGlobal ?? MemoGlobal;


    // ---------------------------------------------------------
    // Creature (Pflicht)
    // ---------------------------------------------------------
    [StringLength(100)]
    private string? _creature = string.Empty;
    public string? Creature
    {
        get => _creature;
        set
        {
            if (SetProperty(ref _creature, value))
                OnPropertyChanged(nameof(IsPlant));

            ValidateCreature();
        }
    }

    [NotMapped] public bool IsPlant => Creature == "Plantae";
    [NotMapped] public string? CreatureError { get; set; }
    [NotMapped] public bool HasCreatureError { get; set; }

    // ---------------------------------------------------------
    // IHierarchicalEntity
    // ---------------------------------------------------------
    public int GetEntityId() => SpeciesId;
    public string GetDisplayName() => SpeciesName ?? $"Species {SpeciesId}";

    // ---------------------------------------------------------
    // VALIDATION SYSTEM
    // ---------------------------------------------------------

    private void ClearErrors(string propertyName)
    {
        if (_errors.ContainsKey(propertyName))
            _errors[propertyName].Clear();
    }

    private void AddError(string propertyName, string message)
    {
        if (!_errors.ContainsKey(propertyName))
            _errors[propertyName] = new List<string>();

        if (!_errors[propertyName].Contains(message))
            _errors[propertyName].Add(message);
    }

    private void UpdateErrorProperty(string propertyName)
    {
        var hasErrors = _errors.ContainsKey(propertyName) && _errors[propertyName].Any();
        var message = hasErrors ? string.Join(" | ", _errors[propertyName]) : "";

        switch (propertyName)
        {
            case nameof(SpeciesName):
                SpeciesNameError = message;
                HasSpeciesNameError = hasErrors;
                break;

            case nameof(Subspecies):
                SubspeciesError = message;
                HasSubspeciesError = hasErrors;
                break;

            case nameof(Divers):
                DiversError = message;
                HasDiversError = hasErrors;
                break;

            case nameof(GenusId):
                GenusIdError = message;
                HasGenusIdError = hasErrors;
                break;

            case nameof(CountId):
                CountIdError = message;
                HasCountIdError = hasErrors;
                break;

            case nameof(ValidYear):
                ValidYearError = message;
                HasValidYearError = hasErrors;
                break;

            case nameof(AuthorYear):
                AuthorYearError = message;
                HasAuthorYearError = hasErrors;
                break;

            case nameof(Importer):
                ImporterError = message;
                HasImporterError = hasErrors;
                break;

            case nameof(ImportingYear):
                ImportingYearError = message;
                HasImportingYearError = hasErrors;
                break;

            case nameof(LNumber):
                LNumberError = message;
                HasLNumberError = hasErrors;
                break;

            case nameof(LOrigin):
                LOriginError = message;
                HasLOriginError = hasErrors;
                break;

            case nameof(LDANumber):
                LDANumberError = message;
                HasLDANumberError = hasErrors;
                break;

            case nameof(LDAOrigin):
                LDAOriginError = message;
                HasLDAOriginError = hasErrors;
                break;

            case nameof(Creature):
                CreatureError = message;
                HasCreatureError = hasErrors;
                break;
        }

        OnPropertyChanged($"{propertyName}Error");
        OnPropertyChanged($"Has{propertyName}Error");
    }

    // ---------------------------------------------------------
    // VALIDATION METHODS
    // ---------------------------------------------------------

    private void ValidateSpeciesName()
    {
        ClearErrors(nameof(SpeciesName));
        var loc = Localizer.Get();

        if (string.IsNullOrWhiteSpace(SpeciesName))
            AddError(nameof(SpeciesName), loc.GetLocalizedString("Error_SpeciesName_Empty"));

        if (SpeciesName?.Length > 100)
            AddError(nameof(SpeciesName), loc.GetLocalizedString("Error_SpeciesName_TooLong"));

        UpdateErrorProperty(nameof(SpeciesName));
    }

    private void ValidateSubspecies()
    {
        ClearErrors(nameof(Subspecies));
        var loc = Localizer.Get();

        if (Subspecies?.Length > 100)
            AddError(nameof(Subspecies), loc.GetLocalizedString("Error_Subspecies_TooLong"));

        UpdateErrorProperty(nameof(Subspecies));
    }

    private void ValidateDivers()
    {
        ClearErrors(nameof(Divers));
        var loc = Localizer.Get();

        if (Divers?.Length > 100)
            AddError(nameof(Divers), loc.GetLocalizedString("Error_Divers_TooLong"));

        UpdateErrorProperty(nameof(Divers));
    }

    private void ValidateGenusId()
    {
        ClearErrors(nameof(GenusId));
        var loc = Localizer.Get();

        if (GenusId <= 0)
            AddError(nameof(GenusId), loc.GetLocalizedString("Error_GenusId_Required"));

        UpdateErrorProperty(nameof(GenusId));
    }
    private void ValidateTradeName()
    {
        ClearErrors(nameof(TradeName));
        var loc = Localizer.Get();

        if (TradeName?.Length > 100)
            AddError(nameof(TradeName), loc.GetLocalizedString("Error_TradeName_TooLong"));

        UpdateErrorProperty(nameof(TradeName));
    }

    private void ValidateCountId()
    {
        ClearErrors(nameof(CountId));
        var loc = Localizer.Get();

        if (CountId <= 0)
            AddError(nameof(CountId), loc.GetLocalizedString("Error_CountId_Required"));

        UpdateErrorProperty(nameof(CountId));
    }

    private void ValidateValidYear()
    {
        ClearErrors(nameof(ValidYear));
        var loc = Localizer.Get();

        if (string.IsNullOrWhiteSpace(ValidYear))
            goto Notify;

        if (ValidYear!.Length != 4)
        {
            AddError(nameof(ValidYear), loc.GetLocalizedString("Error_ValidYear_Length"));
            goto Notify;
        }

        if (!int.TryParse(ValidYear, out var year))
        {
            AddError(nameof(ValidYear), loc.GetLocalizedString("Error_ValidYear_NotNumber"));
            goto Notify;
        }

        if (year < 1500 || year > 2100)
            AddError(nameof(ValidYear), loc.GetLocalizedString("Error_ValidYear_Range"));

        Notify:
        UpdateErrorProperty(nameof(ValidYear));
    }

    private void ValidateAuthorYear()
    {
        ClearErrors(nameof(AuthorYear));
        var loc = Localizer.Get();

        if (string.IsNullOrWhiteSpace(AuthorYear))
            goto Notify;

        if (AuthorYear!.Length != 4)
        {
            AddError(nameof(AuthorYear), loc.GetLocalizedString("Error_AuthorYear_Length"));
            goto Notify;
        }

        if (!int.TryParse(AuthorYear, out var year))
        {
            AddError(nameof(AuthorYear), loc.GetLocalizedString("Error_AuthorYear_NotNumber"));
            goto Notify;
        }

        if (year < 1500 || year > 2100)
            AddError(nameof(AuthorYear), loc.GetLocalizedString("Error_AuthorYear_Range"));

        Notify:
        UpdateErrorProperty(nameof(AuthorYear));
    }

    private void ValidateImporter()
    {
        ClearErrors(nameof(Importer));
        var loc = Localizer.Get();

        if (Importer?.Length > 60)
            AddError(nameof(Importer), loc.GetLocalizedString("Error_Importer_TooLong"));

        UpdateErrorProperty(nameof(Importer));
    }

    private void ValidateImportingYear()
    {
        ClearErrors(nameof(ImportingYear));
        var loc = Localizer.Get();

        if (string.IsNullOrWhiteSpace(ImportingYear))
            goto Notify;

        if (ImportingYear!.Length != 4)
        {
            AddError(nameof(ImportingYear), loc.GetLocalizedString("Error_ImportingYear_Length"));
            goto Notify;
        }

        if (!int.TryParse(ImportingYear, out var year))
        {
            AddError(nameof(ImportingYear), loc.GetLocalizedString("Error_ImportingYear_NotNumber"));
            goto Notify;
        }

        if (year < 1500 || year > 2100)
            AddError(nameof(ImportingYear), loc.GetLocalizedString("Error_ImportingYear_Range"));

        Notify:
        UpdateErrorProperty(nameof(ImportingYear));
    }

    private void ValidateLNumber()
    {
        ClearErrors(nameof(LNumber));
        var loc = Localizer.Get();

        if (!string.IsNullOrWhiteSpace(LNumber) && !LNumber.All(char.IsDigit))
            AddError(nameof(LNumber), loc.GetLocalizedString("Error_LNumber_NotNumeric"));

        UpdateErrorProperty(nameof(LNumber));
    }

    private void ValidateLOrigin()
    {
        ClearErrors(nameof(LOrigin));
        var loc = Localizer.Get();

        if (LOrigin?.Length > 50)
            AddError(nameof(LOrigin), loc.GetLocalizedString("Error_LOrigin_TooLong"));

        UpdateErrorProperty(nameof(LOrigin));
    }

    private void ValidateLdaNumber()
    {
        ClearErrors(nameof(LDANumber));
        var loc = Localizer.Get();

        if (!string.IsNullOrWhiteSpace(LDANumber) && !LDANumber.All(char.IsDigit))
            AddError(nameof(LDANumber), loc.GetLocalizedString("Error_LDANumber_NotNumeric"));

        UpdateErrorProperty(nameof(LDANumber));
    }

    private void ValidateLdaOrigin()
    {
        ClearErrors(nameof(LDAOrigin));
        var loc = Localizer.Get();

        if (LDAOrigin?.Length > 50)
            AddError(nameof(LDAOrigin), loc.GetLocalizedString("Error_LDAOrigin_TooLong"));

        UpdateErrorProperty(nameof(LDAOrigin));
    }

    private void ValidateCreature()
    {
        ClearErrors(nameof(Creature));
        var loc = Localizer.Get();

        if (string.IsNullOrWhiteSpace(Creature))
            AddError(nameof(Creature), loc.GetLocalizedString("Error_Creature_Empty"));

        if (Creature?.Length > 100)
            AddError(nameof(Creature), loc.GetLocalizedString("Error_Creature_TooLong"));

        UpdateErrorProperty(nameof(Creature));
    }

    // ---------------------------------------------------------
    // RANGE-VALIDIERUNGEN (Wasserwerte / Längen)
    // ---------------------------------------------------------

    private void ValidateWaterAndSizes()
    {
        var loc = Localizer.Get();

        // pH
        if (Ph1 is < 0 or > 14)
            AddError(nameof(Ph1), loc.GetLocalizedString("Error_Ph_Range"));
        if (Ph2 is < 0 or > 14)
            AddError(nameof(Ph2), loc.GetLocalizedString("Error_Ph_Range"));

        // Temperatur
        if (Temp1 is < 0 or > 40)
            AddError(nameof(Temp1), loc.GetLocalizedString("Error_Temp_Range"));
        if (Temp2 is < 0 or > 40)
            AddError(nameof(Temp2), loc.GetLocalizedString("Error_Temp_Range"));

        // Härte
        if (Hardness1 is < 0 or > 50)
            AddError(nameof(Hardness1), loc.GetLocalizedString("Error_Hardness_Range"));
        if (Hardness2 is < 0 or > 50)
            AddError(nameof(Hardness2), loc.GetLocalizedString("Error_Hardness_Range"));

        if (CarboHardness1 is < 0 or > 50)
            AddError(nameof(CarboHardness1), loc.GetLocalizedString("Error_CarboHardness_Range"));
        if (CarboHardness2 is < 0 or > 50)
            AddError(nameof(CarboHardness2), loc.GetLocalizedString("Error_CarboHardness_Range"));

        // Becken / Längen
        if (BasinLength != null && BasinLength <= 0)
            AddError(nameof(BasinLength), loc.GetLocalizedString("Error_BasinLength_Positive"));

        if (BasinHeight != null && BasinHeight <= 0)
            AddError(nameof(BasinHeight), loc.GetLocalizedString("Error_BasinHeight_Positive"));

        if (FishLength != null && FishLength <= 0)
            AddError(nameof(FishLength), loc.GetLocalizedString("Error_FishLength_Positive"));

        if (PlantLength != null && PlantLength <= 0)
            AddError(nameof(PlantLength), loc.GetLocalizedString("Error_PlantLength_Positive"));

        // Nur PropertyChanged für die betroffenen Properties auslösen
        UpdateErrorProperty(nameof(Ph1));
        UpdateErrorProperty(nameof(Ph2));
        UpdateErrorProperty(nameof(Temp1));
        UpdateErrorProperty(nameof(Temp2));
        UpdateErrorProperty(nameof(Hardness1));
        UpdateErrorProperty(nameof(Hardness2));
        UpdateErrorProperty(nameof(CarboHardness1));
        UpdateErrorProperty(nameof(CarboHardness2));
        UpdateErrorProperty(nameof(BasinLength));
        UpdateErrorProperty(nameof(BasinHeight));
        UpdateErrorProperty(nameof(FishLength));
        UpdateErrorProperty(nameof(PlantLength));
    }

    // ---------------------------------------------------------
    // GESAMTVALIDIERUNG
    // ---------------------------------------------------------

    public bool IsValid()
    {
        // Pflicht / Taxonomie
        ValidateSpeciesName();
        ValidateGenusId();
        ValidateCountId();
        ValidateCreature();

        // Jahre
        ValidateValidYear();
        ValidateAuthorYear();
        ValidateImportingYear();

        // Namen / Nummern
        ValidateSubspecies();
        ValidateDivers();
        ValidateTradeName();
        ValidateImporter();
        ValidateLNumber();
        ValidateLOrigin();
        ValidateLdaNumber();
        ValidateLdaOrigin();

        // Wasser / Längen
        ValidateWaterAndSizes();

        return !_errors.Values.Any(list => list.Count > 0);
    }
}
