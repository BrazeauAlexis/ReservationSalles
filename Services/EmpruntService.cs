using ReservationSalles.Donnees;
using ReservationSalles.Modeles;

namespace ReservationSalles.Services;

/// <summary>
/// Règles d'affaires du prêt de matériel informatique (diagramme de séquence 3).
/// </summary>
public class EmpruntService
{
    public const int EmpruntsActifsMaximum = 2;
    public static readonly TimeSpan DureePret = TimeSpan.FromDays(7);

    private readonly DepotDonnees _depot;

    public EmpruntService(DepotDonnees depot)
    {
        _depot = depot;
    }

    /// <summary>Retourne les équipements du type demandé qui ne sont pas présentement empruntés.</summary>
    public List<Equipement> ObtenirEquipementsDisponibles(TypeEquipement type)
    {
        return _depot.Equipements
            .Where(equipement => equipement.Type == type && !EstEmprunte(equipement))
            .ToList();
    }

    /// <summary>
    /// Prête un équipement à l'étudiant pour 7 jours, si l'équipement est libre et que
    /// l'étudiant n'a pas atteint la limite d'emprunts actifs.
    /// </summary>
    /// <returns>L'emprunt créé et ajouté au dépôt.</returns>
    /// <exception cref="InvalidOperationException">Avec la raison du refus si une règle n'est pas respectée.</exception>
    public Emprunt EmprunterEquipement(Etudiant etudiant, string codeEquipement)
    {
        Equipement equipement = _depot.TrouverEquipement(codeEquipement)
            ?? throw new InvalidOperationException($"L'équipement « {codeEquipement} » n'existe pas.");

        if (EstEmprunte(equipement))
        {
            throw new InvalidOperationException($"L'équipement {equipement.Code} est déjà emprunté.");
        }

        int empruntsActifs = _depot.Emprunts.Count(e => e.Etudiant == etudiant && e.EstActif);
        if (empruntsActifs >= EmpruntsActifsMaximum)
        {
            throw new InvalidOperationException(
                $"Vous avez déjà {EmpruntsActifsMaximum} emprunts en cours. Retournez un équipement avant d'en emprunter un autre.");
        }

        DateTime maintenant = DateTime.Now;
        var emprunt = new Emprunt(_depot.GenererIdEmprunt(), etudiant, equipement, maintenant, maintenant.Date + DureePret);
        _depot.Emprunts.Add(emprunt);
        return emprunt;
    }

    private bool EstEmprunte(Equipement equipement)
    {
        return _depot.Emprunts.Any(e => e.Equipement == equipement && e.EstActif);
    }
}
