using ReservationSalles.Donnees;
using ReservationSalles.Modeles;

namespace ReservationSalles.Services;

/// <summary>
/// Dossier de l'étudiant : consultation de ses réservations et emprunts, annulation
/// d'une réservation et retour d'un équipement (diagramme de séquence 4).
/// </summary>
public class DossierService
{
    private readonly DepotDonnees _depot;

    public DossierService(DepotDonnees depot)
    {
        _depot = depot;
    }

    /// <summary>Retourne toutes les réservations de l'étudiant (y compris celles annulées).</summary>
    public List<Reservation> ObtenirReservations(Etudiant etudiant)
    {
        List<Reservation> resultat = new List<Reservation>();
        foreach (Reservation reservation in _depot.Reservations)
        {
            if (reservation.Etudiant == etudiant)
            {
                resultat.Add(reservation);
            }
        }
        return resultat;
    }

    /// <summary>Retourne tous les emprunts de l'étudiant (en cours et déjà retournés).</summary>
    public List<Emprunt> ObtenirEmprunts(Etudiant etudiant)
    {
        List<Emprunt> resultat = new List<Emprunt>();
        foreach (Emprunt emprunt in _depot.Emprunts)
        {
            if (emprunt.Etudiant == etudiant)
            {
                resultat.Add(emprunt);
            }
        }
        return resultat;
    }

    /// <summary>
    /// Annule une réservation. L'étudiant peut seulement annuler ses propres réservations,
    /// et seulement si elles ne sont pas déjà commencées.
    /// </summary>
    public void AnnulerReservation(Etudiant etudiant, int idReservation)
    {
        Reservation? reservation = null;
        foreach (Reservation r in _depot.Reservations)
        {
            if (r.Id == idReservation)
            {
                reservation = r;
            }
        }

        // On donne le même message si la réservation n'existe pas ou appartient à quelqu'un d'autre,
        // pour ne pas révéler les réservations des autres étudiants
        if (reservation == null || reservation.Etudiant != etudiant)
        {
            throw new InvalidOperationException($"Vous n'avez aucune réservation #{idReservation}.");
        }
        if (reservation.EstAnnulee)
        {
            throw new InvalidOperationException("Cette réservation est déjà annulée.");
        }
        if (reservation.Debut <= DateTime.Now)
        {
            throw new InvalidOperationException("Impossible d'annuler une réservation déjà commencée ou passée.");
        }

        reservation.Annuler();
    }

    /// <summary>
    /// Enregistre le retour d'un équipement emprunté par l'étudiant.
    /// L'équipement redevient alors disponible pour les autres.
    /// </summary>
    public void RetournerEquipement(Etudiant etudiant, int idEmprunt)
    {
        Emprunt? emprunt = null;
        foreach (Emprunt e in _depot.Emprunts)
        {
            if (e.Id == idEmprunt)
            {
                emprunt = e;
            }
        }

        if (emprunt == null || emprunt.Etudiant != etudiant)
        {
            throw new InvalidOperationException($"Vous n'avez aucun emprunt #{idEmprunt}.");
        }
        if (!emprunt.EstActif)
        {
            throw new InvalidOperationException("Cet équipement a déjà été retourné.");
        }

        emprunt.MarquerRetourne(DateTime.Now);
    }
}
