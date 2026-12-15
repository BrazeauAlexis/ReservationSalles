namespace ReservationSalles.Modeles;

/// <summary>
/// Étudiant inscrit pouvant réserver des salles d'étude et emprunter de l'équipement.
/// </summary>
public class Etudiant
{
    /// <summary>Matricule unique de l'étudiant (sert à l'identification).</summary>
    public string Matricule { get; }

    /// <summary>Nom complet de l'étudiant.</summary>
    public string Nom { get; }

    public Etudiant(string matricule, string nom)
    {
        Matricule = matricule;
        Nom = nom;
    }

    public override string ToString() => $"{Nom} ({Matricule})";
}
