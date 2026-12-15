namespace ReservationSalles.Modeles;

/// <summary>
/// Réservation d'une salle par un étudiant pour une plage horaire précise.
/// </summary>
public class Reservation
{
    public int Id { get; }
    public Etudiant Etudiant { get; }
    public Salle Salle { get; }
    public DateTime Debut { get; }
    public DateTime Fin { get; }
    public int NombrePersonnes { get; }

    /// <summary>Une réservation annulée libère la salle mais reste dans l'historique.</summary>
    public bool EstAnnulee { get; private set; }

    public Reservation(int id, Etudiant etudiant, Salle salle, DateTime debut, DateTime fin, int nombrePersonnes)
    {
        Id = id;
        Etudiant = etudiant;
        Salle = salle;
        Debut = debut;
        Fin = fin;
        NombrePersonnes = nombrePersonnes;
    }

    /// <summary>
    /// Indique si cette réservation (active) occupe la salle pendant la plage [debut, fin[.
    /// Deux plages qui se touchent (ex. 10h-12h et 12h-13h) ne se chevauchent pas.
    /// </summary>
    public bool Chevauche(DateTime debut, DateTime fin)
    {
        return !EstAnnulee && debut < Fin && fin > Debut;
    }

    public void Annuler()
    {
        EstAnnulee = true;
    }

    public override string ToString()
    {
        string statut = EstAnnulee ? " [ANNULÉE]" : "";
        return $"#{Id} - Salle {Salle.Code} le {Debut:yyyy-MM-dd} de {Debut:HH:mm} à {Fin:HH:mm} "
             + $"({NombrePersonnes} pers.){statut}";
    }
}
