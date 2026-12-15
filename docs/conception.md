# Conception UML

Les diagrammes sont écrits en [Mermaid](https://mermaid.js.org/) : GitHub les affiche directement
sous forme graphique. Les noms des classes et des méthodes sont **identiques** à ceux du code.

## Architecture

L'application est découpée en trois couches :

| Couche | Dossier | Rôle |
|---|---|---|
| Interface | `Interface/` | Saisie et affichage dans la console (`MenuConsole`) |
| Services | `Services/` | Règles d'affaires (disponibilités, validations, création des réservations/emprunts) |
| Données | `Modeles/`, `Donnees/` | Entités et stockage en mémoire (`DepotDonnees`) |

Un service signale une règle non respectée en lançant une `InvalidOperationException`;
`MenuConsole` l'attrape et affiche le message à l'étudiant.

## Diagramme de classes

```mermaid
classDiagram
    class Etudiant {
        +string Matricule
        +string Nom
    }
    class Salle {
        +string Code
        +int Capacite
        +string Emplacement
    }
    class Equipement {
        +string Code
        +string Description
        +TypeEquipement Type
        +LieuPret Lieu
    }
    class Reservation {
        +int Id
        +DateTime Debut
        +DateTime Fin
        +int NombrePersonnes
        +bool EstAnnulee
        +Chevauche(debut, fin) bool
        +Annuler()
    }
    class Emprunt {
        +int Id
        +DateTime DateEmprunt
        +DateTime DateRetourPrevue
        +DateTime? DateRetour
        +bool EstActif
        +MarquerRetourne(date)
    }
    class DepotDonnees {
        +List~Etudiant~ Etudiants
        +List~Salle~ Salles
        +List~Equipement~ Equipements
        +List~Reservation~ Reservations
        +List~Emprunt~ Emprunts
        +TrouverEtudiant(matricule) Etudiant
        +TrouverSalle(code) Salle
        +TrouverEquipement(code) Equipement
    }
    class SalleService {
        +ObtenirSallesDisponibles(debut, fin, nombrePersonnes) List~Salle~
        +ReserverSalle(etudiant, codeSalle, debut, fin, nombrePersonnes) Reservation
    }
    class EmpruntService {
        +ObtenirEquipementsDisponibles(type) List~Equipement~
        +EmprunterEquipement(etudiant, codeEquipement) Emprunt
    }
    class DossierService {
        +ObtenirReservations(etudiant) List~Reservation~
        +ObtenirEmprunts(etudiant) List~Emprunt~
        +AnnulerReservation(etudiant, idReservation)
        +RetournerEquipement(etudiant, idEmprunt)
    }
    class MenuConsole {
        +Demarrer()
    }

    Reservation --> Etudiant
    Reservation --> Salle
    Emprunt --> Etudiant
    Emprunt --> Equipement
    DepotDonnees o-- Etudiant
    DepotDonnees o-- Salle
    DepotDonnees o-- Equipement
    DepotDonnees o-- Reservation
    DepotDonnees o-- Emprunt
    MenuConsole --> SalleService
    MenuConsole --> EmpruntService
    MenuConsole --> DossierService
    SalleService --> DepotDonnees
    EmpruntService --> DepotDonnees
    DossierService --> DepotDonnees
```

## Règles d'affaires

- **Salles** : réservation entre 8 h et 22 h, durée maximale de 3 h, plage dans le futur,
  nombre de personnes ≤ capacité, aucun chevauchement avec une réservation active.
- **Équipement** : un équipement ne peut être prêté qu'à un étudiant à la fois;
  maximum 2 emprunts actifs par étudiant; retour prévu 7 jours après l'emprunt.
- **Annulation / retour** : un étudiant ne peut annuler que ses propres réservations à venir
  et ne peut retourner que ses propres emprunts actifs.

## Diagrammes de séquence

### 1. Consulter les salles disponibles

```mermaid
sequenceDiagram
    actor E as Étudiant
    participant M as MenuConsole
    participant S as SalleService
    participant D as DepotDonnees

    E->>M: Choisit « Consulter les salles disponibles »
    M->>E: Demande la date, l'heure de début, l'heure de fin et le nombre de personnes
    E->>M: Saisit les informations
    M->>S: ObtenirSallesDisponibles(debut, fin, nombrePersonnes)
    S->>S: ValiderPlageHoraire(debut, fin)
    alt Plage horaire invalide
        S-->>M: InvalidOperationException
        M-->>E: Affiche le message d'erreur
    else Plage horaire valide
        S->>D: Salles
        D-->>S: Liste des salles
        loop Pour chaque salle dont la capacité est suffisante
            S->>S: EstDisponible(salle, debut, fin)
            S->>D: Reservations
            D-->>S: Réservations existantes
        end
        S-->>M: Liste des salles disponibles
        alt Aucune salle disponible
            M-->>E: Affiche « Aucune salle disponible »
        else Au moins une salle
            M-->>E: Affiche la liste des salles
        end
    end
```

### 2. Réserver une salle

```mermaid
sequenceDiagram
    actor E as Étudiant
    participant M as MenuConsole
    participant S as SalleService
    participant D as DepotDonnees

    E->>M: Choisit « Réserver une salle »
    M->>E: Demande le code de la salle, la date, les heures et le nombre de personnes
    E->>M: Saisit les informations
    M->>S: ReserverSalle(etudiant, codeSalle, debut, fin, nombrePersonnes)
    S->>D: TrouverSalle(codeSalle)
    D-->>S: Salle (ou null)
    S->>S: ValiderPlageHoraire(debut, fin)
    S->>S: Vérifie la capacité
    S->>S: EstDisponible(salle, debut, fin)
    alt Salle introuvable, plage invalide, capacité dépassée ou salle déjà réservée
        S-->>M: InvalidOperationException
        M-->>E: Affiche la raison du refus
    else Toutes les règles sont respectées
        S->>D: GenererIdReservation()
        D-->>S: id
        S->>S: new Reservation(...)
        S->>D: Reservations.Add(reservation)
        S-->>M: Reservation
        M-->>E: Affiche la confirmation (numéro, salle, date, heures)
    end
```

### 3. Emprunter un équipement

```mermaid
sequenceDiagram
    actor E as Étudiant
    participant M as MenuConsole
    participant P as EmpruntService
    participant D as DepotDonnees

    E->>M: Choisit « Emprunter un équipement »
    M->>E: Demande le type (ordinateur portable ou tablette)
    E->>M: Choisit le type
    M->>P: ObtenirEquipementsDisponibles(type)
    P->>D: Equipements, Emprunts
    D-->>P: Données
    P-->>M: Équipements non empruntés de ce type
    M-->>E: Affiche la liste avec le lieu de prêt
    E->>M: Saisit le code de l'équipement
    M->>P: EmprunterEquipement(etudiant, codeEquipement)
    P->>D: TrouverEquipement(codeEquipement)
    D-->>P: Equipement (ou null)
    P->>P: Vérifie que l'équipement est libre
    P->>P: Vérifie que l'étudiant a moins de 2 emprunts actifs
    alt Une règle n'est pas respectée
        P-->>M: InvalidOperationException
        M-->>E: Affiche la raison du refus
    else Emprunt permis
        P->>D: GenererIdEmprunt()
        P->>P: new Emprunt(..., retour prévu = aujourd'hui + 7 jours)
        P->>D: Emprunts.Add(emprunt)
        P-->>M: Emprunt
        M-->>E: Affiche la confirmation, le lieu de prêt et la date de retour
    end
```

### 4. Consulter son dossier, annuler une réservation ou retourner un équipement

```mermaid
sequenceDiagram
    actor E as Étudiant
    participant M as MenuConsole
    participant DS as DossierService
    participant D as DepotDonnees

    E->>M: Choisit « Mes réservations et emprunts »
    M->>DS: ObtenirReservations(etudiant)
    DS->>D: Reservations
    DS-->>M: Réservations de l'étudiant
    M->>DS: ObtenirEmprunts(etudiant)
    DS->>D: Emprunts
    DS-->>M: Emprunts de l'étudiant
    M-->>E: Affiche les réservations et les emprunts

    alt Annuler une réservation
        E->>M: Saisit le numéro de réservation
        M->>DS: AnnulerReservation(etudiant, idReservation)
        DS->>DS: Vérifie que la réservation existe, appartient à l'étudiant et est à venir
        alt Règle non respectée
            DS-->>M: InvalidOperationException
            M-->>E: Affiche l'erreur
        else Annulation permise
            DS->>DS: reservation.Annuler()
            M-->>E: Confirme l'annulation
        end
    else Retourner un équipement
        E->>M: Saisit le numéro d'emprunt
        M->>DS: RetournerEquipement(etudiant, idEmprunt)
        DS->>DS: Vérifie que l'emprunt existe, appartient à l'étudiant et est actif
        alt Règle non respectée
            DS-->>M: InvalidOperationException
            M-->>E: Affiche l'erreur
        else Retour permis
            DS->>DS: emprunt.MarquerRetourne(maintenant)
            M-->>E: Confirme le retour
        end
    end
```

## Répartition du travail

Chaque fonctionnalité est développée sur sa propre branche puis intégrée à `main` par une Pull Request.

| Fonctionnalité | Diagrammes | Classe(s) | Branche | Responsable |
|---|---|---|---|---|
| Base du projet (modèles, données, menu) | Classes | `Modeles/*`, `DepotDonnees`, `MenuConsole` | `main` | Alexis Brazeau |
| Consulter et réserver une salle | 1 et 2 | `SalleService` | `feature/reservation-salles` | Alexis Brazeau |
| Emprunter un équipement | 3 | `EmpruntService` | `feature/emprunt-equipement` | _Membre 2_ |
| Dossier, annulation et retour | 4 | `DossierService` | `feature/dossier-etudiant` | _Membre 3_ |
