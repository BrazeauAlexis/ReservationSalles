# Système de réservation de salles d'étude et d'équipement informatique

Application console permettant aux étudiants de consulter la disponibilité et de réserver des
locaux de travail en équipe, ainsi que d'emprunter du matériel informatique (ordinateurs portables,
tablettes) à la bibliothèque ou au département technique.

## Fonctionnalités

- **Identification** de l'étudiant par son matricule.
- **Consulter les salles disponibles** pour une date, une plage horaire et un nombre de personnes.
- **Réserver une salle** avec validation des règles : heures d'ouverture (8 h à 22 h),
  durée maximale de 3 h, capacité de la salle et absence de conflit avec une autre réservation.
- **Emprunter un équipement** (ordinateur portable ou tablette), avec le lieu où le récupérer
  et la date de retour prévue.
- **Consulter son dossier** : liste de ses réservations et emprunts, annulation d'une réservation
  et retour d'un équipement.

## Technologies utilisées

- **C# 13** / **.NET 9** (application console)
- **Git** et **GitHub** pour le suivi de version et la collaboration (branches, Pull Requests)
- **Mermaid** pour les diagrammes UML (affichés directement par GitHub)

## Structure du projet

```
ReservationSalles/
├── Program.cs              Point d'entrée : crée les données et lance le menu
├── Interface/
│   └── MenuConsole.cs      Menu, saisies et affichage
├── Services/               Règles d'affaires (une classe par fonctionnalité)
├── Modeles/                Entités : Etudiant, Salle, Equipement, Reservation, Emprunt
├── Donnees/
│   └── DepotDonnees.cs     Stockage en mémoire et données de démonstration
└── docs/
    └── conception.md       Diagramme de classes et diagrammes de séquence
```

## Conception

Le diagramme de classes, les diagrammes de séquence et la répartition du travail se trouvent
dans [`docs/conception.md`](docs/conception.md).

## Installation

1. Installer le [SDK .NET 9](https://dotnet.microsoft.com/download/dotnet/9.0).
2. Cloner le dépôt :

   ```bash
   git clone https://github.com/<utilisateur>/ReservationSalles.git
   cd ReservationSalles
   ```

## Exécution

```bash
dotnet run
```

Ou ouvrir `ReservationSalles.csproj` dans Visual Studio / Rider et lancer le projet.

Au démarrage, entrez un des matricules de démonstration :

| Matricule | Étudiant |
|---|---|
| 2401001 | Marie Tremblay |
| 2401002 | Samuel Gagnon |
| 2401003 | Alexis Brazeau |

Une réservation de démonstration existe déjà demain de 10 h à 12 h dans la salle B-201, ce qui
permet de tester la détection des conflits. Les données sont en mémoire et sont réinitialisées
à chaque lancement.

## Équipe

| Membre | Contribution |
|---|---|
| Alexis Brazeau | Base du projet, consultation et réservation des salles |
| _Membre 2_ | Emprunt d'équipement |
| _Membre 3_ | Dossier de l'étudiant, annulation et retour |
