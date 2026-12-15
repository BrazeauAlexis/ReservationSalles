namespace ReservationSalles.Modeles;

/// <summary>Catégories de matériel informatique offert en prêt.</summary>
public enum TypeEquipement
{
    OrdinateurPortable,
    Tablette
}

/// <summary>Service responsable du prêt d'un équipement.</summary>
public enum LieuPret
{
    Bibliotheque,
    DepartementTechnique
}

/// <summary>
/// Matériel informatique (ordinateur portable, tablette) pouvant être emprunté.
/// </summary>
public class Equipement
{
    /// <summary>Numéro d'inventaire unique (ex. « PC-001 »).</summary>
    public string Code { get; }

    public string Description { get; }

    public TypeEquipement Type { get; }

    /// <summary>Endroit où l'étudiant doit aller chercher et rapporter l'équipement.</summary>
    public LieuPret Lieu { get; }

    /// <summary>Nom du lieu de prêt, prêt à afficher.</summary>
    public string NomLieu => Lieu == LieuPret.Bibliotheque ? "Bibliothèque" : "Département technique";

    public Equipement(string code, string description, TypeEquipement type, LieuPret lieu)
    {
        Code = code;
        Description = description;
        Type = type;
        Lieu = lieu;
    }

    public override string ToString() => $"{Code} - {Description} ({NomLieu})";
}
