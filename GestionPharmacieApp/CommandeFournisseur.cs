using System;

namespace GestionPharmacie;

public class CommandeFournisseur
{
    public const string StatutEnAttente = "En attente";
    public const string StatutRecue = "Reçue";

    public int Id { get; set; }
    public int FournisseurId { get; set; }
    public Fournisseur Fournisseur { get; set; } = null!;
    public string MedicamentCode { get; set; } = string.Empty;
    public Medicament Medicament { get; set; } = null!;
    public int QuantiteCommandee { get; set; }
    public DateTime DateCommande { get; set; }
    public DateTime? DateReception { get; set; }
    public string Statut { get; set; } = StatutEnAttente;

    public CommandeFournisseur() { }
}