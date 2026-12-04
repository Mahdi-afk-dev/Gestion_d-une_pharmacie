using System;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace GestionPharmacie;

public class PharmacieContext : DbContext
{
    public DbSet<Personne> Personnes { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Pharmacien> Pharmaciens { get; set; }
    public DbSet<Medecin> Medecins { get; set; }
    public DbSet<Fournisseur> Fournisseurs { get; set; }
    public DbSet<Medicament> Medicaments { get; set; }
    public DbSet<Lot> Lots { get; set; }
    public DbSet<Ordonnance> Ordonnances { get; set; }
    public DbSet<LigneOrdonnance> LignesOrdonnance { get; set; }
    public DbSet<Vente> Ventes { get; set; }
    public DbSet<LigneVente> LignesVente { get; set; }
    public DbSet<LivraisonFournisseur> LivraisonsFournisseurs { get; set; }
    public DbSet<Pointage> Pointages { get; set; }
    public DbSet<CommandeFournisseur> CommandesFournisseurs { get; set; }
    public DbSet<MouvementStock> MouvementsStock { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string cheminBdd = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pharmacie.db");
        optionsBuilder.UseSqlite($"Data Source={cheminBdd}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Fournisseur>()
            .Navigation(f => f.Medicaments)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        modelBuilder.Entity<Ordonnance>()
            .Navigation(o => o.Lignes)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        modelBuilder.Entity<Vente>()
            .Navigation(v => v.Lignes)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        modelBuilder.Entity<CommandeFournisseur>()
            .HasOne(c => c.Medicament)
            .WithMany()
            .HasForeignKey(c => c.MedicamentCode);

        modelBuilder.Entity<MouvementStock>()
            .HasOne(m => m.Medicament)
            .WithMany()
            .HasForeignKey(m => m.MedicamentCode);
    }

    public static void AssurerAdminParDefaut()
    {
        using var db = new PharmacieContext();
        db.Database.Migrate();

        if (!db.Pharmaciens.Any(p => p.Login == "admin"))
        {
            var admin = new Pharmacien(
                0,
                "Principal",
                "Administrateur",
                "71000000",
                "ADMIN-001",
                Pharmacien.RoleAdministrateur,
                "admin",
                "0000"
            )
            {
                HorairesTravail = "08h00 - 18h00",
                AccesStock = true
            };
            db.Pharmaciens.Add(admin);
        }

        if (!db.Pharmaciens.Any(p => p.Login == "moez"))
        {
            var pharmacienDemo = new Pharmacien(
                0,
                "Bouassida",
                "Moez",
                "22000000",
                "PHARM-101",
                Pharmacien.RolePharmacien,
                "moez",
                "0000"
            )
            {
                HorairesTravail = "08h00 - 16h00",
                AccesStock = false
            };
            db.Pharmaciens.Add(pharmacienDemo);
        }

        if (!db.Medicaments.Any())
        {
            var fournisseurDemo = new Fournisseur(0, "Pharmacie Centrale", "71100200", "Tunis");
            db.Fournisseurs.Add(fournisseurDemo);
            db.SaveChanges();

            var med1 = new Medicament("DOL500", "Doliprane 500mg", "Antalgique", 3.500m, false, 10, fournisseurDemo) { QuantiteStock = 45 };
            var med2 = new Medicament("AUG1G", "Augmentin 1g", "Antibiotique", 14.800m, true, 8, fournisseurDemo) { QuantiteStock = 20 };
            var med3 = new Medicament("VITC", "Vitamine C 1000mg", "Complément", 6.200m, false, 15, fournisseurDemo) { QuantiteStock = 5 };

            db.Medicaments.AddRange(med1, med2, med3);
        }

        db.SaveChanges();
    }
}