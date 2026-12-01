namespace SpravochnikLekarya;

/// <summary>
/// Данные, отображаемые в учебном макете листка-вкладыша.
/// Пустые сведения не заменяются медицинскими рекомендациями.
/// </summary>
public sealed record MedicineInstructionData
{
    public string Name { get; init; } = "Не указано";
    public string ActiveIngredient { get; init; } = "Не указано";
    public string Category { get; init; } = "Не указано";
    public string PharmaceuticalForm { get; init; } = "Не указано";
    public string CompositionFull { get; init; } = "";
    public string Description { get; init; } = "";
    public string Indications { get; init; } = "";
    public string Contraindications { get; init; } = "";
    public string Precautions { get; init; } = "";
    public string Instructions { get; init; } = "";
    public string SideEffects { get; init; } = "";
    public string StorageConditions { get; init; } = "";
    public string PackageContents { get; init; } = "";
    public string InformationSource { get; init; } = "";
}
