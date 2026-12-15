using ReservationSalles.Donnees;
using ReservationSalles.Modeles;

namespace ReservationSalles.Services;

/// <summary>
/// Règles d'affaires liées aux salles d'étude : recherche des salles libres
/// (diagramme de séquence 1).
/// </summary>
public class SalleService
{
    public static readonly TimeOnly HeureOuverture = new(8, 0);
    public static readonly TimeOnly HeureFermeture = new(22, 0);
    public static readonly TimeSpan DureeMaximale = TimeSpan.FromHours(3);

    private readonly DepotDonnees _depot;

    public SalleService(DepotDonnees depot)
    {
        _depot = depot;
    }

    /// <summary>
    /// Retourne les salles assez grandes pour le groupe et libres pendant toute la plage demandée.
    /// </summary>
    /// <exception cref="InvalidOperationException">Si la plage horaire ne respecte pas les règles.</exception>
    public List<Salle> ObtenirSallesDisponibles(DateTime debut, DateTime fin, int nombrePersonnes)
    {
        ValiderPlageHoraire(debut, fin);

        return _depot.Salles
            .Where(salle => salle.Capacite >= nombrePersonnes)
            .Where(salle => EstDisponible(salle, debut, fin))
            .OrderBy(salle => salle.Capacite)
            .ToList();
    }

    /// <summary>Vrai si aucune réservation active de la salle ne chevauche la plage.</summary>
    private bool EstDisponible(Salle salle, DateTime debut, DateTime fin)
    {
        return !_depot.Reservations.Any(r => r.Salle == salle && r.Chevauche(debut, fin));
    }

    /// <summary>
    /// Vérifie qu'une plage horaire est réservable : dans le futur, sur une seule journée,
    /// pendant les heures d'ouverture et d'au plus 3 heures.
    /// </summary>
    /// <exception cref="InvalidOperationException">Avec un message expliquant la règle non respectée.</exception>
    private static void ValiderPlageHoraire(DateTime debut, DateTime fin)
    {
        if (fin <= debut)
        {
            throw new InvalidOperationException("L'heure de fin doit être après l'heure de début.");
        }
        if (debut < DateTime.Now)
        {
            throw new InvalidOperationException("Impossible de réserver dans le passé.");
        }
        if (debut.Date != fin.Date)
        {
            throw new InvalidOperationException("La réservation doit commencer et finir la même journée.");
        }
        if (TimeOnly.FromDateTime(debut) < HeureOuverture || TimeOnly.FromDateTime(fin) > HeureFermeture)
        {
            throw new InvalidOperationException($"Les salles sont ouvertes de {HeureOuverture:HH:mm} à {HeureFermeture:HH:mm}.");
        }
        if (fin - debut > DureeMaximale)
        {
            throw new InvalidOperationException($"La durée maximale d'une réservation est de {DureeMaximale.TotalHours} heures.");
        }
    }
}
