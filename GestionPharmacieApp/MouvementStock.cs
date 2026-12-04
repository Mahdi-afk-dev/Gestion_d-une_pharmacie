using System;

namespace GestionPharmacie;

public class MouvementStock
{
    public const string TypeEntree = "ENTREE";
    public const string TypeSortie = "SORTIE";

    public int Id { get; set; }
    public string MedicamentCode { get; set; } = string.Empty;
    public Medicament Medicament { get; set; } = null!;
    public string TypeMouvement { get; set; } = TypeEntree;
    public int Quantite { get; set; }
    public DateTime DateMouvement { get; set; }
    public string Motif { get; set; } = string.Empty;
    public string Responsable { get; set; } = string.Empty;

    public MouvementStock() { }
}