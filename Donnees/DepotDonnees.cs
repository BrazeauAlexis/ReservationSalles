using ReservationSalles.Modeles;

namespace ReservationSalles.Donnees;

/// <summary>
/// Stockage en mémoire de toutes les données de l'application.
/// Les données sont réinitialisées à chaque lancement (aucune base de données).
/// </summary>
public class DepotDonnees
{
    public List<Etudiant> Etudiants { get; } = new();
    public List<Salle> Salles { get; } = new();
    public List<Equipement> Equipements { get; } = new();
    public List<Reservation> Reservations { get; } = new();
    public List<Emprunt> Emprunts { get; } = new();

    private int _prochainIdReservation = 1;
    private int _prochainIdEmprunt = 1;

    public DepotDonnees()
    {
        ChargerDonneesDemo();
    }

    public int GenererIdReservation() => _prochainIdReservation++;

    public int GenererIdEmprunt() => _prochainIdEmprunt++;

    /// <summary>Retourne l'étudiant correspondant au matricule, ou null s'il n'existe pas.</summary>
    public Etudiant? TrouverEtudiant(string matricule)
    {
        foreach (Etudiant etudiant in Etudiants)
        {
            if (etudiant.Matricule == matricule)
            {
                return etudiant;
            }
        }
        return null;
    }

    /// <summary>Recherche une salle par son code (« b-201 » trouve aussi « B-201 »).</summary>
    public Salle? TrouverSalle(string code)
    {
        foreach (Salle salle in Salles)
        {
            if (salle.Code.ToUpper() == code.ToUpper())
            {
                return salle;
            }
        }
        return null;
    }

    /// <summary>Recherche un équipement par son code, sans tenir compte des majuscules.</summary>
    public Equipement? TrouverEquipement(string code)
    {
        foreach (Equipement equipement in Equipements)
        {
            if (equipement.Code.ToUpper() == code.ToUpper())
            {
                return equipement;
            }
        }
        return null;
    }

    /// <summary>
    /// Remplit le dépôt avec des étudiants, des salles et du matériel fictifs
    /// pour pouvoir tester l'application dès son lancement.
    /// </summary>
    private void ChargerDonneesDemo()
    {
        Etudiants.Add(new Etudiant("2401001", "Marie Tremblay"));
        Etudiants.Add(new Etudiant("2401002", "Samuel Gagnon"));
        Etudiants.Add(new Etudiant("2401003", "Alexis Brazeau"));

        Salles.Add(new Salle("B-201", 4, "Pavillon B, 2e étage"));
        Salles.Add(new Salle("B-202", 6, "Pavillon B, 2e étage"));
        Salles.Add(new Salle("B-305", 8, "Pavillon B, 3e étage"));
        Salles.Add(new Salle("L-110", 10, "Bibliothèque, rez-de-chaussée"));

        Equipements.Add(new Equipement("PC-001", "Dell Latitude 5440", TypeEquipement.OrdinateurPortable, LieuPret.Bibliotheque));
        Equipements.Add(new Equipement("PC-002", "Dell Latitude 5440", TypeEquipement.OrdinateurPortable, LieuPret.Bibliotheque));
        Equipements.Add(new Equipement("PC-003", "Lenovo ThinkPad T14", TypeEquipement.OrdinateurPortable, LieuPret.DepartementTechnique));
        Equipements.Add(new Equipement("TAB-001", "iPad 10e génération", TypeEquipement.Tablette, LieuPret.Bibliotheque));
        Equipements.Add(new Equipement("TAB-002", "Samsung Galaxy Tab S9", TypeEquipement.Tablette, LieuPret.DepartementTechnique));

        // Réservation existante demain de 10 h à 12 h, utile pour tester la détection des conflits.
        DateTime demain = DateTime.Today.AddDays(1);
        Reservations.Add(new Reservation(GenererIdReservation(), Etudiants[0], Salles[0],
            demain.AddHours(10), demain.AddHours(12), 3));
    }
}
