using System;

namespace GestionPharmacie;

public class Pointage
{
    public int Id { get; set; }
    public int PharmacienId { get; set; }
    public Pharmacien Pharmacien { get; set; } = null!;
    public DateTime DateJour { get; set; }
    public DateTime HeureArrivee { get; set; }
    public DateTime? HeureSortie { get; set; }

    public Pointage() { }

    public double DureeHeures()
    {
        if (HeureSortie == null) return 0;
        return Math.Round((HeureSortie.Value - HeureArrivee).TotalHours, 2);
    }
}