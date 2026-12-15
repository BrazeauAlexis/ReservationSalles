namespace ReservationSalles.Modeles;

/// <summary>
/// Local de travail en équipe qui peut être réservé pour une plage horaire.
/// </summary>
public class Salle
{
    /// <summary>Code du local (ex. « B-201 »).</summary>
    public string Code { get; }

    /// <summary>Nombre maximal de personnes admises dans la salle.</summary>
    public int Capacite { get; }

    /// <summary>Pavillon ou endroit où se trouve la salle.</summary>
    public string Emplacement { get; }

    public Salle(string code, int capacite, string emplacement)
    {
        Code = code;
        Capacite = capacite;
        Emplacement = emplacement;
    }

    public override string ToString() => $"{Code} - {Emplacement} ({Capacite} places)";
}
