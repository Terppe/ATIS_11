using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ATIS.Interfaces;
using ATIS.Views.Base;

namespace ATIS.Models;


public class Tbl81Image : ObservableObject, IDataService.IAuditable, IHierarchicalEntity
{
    // ---------------------------------------------------------
    // PRIMARY KEY
    // ---------------------------------------------------------
    [Key]
    public int ImageId { get; set; }

    // ---------------------------------------------------------
    // SpeciesId (Pflicht)
    // ---------------------------------------------------------
    private int? _speciesId;
    public int? SpeciesId
    {
        get => _speciesId;
        set => SetProperty(ref _speciesId, value);
    }

    public Tbl75Species? Species { get; set; }

    [NotMapped]
    public string? GenusName => Species?.GenusName;

    [NotMapped]
    public string? SpeciesName => Species?.SpeciesName;

    [NotMapped]
    public string? Subspecies => Species?.Subspecies;

    [NotMapped]
    public string? Divers => Species?.Divers;

    [NotMapped]
    public string GenusSpeciesFullName => string.Join(" ",
        new[] { GenusName, SpeciesName, Subspecies, Divers }
            .Where(x => !string.IsNullOrWhiteSpace(x)));

    [NotMapped]
    public string AssociationDisplayName { get; set; } = "";

    // ---------------------------------------------------------
    // FIELDS
    // ---------------------------------------------------------

    public int? FoodId { get; set; }
    public int? DiseaseId { get; set; }
    public int? MiscellaneousId { get; set; }
    public int? UserProfileId { get; set; }

    // ---------------------------------------------------------                  
    // CountId
    // ---------------------------------------------------------                  
    [Required]
    public int CountId { get; set; }

    // ---------------------------------------------------------                  
    // Valid
    // ---------------------------------------------------------                  
    private bool? _valid;
    public bool? Valid
    {
        get => _valid;
        set => SetProperty(ref _valid, value);
    }

    private string? _validYear;
    [StringLength(4)]
    public string? ValidYear
    {
        get => _validYear;
        set
        {
            if (SetProperty(ref _validYear, value))
                ValidateValidYear();
        }
    }

    private DateTime? _shotDate;
    public DateTime? ShotDate
    {
        get => _shotDate;
        set
        {
            if (SetProperty(ref _shotDate, value))
            {
                OnPropertyChanged(nameof(ShotDateOffset));
            }
        }
    }

    [NotMapped]
    public DateTimeOffset? ShotDateOffset
    {
        get => ShotDate.HasValue ? new DateTimeOffset(ShotDate.Value) : null;
        set
        {
            var newValue = value?.DateTime;
            if (ShotDate != newValue)
            {
                ShotDate = newValue;
                OnPropertyChanged();
            }
        }
    }
    // ---------------------------------------------------------
    // Info
    // ---------------------------------------------------------

    [StringLength(100)]
    private string? _info;
    public string? Info
    {
        get => _info;
        set => SetProperty(ref _info, value);
    }

    private string? _translatedInfo;
    [NotMapped]
    public string? TranslatedInfo
    {
        get => _translatedInfo;
        set
        {
            if (SetProperty(ref _translatedInfo, value))
                OnPropertyChanged(nameof(InfoForDisplay));
        }
    }
    [NotMapped]
    public string? InfoForDisplay => TranslatedInfo ?? Info;


    //private string? _infoError;
    //[NotMapped]
    //public string? InfoError
    //{
    //    get => _infoError;
    //    set => SetProperty(ref _infoError, value);
    //}

    //private bool _hasInfoError;
    //[NotMapped]
    //public bool HasInfoError
    //{
    //    get => _hasInfoError;
    //    set => SetProperty(ref _hasInfoError, value);
    //}


    [StringLength(50)]
    public string Writer { get; set; } = string.Empty;
    public DateTime WriterDate { get; set; }

    [StringLength(50)]
    public string Updater { get; set; } = string.Empty;
    public DateTime UpdaterDate { get; set; }

    private string? _memo;
    [StringLength(1000)]
    public string? Memo
    {
        get => _memo;
        set
        {
            if (SetProperty(ref _memo, value))
                ValidateMemo();
        }
    }
    private string? _translatedMemo;

    [NotMapped]
    public string? TranslatedMemo
    {
        get => _translatedMemo;
        set
        {
            if (SetProperty(ref _translatedMemo, value))
                OnPropertyChanged(nameof(MemoForDisplay));
        }
    }

    [NotMapped]
    public string? MemoForDisplay => TranslatedMemo ?? Memo;
    public byte[]? ImageData { get; set; }

    [StringLength(50)]
    private string? _imageMimeType;
    [StringLength(50)]
    public string? ImageMimeType
    {
        get => _imageMimeType;
        set => SetProperty(ref _imageMimeType, value);
    }
    private byte[]? _filestream;
    public byte[]? Filestream
    {
        get => _filestream;
        set => SetProperty(ref _filestream, value);
    }
    private Guid _filestreamId;
    public Guid FilestreamId
    {
        get => _filestreamId;
        set => SetProperty(ref _filestreamId, value);
    }
    // ---------------------------------------------------------
    // NAVIGATION
    // ---------------------------------------------------------

    // (Food, Disease, Misc kommen später als Modelle)
    [NotMapped] public string? FoodName { get; set; }
    [NotMapped] public string? DiseaseName { get; set; }
    [NotMapped] public string? MiscName { get; set; }

    // ---------------------------------------------------------
    // ERROR DICTIONARY (wie Subtribus)
    // ---------------------------------------------------------
    private readonly Dictionary<string, List<string>> _errors = new();

    public IReadOnlyDictionary<string, List<string>> Errors => _errors;

    private void AddError(string property, string message)
    {
        if (!_errors.ContainsKey(property))
            _errors[property] = new List<string>();

        if (!_errors[property].Contains(message))
            _errors[property].Add(message);

        OnPropertyChanged(nameof(HasErrors));
        OnPropertyChanged($"{property}Error");
        OnPropertyChanged($"Has{property}Error");
    }

    private void ClearErrors(string property)
    {
        if (_errors.ContainsKey(property))
        {
            _errors.Remove(property);
            OnPropertyChanged(nameof(HasErrors));
            OnPropertyChanged($"{property}Error");
            OnPropertyChanged($"Has{property}Error");
        }
    }

    public bool HasErrors => _errors.Count > 0;


    // ---------------------------------------------------------
    // VALIDATION
    // ---------------------------------------------------------
    private void ValidateValidYear()
    {
        ClearErrors(nameof(ValidYear));

        if (!string.IsNullOrWhiteSpace(ValidYear) && ValidYear.Length != 4)
            AddError(nameof(ValidYear), "Year must be 4 digits.");
    }

    private void ValidateInfo()
    {
        ClearErrors(nameof(Info));

        if (!string.IsNullOrWhiteSpace(Info) && Info.Length > 100)
            AddError(nameof(Info), "Max length is 100.");
    }

    private void ValidateMemo()
    {
        ClearErrors(nameof(Memo));

        if (!string.IsNullOrWhiteSpace(Memo) && Memo.Length > 1000)
            AddError(nameof(Memo), "Max length is 1000.");
    }

    // ---------------------------------------------------------
    // ERROR PROPERTIES
    // ---------------------------------------------------------
    [NotMapped]
    public string? ValidYearError => _errors.ContainsKey(nameof(ValidYear)) ? string.Join("; ", _errors[nameof(ValidYear)]) : null;

    [NotMapped]
    public bool HasValidYearError => _errors.ContainsKey(nameof(ValidYear));

    [NotMapped]
    public string? InfoError => _errors.ContainsKey(nameof(Info)) ? string.Join("; ", _errors[nameof(Info)]) : null;


    [NotMapped]
    public bool HasInfoError => _errors.ContainsKey(nameof(Info));

    [NotMapped]
    public string? MemoError => _errors.ContainsKey(nameof(Memo)) ? string.Join("; ", _errors[nameof(Memo)]) : null;

    [NotMapped]
    public bool HasMemoError => _errors.ContainsKey(nameof(Memo));

    // ---------------------------------------------------------
    // IHierarchicalEntity
    // ---------------------------------------------------------
    public int GetEntityId() => ImageId;

    public string GetDisplayName() =>
        !string.IsNullOrWhiteSpace(Info)
            ? Info
            : $"Image {ImageId}";
}
