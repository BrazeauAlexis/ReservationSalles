using ReservationSalles.Donnees;
using ReservationSalles.Modeles;

namespace ReservationSalles.Services;

/// <summary>
/// Règles d'affaires du prêt de matériel informatique (diagramme de séquence 3).
/// </summary>
public class EmpruntService
{
    // Un étudiant ne peut pas avoir plus de 2 équipements en même temps, pour 7 jours maximum
    public const int EmpruntsActifsMaximum = 2;
    public const int DureePretEnJours = 7;

    private readonly DepotDonnees _depot;

    public EmpruntService(DepotDonnees depot)
    {
        _depot = depot;
    }

    /// <summary>Retourne les équipements du type demandé qui ne sont pas présentement empruntés.</summary>
    public List<Equipement> ObtenirEquipementsDisponibles(TypeEquipement type)
    {
        List<Equipement> disponibles = new List<Equipement>();
        foreach (Equipement equipement in _depot.Equipements)
        {
            if (equipement.Type == type && !EstEmprunte(equipement))
            {
                disponibles.Add(equipement);
            }
        }
        return disponibles;
    }

    /// <summary>
    /// Prête un équipement à l'étudiant pour 7 jours, si l'équipement est libre et que
    /// l'étudiant n'a pas atteint la limite d'emprunts actifs.
    /// Si une règle n'est pas respectée, une InvalidOperationException explique pourquoi.
    /// </summary>
    public Emprunt EmprunterEquipement(Etudiant etudiant, string codeEquipement)
    {
        Equipement? equipement = _depot.TrouverEquipement(codeEquipement);
        if (equipement == null)
        {
            throw new InvalidOperationException($"L'équipement « {codeEquipement} » n'existe pas.");
        }

        if (EstEmprunte(equipement))
        {
            throw new InvalidOperationException($"L'équipement {equipement.Code} est déjà emprunté.");
        }

        if (CompterEmpruntsActifs(etudiant) >= EmpruntsActifsMaximum)
        {
            throw new InvalidOperationException(
                $"Vous avez déjà {EmpruntsActifsMaximum} emprunts en cours. Retournez un équipement avant d'en emprunter un autre.");
        }

        // La date de retour est calculée à partir d'aujourd'hui (sans l'heure)
        DateTime maintenant = DateTime.Now;
        DateTime dateRetourPrevue = maintenant.Date.AddDays(DureePretEnJours);

        int id = _depot.GenererIdEmprunt();
        Emprunt emprunt = new Emprunt(id, etudiant, equipement, maintenant, dateRetourPrevue);
        _depot.Emprunts.Add(emprunt);
        return emprunt;
    }

    /// <summary>Vrai si l'équipement est entre les mains d'un étudiant (emprunt pas encore retourné).</summary>
    private bool EstEmprunte(Equipement equipement)
    {
        foreach (Emprunt emprunt in _depot.Emprunts)
        {
            if (emprunt.Equipement == equipement && emprunt.EstActif)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>Compte les emprunts que l'étudiant n'a pas encore retournés.</summary>
    private int CompterEmpruntsActifs(Etudiant etudiant)
    {
        int total = 0;
        foreach (Emprunt emprunt in _depot.Emprunts)
        {
            if (emprunt.Etudiant == etudiant && emprunt.EstActif)
            {
                total++;
            }
        }
        return total;
    }
}
