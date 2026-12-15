namespace ReservationSalles.Modeles;

/// <summary>
/// Prêt d'un équipement à un étudiant. L'emprunt est actif tant que l'équipement n'est pas retourné.
/// </summary>
public class Emprunt
{
    public int Id { get; }
    public Etudiant Etudiant { get; }
    public Equipement Equipement { get; }
    public DateTime DateEmprunt { get; }
    public DateTime DateRetourPrevue { get; }

    /// <summary>Date réelle du retour; null tant que l'équipement est encore emprunté.</summary>
    public DateTime? DateRetour { get; private set; }

    public bool EstActif => DateRetour is null;

    public Emprunt(int id, Etudiant etudiant, Equipement equipement, DateTime dateEmprunt, DateTime dateRetourPrevue)
    {
        Id = id;
        Etudiant = etudiant;
        Equipement = equipement;
        DateEmprunt = dateEmprunt;
        DateRetourPrevue = dateRetourPrevue;
    }

    public void MarquerRetourne(DateTime dateRetour)
    {
        DateRetour = dateRetour;
    }

    public override string ToString()
    {
        string statut = EstActif ? $"à retourner le {DateRetourPrevue:yyyy-MM-dd}" : $"retourné le {DateRetour:yyyy-MM-dd}";
        return $"#{Id} - {Equipement.Code} ({Equipement.Description}), {statut}";
    }
}
