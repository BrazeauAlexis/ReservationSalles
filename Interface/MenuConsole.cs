using System.Globalization;
using ReservationSalles.Donnees;
using ReservationSalles.Modeles;
using ReservationSalles.Services;

namespace ReservationSalles.Interface;

/// <summary>
/// Interface console : identifie l'étudiant, affiche le menu principal et
/// transmet chaque choix au service approprié.
/// </summary>
public class MenuConsole
{
    private readonly DepotDonnees _depot;
    private readonly SalleService _salleService;
    private readonly EmpruntService _empruntService;
    private readonly DossierService _dossierService;
    private Etudiant _etudiant = null!;

    public MenuConsole(DepotDonnees depot)
    {
        _depot = depot;
        _salleService = new SalleService(depot);
        _empruntService = new EmpruntService(depot);
        _dossierService = new DossierService(depot);
    }

    /// <summary>Point d'entrée de l'interface : boucle sur le menu jusqu'à ce que l'étudiant quitte.</summary>
    public void Demarrer()
    {
        Console.WriteLine("=== Réservation de salles d'étude et d'équipement informatique ===");
        _etudiant = Identifier();
        Console.WriteLine($"Bienvenue, {_etudiant.Nom}!");

        bool continuer = true;
        while (continuer)
        {
            AfficherMenu();
            string choix = Lire("Votre choix : ");
            Console.WriteLine();

            switch (choix)
            {
                case "1":
                    ConsulterSallesDisponibles();
                    break;
                case "2":
                    ReserverSalle();
                    break;
                case "3":
                    EmprunterEquipement();
                    break;
                case "4":
                    GererDossier();
                    break;
                case "0":
                    continuer = false;
                    break;
                default:
                    Console.WriteLine("Choix invalide.");
                    break;
            }
        }

        Console.WriteLine("Au revoir!");
    }

    private static void AfficherMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. Consulter les salles disponibles");
        Console.WriteLine("2. Réserver une salle");
        Console.WriteLine("3. Emprunter un équipement");
        Console.WriteLine("4. Mes réservations et emprunts (annuler / retourner)");
        Console.WriteLine("0. Quitter");
    }

    /// <summary>Demande le matricule jusqu'à ce qu'il corresponde à un étudiant connu.</summary>
    private Etudiant Identifier()
    {
        while (true)
        {
            string matricule = Lire("Entrez votre matricule : ");
            Etudiant? etudiant = _depot.TrouverEtudiant(matricule);
            if (etudiant is not null)
            {
                return etudiant;
            }
            Console.WriteLine("Matricule introuvable. Essayez 2401001, 2401002 ou 2401003.");
        }
    }

    // ----- Salles (diagrammes de séquence 1 et 2) -----

    /// <summary>Demande une plage horaire et un nombre de personnes, puis affiche les salles libres.</summary>
    private void ConsulterSallesDisponibles()
    {
        Console.WriteLine("--- Salles disponibles ---");
        (DateTime debut, DateTime fin) = LirePlageHoraire();
        int nombrePersonnes = LireEntierPositif("Nombre de personnes : ");

        try
        {
            List<Salle> salles = _salleService.ObtenirSallesDisponibles(debut, fin, nombrePersonnes);
            if (salles.Count == 0)
            {
                Console.WriteLine("Aucune salle disponible pour cette plage horaire.");
                return;
            }

            Console.WriteLine($"Salles libres le {debut:yyyy-MM-dd} de {debut:HH:mm} à {fin:HH:mm} :");
            foreach (Salle salle in salles)
            {
                Console.WriteLine($"  {salle}");
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Erreur : {ex.Message}");
        }
    }

    /// <summary>Demande les informations de réservation et affiche la confirmation ou la raison du refus.</summary>
    private void ReserverSalle()
    {
        Console.WriteLine("--- Réserver une salle ---");
        foreach (Salle salle in _depot.Salles)
        {
            Console.WriteLine($"  {salle}");
        }

        string codeSalle = Lire("Code de la salle : ");
        (DateTime debut, DateTime fin) = LirePlageHoraire();
        int nombrePersonnes = LireEntierPositif("Nombre de personnes : ");

        try
        {
            Reservation reservation = _salleService.ReserverSalle(_etudiant, codeSalle, debut, fin, nombrePersonnes);
            Console.WriteLine("Réservation confirmée!");
            Console.WriteLine($"  {reservation}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Réservation refusée : {ex.Message}");
        }
    }

    // ----- Équipement (diagramme de séquence 3) -----

    /// <summary>Affiche le matériel libre du type choisi, puis prête l'équipement sélectionné.</summary>
    private void EmprunterEquipement()
    {
        Console.WriteLine("--- Emprunter un équipement ---");
        Console.WriteLine("1. Ordinateur portable");
        Console.WriteLine("2. Tablette");
        TypeEquipement type;
        while (true)
        {
            string choix = Lire("Type d'équipement : ");
            if (choix == "1") { type = TypeEquipement.OrdinateurPortable; break; }
            if (choix == "2") { type = TypeEquipement.Tablette; break; }
            Console.WriteLine("Choix invalide.");
        }

        List<Equipement> disponibles = _empruntService.ObtenirEquipementsDisponibles(type);
        if (disponibles.Count == 0)
        {
            Console.WriteLine("Aucun équipement de ce type n'est disponible pour le moment.");
            return;
        }

        Console.WriteLine("Équipements disponibles :");
        foreach (Equipement equipement in disponibles)
        {
            Console.WriteLine($"  {equipement}");
        }

        string code = Lire("Code de l'équipement : ");
        try
        {
            Emprunt emprunt = _empruntService.EmprunterEquipement(_etudiant, code);
            Console.WriteLine("Emprunt confirmé!");
            Console.WriteLine($"  À récupérer : {emprunt.Equipement.NomLieu}");
            Console.WriteLine($"  Retour prévu le {emprunt.DateRetourPrevue:yyyy-MM-dd}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Emprunt refusé : {ex.Message}");
        }
    }

    // ----- Dossier de l'étudiant (diagramme de séquence 4) -----

    /// <summary>Affiche les réservations et emprunts de l'étudiant, puis propose d'en annuler ou d'en retourner un.</summary>
    private void GererDossier()
    {
        Console.WriteLine("--- Mes réservations ---");
        List<Reservation> reservations = _dossierService.ObtenirReservations(_etudiant);
        if (reservations.Count == 0)
        {
            Console.WriteLine("  Aucune réservation.");
        }
        foreach (Reservation reservation in reservations)
        {
            Console.WriteLine($"  {reservation}");
        }

        Console.WriteLine("--- Mes emprunts ---");
        List<Emprunt> emprunts = _dossierService.ObtenirEmprunts(_etudiant);
        if (emprunts.Count == 0)
        {
            Console.WriteLine("  Aucun emprunt.");
        }
        foreach (Emprunt emprunt in emprunts)
        {
            Console.WriteLine($"  {emprunt}");
        }

        Console.WriteLine();
        Console.WriteLine("1. Annuler une réservation");
        Console.WriteLine("2. Retourner un équipement");
        Console.WriteLine("0. Retour au menu");
        string choix = Lire("Votre choix : ");

        try
        {
            if (choix == "1")
            {
                int id = LireEntierPositif("Numéro de la réservation : ");
                _dossierService.AnnulerReservation(_etudiant, id);
                Console.WriteLine("Réservation annulée. La salle est de nouveau disponible.");
            }
            else if (choix == "2")
            {
                int id = LireEntierPositif("Numéro de l'emprunt : ");
                _dossierService.RetournerEquipement(_etudiant, id);
                Console.WriteLine("Retour enregistré. Merci!");
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Erreur : {ex.Message}");
        }
    }

    /// <summary>Lit une date, une heure de début et une heure de fin, puis les combine.</summary>
    private static (DateTime Debut, DateTime Fin) LirePlageHoraire()
    {
        DateOnly date = LireDate("Date (AAAA-MM-JJ) : ");
        TimeOnly heureDebut = LireHeure("Heure de début (HH:mm) : ");
        TimeOnly heureFin = LireHeure("Heure de fin (HH:mm) : ");
        return (date.ToDateTime(heureDebut), date.ToDateTime(heureFin));
    }

    // ----- Méthodes utilitaires de saisie, partagées par toutes les fonctionnalités -----

    /// <summary>Affiche une question et retourne la réponse (sans espaces superflus).</summary>
    private static string Lire(string question)
    {
        Console.Write(question);
        string? ligne = Console.ReadLine();
        if (ligne is null)
        {
            // Fin de l'entrée standard (ex. entrée redirigée) : on quitte proprement.
            Environment.Exit(0);
        }
        return ligne.Trim();
    }

    /// <summary>Redemande tant que la saisie n'est pas un entier strictement positif.</summary>
    private static int LireEntierPositif(string question)
    {
        while (true)
        {
            if (int.TryParse(Lire(question), out int valeur) && valeur > 0)
            {
                return valeur;
            }
            Console.WriteLine("Veuillez entrer un nombre entier positif.");
        }
    }

    /// <summary>Lit une date au format AAAA-MM-JJ.</summary>
    private static DateOnly LireDate(string question)
    {
        while (true)
        {
            if (DateOnly.TryParseExact(Lire(question), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
            {
                return date;
            }
            Console.WriteLine("Format invalide. Exemple : 2026-12-16");
        }
    }

    /// <summary>Lit une heure au format HH:mm (ex. 14:30).</summary>
    private static TimeOnly LireHeure(string question)
    {
        while (true)
        {
            if (TimeOnly.TryParseExact(Lire(question), "H:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly heure))
            {
                return heure;
            }
            Console.WriteLine("Format invalide. Exemple : 14:30");
        }
    }
}
