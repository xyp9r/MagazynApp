namespace Magazyn.Server.Models;

/// <summary>Materiał przechowywany w magazynie.</summary>
public class Material
{
    public int Id { get; set; }

    /// <summary>Nazwa materiału (wymagana).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Jednostka miary, np. szt., kg, m.</summary>
    public string Unit { get; set; } = "szt.";

    /// <summary>Aktualny stan magazynowy (nie może być ujemny).</summary>
    public int Quantity { get; set; }

    /// <summary>Minimalny stan, poniżej którego materiał trafia na listę niskich stanów.</summary>
    public int MinQuantity { get; set; }
}
