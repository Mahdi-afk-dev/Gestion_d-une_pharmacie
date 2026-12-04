namespace GestionPharmacie;

public class Pharmacien : Personne
{
    public const string RolePharmacien = "pharmacien";
    public const string RoleAdministrateur = "administrateur";

    public string NumeroOrdre { get; set; } = string.Empty;
    public string Role { get; set; } = RolePharmacien;
    public string HorairesTravail { get; set; } = string.Empty;

    // Identifiants persistés dans SQLite
    public string Login { get; set; } = string.Empty;
    public string MotDePasse { get; set; } = string.Empty;

    // Droit d'accès au module Stock (géré par l'administrateur)
    public bool AccesStock { get; set; } = false;

    public Pharmacien() { }

    public Pharmacien(int id, string nom, string prenom, string telephone,
                      string numeroOrdre, string role, string login, string motDePasse)
        : base(id, nom, prenom, telephone)
    {
        if (string.IsNullOrWhiteSpace(numeroOrdre))
            throw new ArgumentException("Le numéro d'ordre est obligatoire.");
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Le login est obligatoire.");
        if (string.IsNullOrEmpty(motDePasse))
            throw new ArgumentException("Le mot de passe est obligatoire.");

        string roleNormalise = (role ?? string.Empty).Trim().ToLowerInvariant();
        if (roleNormalise != RolePharmacien && roleNormalise != RoleAdministrateur)
            throw new ArgumentException(
                $"Rôle invalide : '{role}' (attendu : '{RolePharmacien}' ou '{RoleAdministrateur}').");

        NumeroOrdre = numeroOrdre;
        Role = roleNormalise;
        Login = login;
        MotDePasse = motDePasse;
        AccesStock = roleNormalise == RoleAdministrateur;
    }

    public bool Authentifier(string login, string mdp) =>
        login is not null && mdp is not null
        && string.Equals(Login, login.Trim(), StringComparison.OrdinalIgnoreCase)
        && MotDePasse == mdp;

    public bool EstAdministrateur() => Role == RoleAdministrateur;

    public bool PeutAccederAuStock() => EstAdministrateur() || AccesStock;

    public override string ToString() => $"{NomComplet()} ({Role}) - N° ordre : {NumeroOrdre}";
}