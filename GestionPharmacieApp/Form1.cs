using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using GestionPharmacie;

namespace GestionPharmacieApp;

public partial class Form1 : Form
{
    private Pharmacien? _utilisateurActif;

    private readonly Panel _panelAccueil = new() { Dock = DockStyle.Fill };
    private readonly Panel _panelContenu = new() { Dock = DockStyle.Fill, Visible = false };
    private readonly TableLayoutPanel _panelTopBar = new()
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        BackColor = Color.FromArgb(27, 54, 93),
        Padding = new Padding(12, 8, 12, 8),
        ColumnCount = 2
    };
    private readonly Panel _panelBody = new() { Dock = DockStyle.Fill, Padding = new Padding(10) };

    // --- Dictionnaires de recherche instantanée (Nom -> Entité) ---
    private Dictionary<string, Client> _dictClients = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, Medecin> _dictMedecins = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, Fournisseur> _dictFournisseurs = new(StringComparer.OrdinalIgnoreCase);

    // --- Panier / Devis en cours pour la vente ---
    private readonly List<(Medicament Med, int Quantite)> _panierVente = new();

    // --- Contrôles Personnel (Admin) ---
    private DataGridView _dgvPersonnel = null!;
    private DataGridView _dgvPointagesAdmin = null!;
    private TextBox _txtPersNom = null!;
    private TextBox _txtPersPrenom = null!;
    private TextBox _txtPersTel = null!;
    private TextBox _txtPersOrdre = null!;
    private TextBox _txtPersLogin = null!;
    private TextBox _txtPersMdp = null!;
    private TextBox _txtPersHoraires = null!;
    private ComboBox _cmbPersRole = null!;
    private CheckBox _chkPersAccesStock = null!;
    private int? _pharmacienSelectionneId;

    // --- Contrôles Pointage (Pharmacien) ---
    private DataGridView _dgvMesPointages = null!;
    private Label _lblStatutPointage = null!;

    // --- Contrôles Ventes ---
    private ComboBox _cmbVenteMed = null!;
    private NumericUpDown _numVenteQte = null!;
    private ComboBox _cmbVentePaiement = null!;
    private Label _lblApercuPrixLigne = null!;
    private TextBox _txtDetailTicket = null!;
    private Label _lblTotalTicket = null!;

    private TextBox _txtClientNom = null!;
    private TextBox _txtClientPrenom = null!;
    private TextBox _txtClientTel = null!;
    private TextBox _txtClientAdresse = null!;
    private TextBox _txtClientCnam = null!;
    private Label _lblStatutClient = null!;

    private GroupBox _grpOrdonnance = null!;
    private TextBox _txtNumOrdonnance = null!;
    private TextBox _txtMedecinNom = null!;
    private TextBox _txtMedecinPrenom = null!;
    private TextBox _txtMedecinTel = null!;
    private TextBox _txtMedecinSpec = null!;
    private TextBox _txtMedecinOrdre = null!;
    private Label _lblStatutMedecin = null!;

    private DataGridView _dgvVentesRecent = null!;
    private DataGridView _dgvExtraitVentes = null!;
    private ComboBox _cmbPeriodeVentes = null!;
    private Label _lblTotalExtraitVentes = null!;

    // --- Contrôles Stock ---
    private TextBox _txtMedCode = null!;
    private TextBox _txtMedNom = null!;
    private TextBox _txtMedCat = null!;
    private NumericUpDown _numMedPrix = null!;
    private NumericUpDown _numMedSeuil = null!;
    private NumericUpDown _numMedStockInit = null!;
    private CheckBox _chkMedOrdonnance = null!;
    private TextBox _txtFournNomMed = null!;
    private TextBox _txtFournTelMed = null!;
    private TextBox _txtFournAdrMed = null!;
    private Label _lblStatutFournMed = null!;
    private TextBox _txtRechercheStock = null!;
    private DataGridView _dgvStockCatalogue = null!;

    private ComboBox _cmbFluxMed = null!;
    private ComboBox _cmbFluxType = null!;
    private NumericUpDown _numFluxQte = null!;
    private TextBox _txtFluxMotif = null!;

    private ComboBox _cmbCmdMed = null!;
    private NumericUpDown _numCmdQte = null!;
    private TextBox _txtFournNomCmd = null!;
    private TextBox _txtFournTelCmd = null!;
    private TextBox _txtFournAdrCmd = null!;
    private Label _lblStatutFournCmd = null!;
    private DataGridView _dgvCommandes = null!;

    private ComboBox _cmbPeriodeStock = null!;
    private DataGridView _dgvExtraitStockEtat = null!;
    private DataGridView _dgvExtraitTopMouvements = null!;
    private DataGridView _dgvExtraitJournalFlux = null!;

    public Form1()
    {
        InitializeComponent();
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Système de Gestion de Pharmacie";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1200, 750);
        Font = new Font("Segoe UI", 10F);

        _panelTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        _panelTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));

        ConstruireEcranAccueil();

        _panelContenu.Controls.Add(_panelBody);
        _panelContenu.Controls.Add(_panelTopBar);

        Controls.Add(_panelContenu);
        Controls.Add(_panelAccueil);
        AfficherAccueil();
    }

    private void ConstruireEcranAccueil()
    {
        _panelAccueil.BackColor = Color.FromArgb(245, 247, 250);

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 3,
            Padding = new Padding(50)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));

        var lblTitre = new Label
        {
            Text = "SYSTÈME DE GESTION DE PHARMACIE",
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = Color.FromArgb(27, 54, 93),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
            UseMnemonic = false
        };
        table.Controls.Add(lblTitre, 0, 0);
        table.SetColumnSpan(lblTitre, 3);

        var btnVentes = CreerBoutonAccueil("VENTES && DÉLIVRANCE", "Calcul de prix instantané, gestion clients et médecins\net extraits des ventes", Color.FromArgb(46, 125, 50));
        var btnPersonnel = CreerBoutonAccueil("GESTION DU PERSONNEL", "Espace Admin (comptes, accès stock)\net pointage Arrivée / Sortie", Color.FromArgb(21, 101, 192));
        var btnStock = CreerBoutonAccueil("GESTION DU STOCK", "Commandes, réceptions, gestion des fournisseurs\net extraits des mouvements", Color.FromArgb(230, 81, 0));
        btnVentes.Click += (_, _) => OuvrirModuleAvecLogin("Ventes");
        btnPersonnel.Click += (_, _) => OuvrirModuleAvecLogin("Personnel");
        btnStock.Click += (_, _) => OuvrirModuleAvecLogin("Stock");

        table.Controls.Add(btnVentes, 0, 1);
        table.Controls.Add(btnPersonnel, 1, 1);
        table.Controls.Add(btnStock, 2, 1);

        var lblInfo = new Label
        {
            Text = "Compte administrateur par défaut : Login = admin   |   Mot de passe = 0000",
            Font = new Font("Segoe UI", 10.5F),
            ForeColor = Color.DimGray,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
            UseMnemonic = false
        };
        table.Controls.Add(lblInfo, 0, 2);
        table.SetColumnSpan(lblInfo, 3);

        _panelAccueil.Controls.Add(table);
    }

    private static Button CreerBoutonAccueil(string titre, string sousTitre, Color couleur) => new()
    {
        Text = $"{titre}\n\n{sousTitre}",
        BackColor = couleur,
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 13F, FontStyle.Bold),
        FlatStyle = FlatStyle.Flat,
        Dock = DockStyle.Fill,
        Margin = new Padding(20),
        Cursor = Cursors.Hand
    };

    private void AfficherAccueil()
    {
        _utilisateurActif = null;
        _panelContenu.Visible = false;
        _panelBody.Controls.Clear();
        _panelTopBar.Controls.Clear();
        _panelAccueil.Visible = true;
    }

    private void OuvrirModuleAvecLogin(string module)
    {
        using var loginForm = new LoginForm(module);
        if (loginForm.ShowDialog(this) != DialogResult.OK || loginForm.UtilisateurConnecte == null)
            return;

        _utilisateurActif = loginForm.UtilisateurConnecte;

        if (module == "Stock" && !_utilisateurActif.PeutAccederAuStock())
        {
            MessageBox.Show(
                "Accès refusé : vous n'avez pas l'autorisation d'accéder à la gestion du stock.\nVeuillez contacter l'administrateur.",
                "Permission requise",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        _panelAccueil.Visible = false;
        _panelTopBar.Controls.Clear();
        _panelBody.Controls.Clear();
        _panelContenu.Visible = true;

        ConstruireBarreNavigation(module);

        if (module == "Personnel")
        {
            if (_utilisateurActif.EstAdministrateur())
                ConstruireEspaceAdminPersonnel();
            else
                ConstruireEspacePointagePharmacien();
        }
        else if (module == "Ventes")
        {
            ConstruireModuleVentes();
        }
        else if (module == "Stock")
        {
            ConstruireModuleStock();
        }
    }

    private void ConstruireBarreNavigation(string module)
    {
        var btnRetour = new Button
        {
            Text = "← Retour Accueil / Déconnexion",
            BackColor = Color.White,
            ForeColor = Color.FromArgb(27, 54, 93),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(12, 6, 12, 6),
            Anchor = AnchorStyles.Left,
            Cursor = Cursors.Hand
        };
        btnRetour.Click += (_, _) => AfficherAccueil();

        var lblUser = new Label
        {
            Text = $"Module : {module.ToUpperInvariant()}   |   Connecté : {_utilisateurActif?.NomComplet()} ({_utilisateurActif?.Role})",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            AutoSize = true,
            Anchor = AnchorStyles.Right,
            TextAlign = ContentAlignment.MiddleRight,
            UseMnemonic = false,
            Padding = new Padding(0, 8, 0, 8)
        };

        _panelTopBar.Controls.Add(btnRetour, 0, 0);
        _panelTopBar.Controls.Add(lblUser, 1, 0);
    }

    // =========================================================================
    // HELPERS UI & EXPORT CSV
    // =========================================================================
    private static Button CreerBoutonAction(string texte, Color couleur) => new()
    {
        Text = texte,
        BackColor = couleur,
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
        FlatStyle = FlatStyle.Flat,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        Padding = new Padding(12, 6, 12, 6),
        Margin = new Padding(4, 4, 8, 4),
        Cursor = Cursors.Hand
    };

    private static DataGridView CreerGrille() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White,
        RowHeadersVisible = false,
        Font = new Font("Segoe UI", 9.5F)
    };

    private static void AjouterChamp(TableLayoutPanel table, string libelle, Control ctrl, int col, int row)
    {
        table.Controls.Add(new Label
        {
            Text = libelle,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            UseMnemonic = false,
            Margin = new Padding(3, 5, 4, 5)
        }, col, row);
        ctrl.Margin = new Padding(3, 3, 10, 3);
        table.Controls.Add(ctrl, col + 1, row);
    }

    private static void ConfigurerAutoComplete(TextBox txt, IEnumerable<string> noms)
    {
        var source = new AutoCompleteStringCollection();
        source.AddRange(noms.Distinct(StringComparer.OrdinalIgnoreCase).ToArray());
        txt.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        txt.AutoCompleteSource = AutoCompleteSource.CustomSource;
        txt.AutoCompleteCustomSource = source;
    }

    private static DateTime ObtenirDateDebutPeriode(string periode)
    {
        DateTime aujourdHui = DateTime.Today;
        return periode switch
        {
            "Jour" => aujourdHui,
            "Semaine" => aujourdHui.AddDays(-7),
            "Mois" => new DateTime(aujourdHui.Year, aujourdHui.Month, 1),
            _ => DateTime.MinValue
        };
    }

    private static void ExporterGrilleVersCsv(DataGridView dgv, string nomFichierParDefaut)
    {
        if (dgv.Rows.Count == 0)
        {
            MessageBox.Show("Aucune donnée à exporter.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "Fichier CSV (*.csv)|*.csv",
            FileName = $"{nomFichierParDefaut}_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };

        if (sfd.ShowDialog() != DialogResult.OK) return;

        var sb = new StringBuilder();
        var headers = dgv.Columns.Cast<DataGridViewColumn>().Select(c => $"\"{c.HeaderText}\"");
        sb.AppendLine(string.Join(";", headers));

        foreach (DataGridViewRow row in dgv.Rows)
        {
            var cellules = row.Cells.Cast<DataGridViewCell>().Select(c => $"\"{c.Value?.ToString()?.Replace("\"", "\"\"") ?? ""}\"");
            sb.AppendLine(string.Join(";", cellules));
        }

        File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
        MessageBox.Show("Export CSV enregistré avec succès !", "Export terminé", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static void ColorerLignesAlertesStock(DataGridView dgv, string colonneEtat)
    {
        if (!dgv.Columns.Contains(colonneEtat)) return;
        foreach (DataGridViewRow row in dgv.Rows)
        {
            string? etat = row.Cells[colonneEtat].Value?.ToString();
            if (etat is "ALERTE RUPTURE" or "À COMMANDER")
            {
                row.DefaultCellStyle.BackColor = Color.MistyRose;
                row.DefaultCellStyle.ForeColor = Color.DarkRed;
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.Honeydew;
                row.DefaultCellStyle.ForeColor = Color.DarkGreen;
            }
        }
    }

    // =========================================================================
    // 1. MODULE PERSONNEL (ADMIN & POINTAGE PHARMACIEN)
    // =========================================================================
    private void ConstruireEspaceAdminPersonnel()
    {
        var tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F) };

        var tabComptes = new TabPage("Comptes Employés & Accès Stock");
        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 285 };

        var formTable = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, Padding = new Padding(10), AutoScroll = true };
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));

        _txtPersNom = new TextBox { Dock = DockStyle.Fill };
        _txtPersPrenom = new TextBox { Dock = DockStyle.Fill };
        _txtPersTel = new TextBox { Dock = DockStyle.Fill };
        _txtPersOrdre = new TextBox { Dock = DockStyle.Fill };
        _txtPersLogin = new TextBox { Dock = DockStyle.Fill };
        _txtPersMdp = new TextBox { Dock = DockStyle.Fill };
        _txtPersHoraires = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Ex: 08h00 - 16h00" };
        _cmbPersRole = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbPersRole.Items.AddRange(new object[] { Pharmacien.RolePharmacien, Pharmacien.RoleAdministrateur });
        _cmbPersRole.SelectedIndex = 0;
        _chkPersAccesStock = new CheckBox { Text = "Autoriser l'accès à la Gestion du Stock", AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

        AjouterChamp(formTable, "Nom :", _txtPersNom, 0, 0);
        AjouterChamp(formTable, "Prénom :", _txtPersPrenom, 2, 0);
        AjouterChamp(formTable, "Téléphone :", _txtPersTel, 0, 1);
        AjouterChamp(formTable, "N° Ordre :", _txtPersOrdre, 2, 1);
        AjouterChamp(formTable, "Login :", _txtPersLogin, 0, 2);
        AjouterChamp(formTable, "Mot de passe :", _txtPersMdp, 2, 2);
        AjouterChamp(formTable, "Horaires :", _txtPersHoraires, 0, 3);
        AjouterChamp(formTable, "Rôle :", _cmbPersRole, 2, 3);

        formTable.Controls.Add(_chkPersAccesStock, 1, 4);
        formTable.SetColumnSpan(_chkPersAccesStock, 3);

        var flowBtn = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        var btnAjouter = CreerBoutonAction("Créer compte", Color.FromArgb(46, 125, 50));
        var btnModifier = CreerBoutonAction("Enregistrer modifications / Droits", Color.FromArgb(21, 101, 192));
        var btnSupprimer = CreerBoutonAction("Supprimer compte", Color.Firebrick);
        var btnVider = CreerBoutonAction("Nouveau / Vider", Color.DimGray);
        var btnPurger = CreerBoutonAction("Réinitialiser données de démo", Color.DarkOrange);

        btnAjouter.Click += BtnAjouterPersonnel_Click;
        btnModifier.Click += BtnModifierPersonnel_Click;
        btnSupprimer.Click += BtnSupprimerPersonnel_Click;
        btnVider.Click += (_, _) => ViderChampsPersonnel();
        btnPurger.Click += BtnPurgerAnciennesDonnees_Click;

        flowBtn.Controls.AddRange(new Control[] { btnAjouter, btnModifier, btnSupprimer, btnVider, btnPurger });
        formTable.Controls.Add(flowBtn, 0, 5);
        formTable.SetColumnSpan(flowBtn, 4);

        split.Panel1.Controls.Add(formTable);

        _dgvPersonnel = CreerGrille();
        _dgvPersonnel.CellClick += DgvPersonnel_CellClick;
        split.Panel2.Controls.Add(_dgvPersonnel);
        tabComptes.Controls.Add(split);

        var tabPointages = new TabPage("Contrôle des Heures de Travail");
        _dgvPointagesAdmin = CreerGrille();
        tabPointages.Controls.Add(_dgvPointagesAdmin);

        tabs.TabPages.Add(tabComptes);
        tabs.TabPages.Add(tabPointages);

        _panelBody.Controls.Add(tabs);
        ChargerPersonnelAdmin();
        ChargerPointagesAdmin();
    }

    private void ChargerPersonnelAdmin()
    {
        using var db = new PharmacieContext();
        _dgvPersonnel.DataSource = db.Pharmaciens
            .Select(p => new
            {
                p.Id,
                p.Nom,
                p.Prenom,
                p.Telephone,
                p.NumeroOrdre,
                p.Role,
                p.Login,
                p.HorairesTravail,
                AccesStock = p.Role == Pharmacien.RoleAdministrateur || p.AccesStock ? "OUI" : "NON"
            })
            .ToList();
    }

    private void ChargerPointagesAdmin()
    {
        using var db = new PharmacieContext();
        _dgvPointagesAdmin.DataSource = db.Pointages
            .Include(pt => pt.Pharmacien)
            .OrderByDescending(pt => pt.HeureArrivee)
            .ToList()
            .Select(pt => new
            {
                pt.Id,
                Employe = pt.Pharmacien.NomComplet(),
                Date = pt.DateJour.ToString("dd/MM/yyyy"),
                Arrivee = pt.HeureArrivee.ToString("HH:mm:ss"),
                Sortie = pt.HeureSortie.HasValue ? pt.HeureSortie.Value.ToString("HH:mm:ss") : "En poste",
                HeuresTravaillees = pt.HeureSortie.HasValue ? $"{pt.DureeHeures()} h" : "-"
            })
            .ToList();
    }

    private void DgvPersonnel_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        int id = Convert.ToInt32(_dgvPersonnel.Rows[e.RowIndex].Cells["Id"].Value);

        using var db = new PharmacieContext();
        var p = db.Pharmaciens.Find(id);
        if (p == null) return;

        _pharmacienSelectionneId = p.Id;
        _txtPersNom.Text = p.Nom;
        _txtPersPrenom.Text = p.Prenom;
        _txtPersTel.Text = p.Telephone;
        _txtPersOrdre.Text = p.NumeroOrdre;
        _txtPersLogin.Text = p.Login;
        _txtPersMdp.Text = p.MotDePasse;
        _txtPersHoraires.Text = p.HorairesTravail;
        _cmbPersRole.SelectedItem = p.Role;
        _chkPersAccesStock.Checked = p.PeutAccederAuStock();
    }

    private void BtnAjouterPersonnel_Click(object? sender, EventArgs e)
    {
        try
        {
            using var db = new PharmacieContext();
            string login = _txtPersLogin.Text.Trim();
            if (db.Pharmaciens.Any(x => x.Login.ToLower() == login.ToLower()))
            {
                MessageBox.Show("Ce login est déjà utilisé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string role = _cmbPersRole.SelectedItem?.ToString() ?? Pharmacien.RolePharmacien;
            var nouveau = new Pharmacien(
                0,
                _txtPersNom.Text.Trim(),
                _txtPersPrenom.Text.Trim(),
                _txtPersTel.Text.Trim(),
                _txtPersOrdre.Text.Trim(),
                role,
                login,
                _txtPersMdp.Text)
            {
                HorairesTravail = _txtPersHoraires.Text.Trim(),
                AccesStock = role == Pharmacien.RoleAdministrateur || _chkPersAccesStock.Checked
            };

            db.Pharmaciens.Add(nouveau);
            db.SaveChanges();

            ViderChampsPersonnel();
            ChargerPersonnelAdmin();
            MessageBox.Show("Compte employé créé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnModifierPersonnel_Click(object? sender, EventArgs e)
    {
        if (_pharmacienSelectionneId == null)
        {
            MessageBox.Show("Sélectionnez d'abord un employé dans le tableau.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            using var db = new PharmacieContext();
            var p = db.Pharmaciens.Find(_pharmacienSelectionneId.Value);
            if (p == null) return;

            string role = _cmbPersRole.SelectedItem?.ToString() ?? Pharmacien.RolePharmacien;
            p.Nom = _txtPersNom.Text.Trim();
            p.Prenom = _txtPersPrenom.Text.Trim();
            p.Telephone = _txtPersTel.Text.Trim();
            p.NumeroOrdre = _txtPersOrdre.Text.Trim();
            p.Login = _txtPersLogin.Text.Trim();
            p.MotDePasse = _txtPersMdp.Text;
            p.HorairesTravail = _txtPersHoraires.Text.Trim();
            p.Role = role;
            p.AccesStock = role == Pharmacien.RoleAdministrateur || _chkPersAccesStock.Checked;

            db.SaveChanges();
            ViderChampsPersonnel();
            ChargerPersonnelAdmin();
            MessageBox.Show("Compte et autorisations mis à jour.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnSupprimerPersonnel_Click(object? sender, EventArgs e)
    {
        if (_pharmacienSelectionneId == null)
        {
            MessageBox.Show("Sélectionnez d'abord un employé dans le tableau.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (_pharmacienSelectionneId == _utilisateurActif?.Id)
        {
            MessageBox.Show("Vous ne pouvez pas supprimer votre propre compte connecté.", "Action interdite", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show(
            "Confirmer la suppression de ce compte et de ses historiques associés ?",
            "Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            using var db = new PharmacieContext();
            int id = _pharmacienSelectionneId.Value;
            var p = db.Pharmaciens.Find(id);
            if (p != null)
            {
                db.Pointages.RemoveRange(db.Pointages.Where(pt => pt.PharmacienId == id));

                var ventes = db.Ventes.Include(v => v.Lignes).Where(v => v.Pharmacien.Id == id).ToList();
                foreach (var v in ventes)
                    db.LignesVente.RemoveRange(v.Lignes);
                db.Ventes.RemoveRange(ventes);

                db.Pharmaciens.Remove(p);
                db.SaveChanges();
            }

            ViderChampsPersonnel();
            ChargerPersonnelAdmin();
            ChargerPointagesAdmin();
            MessageBox.Show("Compte supprimé avec succès.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Impossible de supprimer : {ex.InnerException?.Message ?? ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnPurgerAnciennesDonnees_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show(
            "Voulez-vous réinitialiser la base avec les données propres de démonstration (admin/0000, moez/0000 et 3 médicaments) ?",
            "Réinitialisation de la base",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        using (var db = new PharmacieContext())
        {
            db.LignesVente.RemoveRange(db.LignesVente);
            db.Ventes.RemoveRange(db.Ventes);
            db.LignesOrdonnance.RemoveRange(db.LignesOrdonnance);
            db.Ordonnances.RemoveRange(db.Ordonnances);
            db.MouvementsStock.RemoveRange(db.MouvementsStock);
            db.CommandesFournisseurs.RemoveRange(db.CommandesFournisseurs);
            db.LivraisonsFournisseurs.RemoveRange(db.LivraisonsFournisseurs);
            db.Pointages.RemoveRange(db.Pointages);
            db.Lots.RemoveRange(db.Lots);
            db.Medicaments.RemoveRange(db.Medicaments);
            db.Fournisseurs.RemoveRange(db.Fournisseurs);
            db.Clients.RemoveRange(db.Clients);
            db.Medecins.RemoveRange(db.Medecins);
            db.Pharmaciens.RemoveRange(db.Pharmaciens.Where(p => p.Login != "admin"));
            db.SaveChanges();
        }

        PharmacieContext.AssurerAdminParDefaut();
        ViderChampsPersonnel();
        ChargerPersonnelAdmin();
        ChargerPointagesAdmin();
        MessageBox.Show("Base réinitialisée avec les données de démonstration.", "Réinitialisation terminée", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ViderChampsPersonnel()
    {
        _pharmacienSelectionneId = null;
        _txtPersNom.Clear();
        _txtPersPrenom.Clear();
        _txtPersTel.Clear();
        _txtPersOrdre.Clear();
        _txtPersLogin.Clear();
        _txtPersMdp.Clear();
        _txtPersHoraires.Clear();
        _cmbPersRole.SelectedIndex = 0;
        _chkPersAccesStock.Checked = false;
    }

    private void ConstruireEspacePointagePharmacien()
    {
        var panelHaut = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            Padding = new Padding(15)
        };

        _lblStatutPointage = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(27, 54, 93),
            Margin = new Padding(0, 0, 0, 12),
            UseMnemonic = false
        };

        var flowBoutons = new FlowLayoutPanel { AutoSize = true, WrapContents = true };
        var btnArrivee = CreerBoutonAction("Pointer Arrivée (Maintenant)", Color.FromArgb(46, 125, 50));
        var btnSortie = CreerBoutonAction("Pointer Sortie (Maintenant)", Color.FromArgb(198, 40, 40));

        btnArrivee.Click += BtnPointerArrivee_Click;
        btnSortie.Click += BtnPointerSortie_Click;

        flowBoutons.Controls.Add(btnArrivee);
        flowBoutons.Controls.Add(btnSortie);

        panelHaut.Controls.Add(_lblStatutPointage);
        panelHaut.Controls.Add(flowBoutons);

        _dgvMesPointages = CreerGrille();

        _panelBody.Controls.Add(_dgvMesPointages);
        _panelBody.Controls.Add(panelHaut);
        ChargerMesPointages();
    }

    private void BtnPointerArrivee_Click(object? sender, EventArgs e)
    {
        if (_utilisateurActif == null) return;

        using var db = new PharmacieContext();
        var sessionOuverte = db.Pointages
            .FirstOrDefault(p => p.PharmacienId == _utilisateurActif.Id && p.HeureSortie == null);

        if (sessionOuverte != null)
        {
            MessageBox.Show($"Vous avez déjà pointé votre arrivée à {sessionOuverte.HeureArrivee:HH:mm:ss}. Pointez d'abord votre sortie.", "Déjà en poste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DateTime maintenant = DateTime.Now;
        db.Pointages.Add(new Pointage
        {
            PharmacienId = _utilisateurActif.Id,
            DateJour = maintenant.Date,
            HeureArrivee = maintenant
        });
        db.SaveChanges();

        ChargerMesPointages();
        MessageBox.Show($"Arrivée enregistrée automatiquement à {maintenant:HH:mm:ss}.", "Pointage Arrivée", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnPointerSortie_Click(object? sender, EventArgs e)
    {
        if (_utilisateurActif == null) return;

        using var db = new PharmacieContext();
        var sessionOuverte = db.Pointages
            .OrderByDescending(p => p.HeureArrivee)
            .FirstOrDefault(p => p.PharmacienId == _utilisateurActif.Id && p.HeureSortie == null);

        if (sessionOuverte == null)
        {
            MessageBox.Show("Aucun pointage d'arrivée actif trouvé. Cliquez d'abord sur Pointer Arrivée.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DateTime maintenant = DateTime.Now;
        sessionOuverte.HeureSortie = maintenant;
        db.SaveChanges();

        ChargerMesPointages();
        MessageBox.Show($"Sortie enregistrée à {maintenant:HH:mm:ss} (Durée : {sessionOuverte.DureeHeures()} h).", "Pointage Sortie", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ChargerMesPointages()
    {
        if (_utilisateurActif == null) return;

        using var db = new PharmacieContext();
        var mesPointages = db.Pointages
            .Where(p => p.PharmacienId == _utilisateurActif.Id)
            .OrderByDescending(p => p.HeureArrivee)
            .ToList();

        var actif = mesPointages.FirstOrDefault(p => p.HeureSortie == null);
        _lblStatutPointage.Text = actif != null
            ? $"Statut actuel : EN POSTE depuis {actif.HeureArrivee:HH:mm:ss}"
            : "Statut actuel : HORS POSTE (Cliquez sur Pointer Arrivée pour démarrer)";

        _dgvMesPointages.DataSource = mesPointages.Select(p => new
        {
            Date = p.DateJour.ToString("dd/MM/yyyy"),
            Arrivee = p.HeureArrivee.ToString("HH:mm:ss"),
            Sortie = p.HeureSortie.HasValue ? p.HeureSortie.Value.ToString("HH:mm:ss") : "En cours...",
            Duree = p.HeureSortie.HasValue ? $"{p.DureeHeures()} h" : "-"
        }).ToList();
    }

    // =========================================================================
    // 2. MODULE VENTES : CALCUL INSTANTANÉ DU PRIX + DICTIONNAIRE AUTO + EXTRAIT
    // =========================================================================
    private void ConstruireModuleVentes()
    {
        _panierVente.Clear();
        var tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F) };

        var tabSaisie = new TabPage("Nouvelle Vente / Délivrance");
        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 430 };

        var panelColonnes = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, Padding = new Padding(6) };
        panelColonnes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        panelColonnes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        panelColonnes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));

        // --- Colonne 1 : Sélection Médicaments & Devis / Ticket instantané ---
        var grpArticles = new GroupBox
        {
            Text = "1. Sélection Produits && Calcul Prix Instantané",
            Dock = DockStyle.Fill,
            Padding = new Padding(8)
        };
        var tblArt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6 };
        tblArt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        tblArt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
        tblArt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblArt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblArt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblArt.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblArt.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblArt.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _cmbVenteMed = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbVenteMed.SelectedIndexChanged += (_, _) => MettreAJourApercuPrixEtOrdonnance();

        _numVenteQte = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 1000, Value = 1 };
        _numVenteQte.ValueChanged += (_, _) => MettreAJourApercuPrixEtOrdonnance();

        _lblApercuPrixLigne = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(21, 101, 192),
            UseMnemonic = false,
            Margin = new Padding(3, 4, 3, 4)
        };

        var flowPanierBtn = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        var btnAjouterLigne = CreerBoutonAction("+ Ajouter au ticket", Color.FromArgb(21, 101, 192));
        var btnRetirerDernier = CreerBoutonAction("- Retirer dernier", Color.DarkOrange);
        var btnViderPanier = CreerBoutonAction("Vider ticket", Color.DimGray);

        btnAjouterLigne.Click += BtnAjouterAuPanier_Click;
        btnRetirerDernier.Click += (_, _) =>
        {
            if (_panierVente.Count > 0)
            {
                _panierVente.RemoveAt(_panierVente.Count - 1);
                MettreAJourApercuPrixEtOrdonnance();
            }
        };
        btnViderPanier.Click += (_, _) => { _panierVente.Clear(); MettreAJourApercuPrixEtOrdonnance(); };

        flowPanierBtn.Controls.AddRange(new Control[] { btnAjouterLigne, btnRetirerDernier, btnViderPanier });

        _txtDetailTicket = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.FromArgb(250, 252, 255),
            Font = new Font("Consolas", 9.5F)
        };

        _lblTotalTicket = new Label
        {
            Text = "TOTAL À PAYER : 0,000 DT",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(46, 125, 50),
            UseMnemonic = false,
            Padding = new Padding(4, 6, 4, 4)
        };

        AjouterChamp(tblArt, "Médicament :", _cmbVenteMed, 0, 0);
        AjouterChamp(tblArt, "Quantité :", _numVenteQte, 0, 1);
        tblArt.Controls.Add(_lblApercuPrixLigne, 0, 2);
        tblArt.SetColumnSpan(_lblApercuPrixLigne, 2);
        tblArt.Controls.Add(flowPanierBtn, 0, 3);
        tblArt.SetColumnSpan(flowPanierBtn, 2);
        tblArt.Controls.Add(_txtDetailTicket, 0, 4);
        tblArt.SetColumnSpan(_txtDetailTicket, 2);
        tblArt.Controls.Add(_lblTotalTicket, 0, 5);
        tblArt.SetColumnSpan(_lblTotalTicket, 2);

        grpArticles.Controls.Add(tblArt);

        // --- Colonne 2 : Client ---
        var grpClient = new GroupBox
        {
            Text = "2. Client (Saisir le Nom : recherche ou ajout auto)",
            Dock = DockStyle.Fill,
            Padding = new Padding(8)
        };
        var tblClient = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        tblClient.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tblClient.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));

        _txtClientNom = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Tapez le nom du client..." };
        _txtClientNom.TextChanged += TxtClientNom_TextChanged;
        _lblStatutClient = new Label { Text = "Laissez vide pour client anonyme", AutoSize = true, ForeColor = Color.DimGray, UseMnemonic = false };
        _txtClientPrenom = new TextBox { Dock = DockStyle.Fill };
        _txtClientTel = new TextBox { Dock = DockStyle.Fill };
        _txtClientAdresse = new TextBox { Dock = DockStyle.Fill };
        _txtClientCnam = new TextBox { Dock = DockStyle.Fill };
        _cmbVentePaiement = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbVentePaiement.Items.AddRange(new object[] { "Espèces", "Carte Bancaire", "Chèque", "CNAM / Tiers Payant" });
        _cmbVentePaiement.SelectedIndex = 0;

        AjouterChamp(tblClient, "Nom Client :", _txtClientNom, 0, 0);
        tblClient.Controls.Add(_lblStatutClient, 1, 1);
        AjouterChamp(tblClient, "Prénom :", _txtClientPrenom, 0, 2);
        AjouterChamp(tblClient, "Téléphone :", _txtClientTel, 0, 3);
        AjouterChamp(tblClient, "Adresse :", _txtClientAdresse, 0, 4);
        AjouterChamp(tblClient, "N° CNAM :", _txtClientCnam, 0, 5);
        AjouterChamp(tblClient, "Paiement :", _cmbVentePaiement, 0, 6);

        grpClient.Controls.Add(tblClient);

        // --- Colonne 3 : Ordonnance & Médecin ---
        _grpOrdonnance = new GroupBox
        {
            Text = "3. Ordonnance && Médecin (Recherche ou ajout auto)",
            Dock = DockStyle.Fill,
            Padding = new Padding(8)
        };
        var tblMedecin = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        tblMedecin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        tblMedecin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));

        _txtNumOrdonnance = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Si sur ordonnance" };
        _txtMedecinNom = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Tapez le nom du médecin..." };
        _txtMedecinNom.TextChanged += TxtMedecinNom_TextChanged;
        _lblStatutMedecin = new Label { Text = "Optionnel si sans ordonnance", AutoSize = true, ForeColor = Color.DimGray, UseMnemonic = false };
        _txtMedecinPrenom = new TextBox { Dock = DockStyle.Fill };
        _txtMedecinTel = new TextBox { Dock = DockStyle.Fill };
        _txtMedecinSpec = new TextBox { Dock = DockStyle.Fill };
        _txtMedecinOrdre = new TextBox { Dock = DockStyle.Fill };

        var btnConfirmerVente = CreerBoutonAction("Confirmer et Encaisser la Vente", Color.FromArgb(46, 125, 50));
        btnConfirmerVente.Click += BtnEnregistrerVente_Click;

        AjouterChamp(tblMedecin, "N° Ordonnance :", _txtNumOrdonnance, 0, 0);
        AjouterChamp(tblMedecin, "Nom Médecin :", _txtMedecinNom, 0, 1);
        tblMedecin.Controls.Add(_lblStatutMedecin, 1, 2);
        AjouterChamp(tblMedecin, "Prénom :", _txtMedecinPrenom, 0, 3);
        AjouterChamp(tblMedecin, "Téléphone :", _txtMedecinTel, 0, 4);
        AjouterChamp(tblMedecin, "Spécialité :", _txtMedecinSpec, 0, 5);
        AjouterChamp(tblMedecin, "N° Ordre :", _txtMedecinOrdre, 0, 6);
        tblMedecin.Controls.Add(btnConfirmerVente, 0, 7);
        tblMedecin.SetColumnSpan(btnConfirmerVente, 2);

        _grpOrdonnance.Controls.Add(tblMedecin);

        panelColonnes.Controls.Add(grpArticles, 0, 0);
        panelColonnes.Controls.Add(grpClient, 1, 0);
        panelColonnes.Controls.Add(_grpOrdonnance, 2, 0);
        split.Panel1.Controls.Add(panelColonnes);

        _dgvVentesRecent = CreerGrille();
        split.Panel2.Controls.Add(_dgvVentesRecent);
        tabSaisie.Controls.Add(split);

        // --- Onglet 2 : Extrait des Ventes ---
        var tabExtrait = new TabPage("Extrait des Ventes (Jour / Semaine / Mois)");
        var panelTopExtrait = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(10)
        };

        panelTopExtrait.Controls.Add(new Label { Text = "Période :", AutoSize = true, Margin = new Padding(0, 8, 8, 0), Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), UseMnemonic = false });
        _cmbPeriodeVentes = new ComboBox { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 5, 15, 0) };
        _cmbPeriodeVentes.Items.AddRange(new object[] { "Jour", "Semaine", "Mois", "Tout" });
        _cmbPeriodeVentes.SelectedIndex = 0;
        _cmbPeriodeVentes.SelectedIndexChanged += (_, _) => ChargerExtraitVentes();

        var btnActualiserExtrait = CreerBoutonAction("Actualiser l'Extrait", Color.FromArgb(21, 101, 192));
        btnActualiserExtrait.Click += (_, _) => ChargerExtraitVentes();

        var btnExportVentesCsv = CreerBoutonAction("Exporter CSV (Excel)", Color.FromArgb(46, 125, 50));
        btnExportVentesCsv.Click += (_, _) => ExporterGrilleVersCsv(_dgvExtraitVentes, "Extrait_Ventes");

        _lblTotalExtraitVentes = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(46, 125, 50),
            Margin = new Padding(20, 8, 0, 0),
            UseMnemonic = false
        };

        panelTopExtrait.Controls.Add(_cmbPeriodeVentes);
        panelTopExtrait.Controls.Add(btnActualiserExtrait);
        panelTopExtrait.Controls.Add(btnExportVentesCsv);
        panelTopExtrait.Controls.Add(_lblTotalExtraitVentes);

        _dgvExtraitVentes = CreerGrille();
        tabExtrait.Controls.Add(_dgvExtraitVentes);
        tabExtrait.Controls.Add(panelTopExtrait);

        tabs.TabPages.Add(tabSaisie);
        tabs.TabPages.Add(tabExtrait);
        _panelBody.Controls.Add(tabs);

        ChargerListesVentes();
        ChargerVentesRecentes();
        ChargerExtraitVentes();
    }

    private void ChargerListesVentes()
    {
        using var db = new PharmacieContext();
        _cmbVenteMed.DataSource = db.Medicaments.OrderBy(m => m.Nom).ToList();
        _cmbVenteMed.DisplayMember = "Nom";
        _cmbVenteMed.ValueMember = "Code";

        _dictClients = db.Clients
            .AsEnumerable()
            .GroupBy(c => c.Nom.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        ConfigurerAutoComplete(_txtClientNom, _dictClients.Keys);

        _dictMedecins = db.Medecins
            .AsEnumerable()
            .GroupBy(m => m.Nom.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        ConfigurerAutoComplete(_txtMedecinNom, _dictMedecins.Keys);

        MettreAJourApercuPrixEtOrdonnance();
    }

    private void TxtClientNom_TextChanged(object? sender, EventArgs e)
    {
        string nom = _txtClientNom.Text.Trim();
        if (string.IsNullOrEmpty(nom))
        {
            _lblStatutClient.Text = "Laissez vide pour client anonyme";
            _lblStatutClient.ForeColor = Color.DimGray;
            return;
        }

        if (_dictClients.TryGetValue(nom, out var clientExistant))
        {
            _txtClientPrenom.Text = clientExistant.Prenom;
            _txtClientTel.Text = clientExistant.Telephone;
            _txtClientAdresse.Text = clientExistant.Adresse;
            _txtClientCnam.Text = clientExistant.NumeroCnam;
            _lblStatutClient.Text = "✓ Client existant reconnu (données chargées)";
            _lblStatutClient.ForeColor = Color.FromArgb(46, 125, 50);
        }
        else
        {
            _lblStatutClient.Text = "+ Nouveau client (sera ajouté automatiquement)";
            _lblStatutClient.ForeColor = Color.FromArgb(21, 101, 192);
        }
    }

    private void TxtMedecinNom_TextChanged(object? sender, EventArgs e)
    {
        string nom = _txtMedecinNom.Text.Trim();
        if (string.IsNullOrEmpty(nom))
        {
            _lblStatutMedecin.Text = "Saisir le nom du médecin";
            _lblStatutMedecin.ForeColor = Color.DimGray;
            return;
        }

        if (_dictMedecins.TryGetValue(nom, out var medecinExistant))
        {
            _txtMedecinPrenom.Text = medecinExistant.Prenom;
            _txtMedecinTel.Text = medecinExistant.Telephone;
            _txtMedecinSpec.Text = medecinExistant.Specialite;
            _txtMedecinOrdre.Text = medecinExistant.NumeroOrdre;
            _lblStatutMedecin.Text = "✓ Médecin existant reconnu (données chargées)";
            _lblStatutMedecin.ForeColor = Color.FromArgb(46, 125, 50);
        }
        else
        {
            _lblStatutMedecin.Text = "+ Nouveau médecin (sera ajouté automatiquement)";
            _lblStatutMedecin.ForeColor = Color.FromArgb(21, 101, 192);
        }
    }

    private void MettreAJourApercuPrixEtOrdonnance()
    {
        if (_cmbVenteMed.SelectedItem is not Medicament med) return;

        int qte = (int)_numVenteQte.Value;
        decimal sousTotal = med.PrixUnitaire * qte;
        _lblApercuPrixLigne.Text = $"Prix : {med.PrixUnitaire:0.000} DT × {qte} = {sousTotal:0.000} DT  (Stock : {med.QuantiteStock})";

        bool ordonnanceRequise = med.SurOrdonnance || _panierVente.Any(x => x.Med.SurOrdonnance);
        _grpOrdonnance.Text = ordonnanceRequise
            ? "3. Ordonnance OBLIGATOIRE && Médecin (Recherche ou ajout auto)"
            : "3. Ordonnance (Facultative) && Médecin";

        ActualiserAffichageTicket();
    }

    private void BtnAjouterAuPanier_Click(object? sender, EventArgs e)
    {
        if (_cmbVenteMed.SelectedItem is not Medicament med) return;
        int qte = (int)_numVenteQte.Value;

        int index = _panierVente.FindIndex(x => x.Med.Code == med.Code);
        int qteTotaleDemandee = qte + (index >= 0 ? _panierVente[index].Quantite : 0);

        if (med.QuantiteStock < qteTotaleDemandee)
        {
            MessageBox.Show($"Stock insuffisant pour {med.Nom} (Disponible : {med.QuantiteStock}).", "Stock insuffisant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (index >= 0)
            _panierVente[index] = (med, qteTotaleDemandee);
        else
            _panierVente.Add((med, qte));

        MettreAJourApercuPrixEtOrdonnance();
    }

    private void ActualiserAffichageTicket()
    {
        if (_panierVente.Count == 0)
        {
            if (_cmbVenteMed.SelectedItem is Medicament medCourant)
            {
                int qte = (int)_numVenteQte.Value;
                decimal totalDirect = medCourant.PrixUnitaire * qte;
                _txtDetailTicket.Text = $"[Devis direct - cliquez '+ Ajouter au ticket' pour cumuler]\r\n• {medCourant.Nom} : {medCourant.PrixUnitaire:0.000} DT × {qte} = {totalDirect:0.000} DT";
                _lblTotalTicket.Text = $"TOTAL À PAYER : {totalDirect:0.000} DT";
            }
            else
            {
                _txtDetailTicket.Clear();
                _lblTotalTicket.Text = "TOTAL À PAYER : 0,000 DT";
            }
            return;
        }

        var lignesTxt = _panierVente.Select(x =>
            $"• {x.Med.Nom} : {x.Med.PrixUnitaire:0.000} DT × {x.Quantite} = {x.Med.PrixUnitaire * x.Quantite:0.000} DT");
        _txtDetailTicket.Text = string.Join("\r\n", lignesTxt);

        decimal total = _panierVente.Sum(x => x.Med.PrixUnitaire * x.Quantite);
        _lblTotalTicket.Text = $"TOTAL À PAYER : {total:0.000} DT";
    }

    private void BtnEnregistrerVente_Click(object? sender, EventArgs e)
    {
        if (_utilisateurActif == null) return;

        var articlesAVendre = new List<(Medicament Med, int Quantite)>(_panierVente);
        if (articlesAVendre.Count == 0 && _cmbVenteMed.SelectedItem is Medicament medDirect)
            articlesAVendre.Add((medDirect, (int)_numVenteQte.Value));

        if (articlesAVendre.Count == 0)
        {
            MessageBox.Show("Veuillez sélectionner au moins un médicament.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        decimal montantTotal = articlesAVendre.Sum(x => x.Med.PrixUnitaire * x.Quantite);
        string resumeLignes = string.Join("\n", articlesAVendre.Select(x => $"- {x.Med.Nom} (x{x.Quantite}) : {x.Med.PrixUnitaire * x.Quantite:0.000} DT"));

        if (MessageBox.Show(
            $"Confirmer l'encaissement auprès du client ?\n\n{resumeLignes}\n\nMontant total à payer : {montantTotal:0.000} DT",
            "Confirmation client",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            using var db = new PharmacieContext();
            var pharmacienDb = db.Pharmaciens.Find(_utilisateurActif.Id);
            if (pharmacienDb == null) return;

            var medsDb = new List<(Medicament MedDb, int Qte)>();
            foreach (var item in articlesAVendre)
            {
                var medDb = db.Medicaments.Find(item.Med.Code);
                if (medDb == null) continue;
                if (medDb.QuantiteStock < item.Quantite)
                {
                    MessageBox.Show($"Stock insuffisant pour {medDb.Nom} (Disponible : {medDb.QuantiteStock}).", "Stock insuffisant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                medsDb.Add((medDb, item.Quantite));
            }

            Client? client = null;
            string nomClient = _txtClientNom.Text.Trim();
            if (!string.IsNullOrWhiteSpace(nomClient))
            {
                if (_dictClients.TryGetValue(nomClient, out var clientCache))
                    client = db.Clients.Find(clientCache.Id);

                if (client == null)
                {
                    client = new Client(
                        0,
                        nomClient,
                        string.IsNullOrWhiteSpace(_txtClientPrenom.Text) ? "-" : _txtClientPrenom.Text.Trim(),
                        _txtClientTel.Text.Trim(),
                        _txtClientAdresse.Text.Trim(),
                        _txtClientCnam.Text.Trim());
                    db.Clients.Add(client);
                    db.SaveChanges();
                    _dictClients[nomClient] = client;
                }
            }

            Ordonnance? ordonnance = null;
            bool exigeOrdonnance = medsDb.Any(x => x.MedDb.SurOrdonnance);
            if (exigeOrdonnance)
            {
                if (string.IsNullOrWhiteSpace(_txtNumOrdonnance.Text))
                {
                    MessageBox.Show("Au moins un médicament exige une ordonnance : veuillez saisir le numéro d'ordonnance.", "Ordonnance requise", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string nomMedecin = _txtMedecinNom.Text.Trim();
                if (string.IsNullOrWhiteSpace(nomMedecin))
                {
                    MessageBox.Show("Veuillez saisir le nom du médecin prescripteur.", "Médecin requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Medecin? medecin = null;
                if (_dictMedecins.TryGetValue(nomMedecin, out var medecinCache))
                    medecin = db.Medecins.Find(medecinCache.Id);

                if (medecin == null)
                {
                    medecin = new Medecin(
                        0,
                        nomMedecin,
                        string.IsNullOrWhiteSpace(_txtMedecinPrenom.Text) ? "-" : _txtMedecinPrenom.Text.Trim(),
                        _txtMedecinTel.Text.Trim(),
                        _txtMedecinSpec.Text.Trim(),
                        _txtMedecinOrdre.Text.Trim());
                    db.Medecins.Add(medecin);
                    db.SaveChanges();
                    _dictMedecins[nomMedecin] = medecin;
                }

                if (client == null)
                {
                    MessageBox.Show("Une vente sur ordonnance doit être associée à un client (saisissez son nom).", "Client requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ordonnance = new Ordonnance(0, DateTime.Now, medecin, client)
                {
                    NumeroOrdonnance = _txtNumOrdonnance.Text.Trim()
                };
                db.Ordonnances.Add(ordonnance);
            }

            var vente = new Vente(0, pharmacienDb, _cmbVentePaiement.SelectedItem?.ToString() ?? "Espèces", client, ordonnance);
            foreach (var (medDb, qte) in medsDb)
            {
                vente.AjouterLigne(medDb, qte);
                medDb.QuantiteStock -= qte;

                db.MouvementsStock.Add(new MouvementStock
                {
                    MedicamentCode = medDb.Code,
                    TypeMouvement = MouvementStock.TypeSortie,
                    Quantite = qte,
                    DateMouvement = DateTime.Now,
                    Motif = $"Vente ({vente.ModePaiement})",
                    Responsable = pharmacienDb.NomComplet()
                });
            }

            db.Ventes.Add(vente);
            db.SaveChanges();

            _panierVente.Clear();
            _txtClientNom.Clear(); _txtClientPrenom.Clear(); _txtClientTel.Clear(); _txtClientAdresse.Clear(); _txtClientCnam.Clear();
            _txtNumOrdonnance.Clear(); _txtMedecinNom.Clear(); _txtMedecinPrenom.Clear(); _txtMedecinTel.Clear(); _txtMedecinSpec.Clear(); _txtMedecinOrdre.Clear();

            ChargerListesVentes();
            ChargerVentesRecentes();
            ChargerExtraitVentes();
            MessageBox.Show($"Vente encaissée avec succès !\nTotal : {vente.Total():0.000} DT", "Vente validée", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erreur lors de la vente", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ChargerVentesRecentes()
    {
        using var db = new PharmacieContext();
        _dgvVentesRecent.DataSource = db.Ventes
            .Include(v => v.Client)
            .Include(v => v.Pharmacien)
            .Include(v => v.Ordonnance).ThenInclude(o => o!.Medecin)
            .Include(v => v.Lignes).ThenInclude(l => l.Medicament)
            .OrderByDescending(v => v.DateVente)
            .Take(30)
            .ToList()
            .Select(v => new
            {
                v.Id,
                Date = v.DateVente.ToString("dd/MM/yyyy HH:mm"),
                Client = v.Client != null ? v.Client.NomComplet() : "Anonyme",
                Medecin = v.Ordonnance != null ? v.Ordonnance.Medecin.ToString() : "-",
                Articles = string.Join(", ", v.Lignes.Select(l => $"{l.Medicament.Nom} (x{l.Quantite})")),
                TotalDT = $"{v.Total():0.000} DT",
                v.ModePaiement,
                Pharmacien = v.Pharmacien.NomComplet()
            })
            .ToList();
    }

    private void ChargerExtraitVentes()
    {
        string periode = _cmbPeriodeVentes.SelectedItem?.ToString() ?? "Jour";
        DateTime dateDebut = ObtenirDateDebutPeriode(periode);

        using var db = new PharmacieContext();
        var ventes = db.Ventes
            .Include(v => v.Client)
            .Include(v => v.Pharmacien)
            .Include(v => v.Lignes).ThenInclude(l => l.Medicament)
            .Where(v => v.DateVente >= dateDebut)
            .OrderByDescending(v => v.DateVente)
            .ToList();

        decimal totalCa = ventes.Sum(v => v.Total());
        _lblTotalExtraitVentes.Text = $"Nombre de ventes ({periode}) : {ventes.Count}   |   Chiffre d'affaires total : {totalCa:0.000} DT";

        _dgvExtraitVentes.DataSource = ventes.Select(v => new
        {
            v.Id,
            Date = v.DateVente.ToString("dd/MM/yyyy HH:mm"),
            Client = v.Client != null ? v.Client.NomComplet() : "Anonyme",
            Articles = string.Join(", ", v.Lignes.Select(l => $"{l.Medicament.Nom} (x{l.Quantite})")),
            MontantDT = $"{v.Total():0.000} DT",
            v.ModePaiement,
            Pharmacien = v.Pharmacien.NomComplet()
        }).ToList();
    }

    // =========================================================================
    // 3. MODULE GESTION DU STOCK (CATALOGUE, COMMANDES, RÉCEPTIONS, EXTRAIT)
    // =========================================================================
    private void ConstruireModuleStock()
    {
        var tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F) };

        // --- Onglet 1 : Catalogue & Flux Entrée/Sortie ---
        var tabCatalogue = new TabPage("Catalogue Produits & Flux Entrée/Sortie");
        var splitCat = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 335 };

        var tblHautStock = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        tblHautStock.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        tblHautStock.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));

        var grpProduit = new GroupBox
        {
            Text = "Ajouter / Modifier un Médicament (Saisir le Nom du fournisseur : recherche ou ajout auto)",
            Dock = DockStyle.Fill,
            Padding = new Padding(8)
        };
        var tblMed = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, AutoScroll = true };
        tblMed.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        tblMed.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        tblMed.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblMed.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

        _txtMedCode = new TextBox { Dock = DockStyle.Fill };
        _txtMedNom = new TextBox { Dock = DockStyle.Fill };
        _txtMedCat = new TextBox { Dock = DockStyle.Fill };
        _numMedPrix = new NumericUpDown { Dock = DockStyle.Fill, DecimalPlaces = 3, Maximum = 10000 };
        _numMedSeuil = new NumericUpDown { Dock = DockStyle.Fill, Maximum = 10000, Value = 5 };
        _numMedStockInit = new NumericUpDown { Dock = DockStyle.Fill, Maximum = 100000 };
        _chkMedOrdonnance = new CheckBox { Text = "Sur ordonnance", AutoSize = true };

        _txtFournNomMed = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Tapez le nom du fournisseur..." };
        _txtFournNomMed.TextChanged += (_, _) => RemplirFournisseurDepuisDictionnaire(_txtFournNomMed, _txtFournTelMed, _txtFournAdrMed, _lblStatutFournMed);
        _lblStatutFournMed = new Label { Text = "Optionnel", AutoSize = true, ForeColor = Color.DimGray, UseMnemonic = false };
        _txtFournTelMed = new TextBox { Dock = DockStyle.Fill };
        _txtFournAdrMed = new TextBox { Dock = DockStyle.Fill };

        AjouterChamp(tblMed, "Code :", _txtMedCode, 0, 0);
        AjouterChamp(tblMed, "Nom :", _txtMedNom, 2, 0);
        AjouterChamp(tblMed, "Catégorie :", _txtMedCat, 0, 1);
        AjouterChamp(tblMed, "Prix (DT) :", _numMedPrix, 2, 1);
        AjouterChamp(tblMed, "Seuil alerte :", _numMedSeuil, 0, 2);
        AjouterChamp(tblMed, "Stock initial :", _numMedStockInit, 2, 2);
        AjouterChamp(tblMed, "Nom Fourn. :", _txtFournNomMed, 0, 3);
        tblMed.Controls.Add(_lblStatutFournMed, 2, 3);
        tblMed.SetColumnSpan(_lblStatutFournMed, 2);
        AjouterChamp(tblMed, "Tél Fourn. :", _txtFournTelMed, 0, 4);
        AjouterChamp(tblMed, "Adr. Fourn. :", _txtFournAdrMed, 2, 4);

        tblMed.Controls.Add(_chkMedOrdonnance, 0, 5);
        var flowMedBtn = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        var btnSaveMed = CreerBoutonAction("Enregistrer Produit", Color.FromArgb(46, 125, 50));
        var btnViderMed = CreerBoutonAction("Nouveau / Vider", Color.DimGray);
        btnSaveMed.Click += BtnEnregistrerMedicament_Click;
        btnViderMed.Click += (_, _) => ViderChampsMedicament();
        flowMedBtn.Controls.AddRange(new Control[] { btnSaveMed, btnViderMed });
        tblMed.Controls.Add(flowMedBtn, 1, 5);
        tblMed.SetColumnSpan(flowMedBtn, 3);

        grpProduit.Controls.Add(tblMed);

        var grpFlux = new GroupBox
        {
            Text = "Mouvement Manuel (Entrée / Sortie)",
            Dock = DockStyle.Fill,
            Padding = new Padding(8)
        };
        var tblFlux = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        tblFlux.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        tblFlux.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));

        _cmbFluxMed = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbFluxType = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbFluxType.Items.AddRange(new object[] { MouvementStock.TypeEntree, MouvementStock.TypeSortie });
        _cmbFluxType.SelectedIndex = 0;
        _numFluxQte = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 10000, Value = 1 };
        _txtFluxMotif = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Ex: Réception directe, Péremption..." };

        AjouterChamp(tblFlux, "Produit :", _cmbFluxMed, 0, 0);
        AjouterChamp(tblFlux, "Type flux :", _cmbFluxType, 0, 1);
        AjouterChamp(tblFlux, "Quantité :", _numFluxQte, 0, 2);
        AjouterChamp(tblFlux, "Motif :", _txtFluxMotif, 0, 3);

        var btnValiderFlux = CreerBoutonAction("Valider Mouvement", Color.FromArgb(21, 101, 192));
        btnValiderFlux.Click += BtnValiderMouvementManuel_Click;
        tblFlux.Controls.Add(btnValiderFlux, 1, 4);

        grpFlux.Controls.Add(tblFlux);

        tblHautStock.Controls.Add(grpProduit, 0, 0);
        tblHautStock.Controls.Add(grpFlux, 1, 0);
        splitCat.Panel1.Controls.Add(tblHautStock);

        // Barre de recherche rapide au-dessus de la grille stock
        var panelBasCatalogue = new Panel { Dock = DockStyle.Fill };
        var barRecherche = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(4)
        };
        barRecherche.Controls.Add(new Label { Text = "Rechercher produit (Code / Nom / Catégorie) :", AutoSize = true, Margin = new Padding(4, 7, 6, 0), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), UseMnemonic = false });
        _txtRechercheStock = new TextBox { Width = 300, PlaceholderText = "Tapez pour filtrer..." };
        _txtRechercheStock.TextChanged += (_, _) => FiltrerCatalogueStock();
        barRecherche.Controls.Add(_txtRechercheStock);

        _dgvStockCatalogue = CreerGrille();
        _dgvStockCatalogue.CellClick += DgvStockCatalogue_CellClick;
        _dgvStockCatalogue.DataBindingComplete += (_, _) => ColorerLignesAlertesStock(_dgvStockCatalogue, "Etat");

        panelBasCatalogue.Controls.Add(_dgvStockCatalogue);
        panelBasCatalogue.Controls.Add(barRecherche);
        splitCat.Panel2.Controls.Add(panelBasCatalogue);
        tabCatalogue.Controls.Add(splitCat);

        // --- Onglet 2 : Commandes Fournisseurs & Réceptions ---
        var tabCommandes = new TabPage("Commandes Fournisseurs & Réceptions");
        var splitCmd = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 235 };

        var tblCmd = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, Padding = new Padding(12) };
        tblCmd.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        tblCmd.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        tblCmd.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        tblCmd.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));

        _cmbCmdMed = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        _numCmdQte = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 50000, Value = 10 };
        _txtFournNomCmd = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Tapez le nom du fournisseur..." };
        _txtFournNomCmd.TextChanged += (_, _) => RemplirFournisseurDepuisDictionnaire(_txtFournNomCmd, _txtFournTelCmd, _txtFournAdrCmd, _lblStatutFournCmd);
        _lblStatutFournCmd = new Label { Text = "Recherche ou ajout auto", AutoSize = true, ForeColor = Color.DimGray, UseMnemonic = false };
        _txtFournTelCmd = new TextBox { Dock = DockStyle.Fill };
        _txtFournAdrCmd = new TextBox { Dock = DockStyle.Fill };

        AjouterChamp(tblCmd, "Médicament :", _cmbCmdMed, 0, 0);
        AjouterChamp(tblCmd, "Quantité :", _numCmdQte, 2, 0);
        AjouterChamp(tblCmd, "Nom Fournisseur :", _txtFournNomCmd, 0, 1);
        tblCmd.Controls.Add(_lblStatutFournCmd, 2, 1);
        tblCmd.SetColumnSpan(_lblStatutFournCmd, 2);
        AjouterChamp(tblCmd, "Tél Fournisseur :", _txtFournTelCmd, 0, 2);
        AjouterChamp(tblCmd, "Adr. Fournisseur :", _txtFournAdrCmd, 2, 2);

        var flowCmdBtn = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        var btnPasserCmd = CreerBoutonAction("Enregistrer la Commande", Color.FromArgb(230, 81, 0));
        var btnConfirmerReception = CreerBoutonAction("Confirmer la Réception (ligne sélectionnée)", Color.FromArgb(46, 125, 50));

        btnPasserCmd.Click += BtnPasserCommande_Click;
        btnConfirmerReception.Click += BtnConfirmerReception_Click;

        flowCmdBtn.Controls.Add(btnPasserCmd);
        flowCmdBtn.Controls.Add(btnConfirmerReception);
        tblCmd.Controls.Add(flowCmdBtn, 0, 3);
        tblCmd.SetColumnSpan(flowCmdBtn, 4);

        splitCmd.Panel1.Controls.Add(tblCmd);

        _dgvCommandes = CreerGrille();
        splitCmd.Panel2.Controls.Add(_dgvCommandes);
        tabCommandes.Controls.Add(splitCmd);

        // --- Onglet 3 : Extrait Détaillé du Stock & Top Mouvements ---
        var tabExtraitStock = new TabPage("Extrait Détaillé du Stock & Top Produits");
        var panelTopExtStock = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(10)
        };

        panelTopExtStock.Controls.Add(new Label { Text = "Période d'analyse :", AutoSize = true, Margin = new Padding(0, 8, 8, 0), Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), UseMnemonic = false });
        _cmbPeriodeStock = new ComboBox { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 5, 15, 0) };
        _cmbPeriodeStock.Items.AddRange(new object[] { "Jour", "Semaine", "Mois", "Tout" });
        _cmbPeriodeStock.SelectedIndex = 0;
        _cmbPeriodeStock.SelectedIndexChanged += (_, _) => ChargerExtraitStock();

        var btnRefreshStockExt = CreerBoutonAction("Actualiser l'Extrait Stock", Color.FromArgb(21, 101, 192));
        btnRefreshStockExt.Click += (_, _) => ChargerExtraitStock();

        var btnExportStockCsv = CreerBoutonAction("Exporter État Stock CSV", Color.FromArgb(46, 125, 50));
        btnExportStockCsv.Click += (_, _) => ExporterGrilleVersCsv(_dgvExtraitStockEtat, "Extrait_Stock");

        panelTopExtStock.Controls.Add(_cmbPeriodeStock);
        panelTopExtStock.Controls.Add(btnRefreshStockExt);
        panelTopExtStock.Controls.Add(btnExportStockCsv);

        var tblGrillesExtrait = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        tblGrillesExtrait.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblGrillesExtrait.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblGrillesExtrait.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblGrillesExtrait.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        var grpEtat = new GroupBox { Text = "État détaillé du Stock actuel", Dock = DockStyle.Fill };
        _dgvExtraitStockEtat = CreerGrille();
        _dgvExtraitStockEtat.DataBindingComplete += (_, _) => ColorerLignesAlertesStock(_dgvExtraitStockEtat, "Statut");
        grpEtat.Controls.Add(_dgvExtraitStockEtat);

        var grpTop = new GroupBox { Text = "Produits les plus mouvementés (Entrées + Sorties + Commandes sur la période)", Dock = DockStyle.Fill };
        _dgvExtraitTopMouvements = CreerGrille();
        grpTop.Controls.Add(_dgvExtraitTopMouvements);

        var grpJournal = new GroupBox { Text = "Historique détaillé des mouvements (Entrées / Sorties) sur la période", Dock = DockStyle.Fill };
        _dgvExtraitJournalFlux = CreerGrille();
        grpJournal.Controls.Add(_dgvExtraitJournalFlux);

        tblGrillesExtrait.Controls.Add(grpEtat, 0, 0);
        tblGrillesExtrait.Controls.Add(grpTop, 1, 0);
        tblGrillesExtrait.Controls.Add(grpJournal, 0, 1);
        tblGrillesExtrait.SetColumnSpan(grpJournal, 2);

        tabExtraitStock.Controls.Add(tblGrillesExtrait);
        tabExtraitStock.Controls.Add(panelTopExtStock);

        tabs.TabPages.Add(tabCatalogue);
        tabs.TabPages.Add(tabCommandes);
        tabs.TabPages.Add(tabExtraitStock);
        _panelBody.Controls.Add(tabs);

        ChargerDonneesStock();
    }

    private void ViderChampsMedicament()
    {
        _txtMedCode.ReadOnly = false;
        _txtMedCode.Clear();
        _txtMedNom.Clear();
        _txtMedCat.Clear();
        _numMedPrix.Value = 0;
        _numMedSeuil.Value = 5;
        _numMedStockInit.Value = 0;
        _chkMedOrdonnance.Checked = false;
        _txtFournNomMed.Clear();
        _txtFournTelMed.Clear();
        _txtFournAdrMed.Clear();
    }

    private void FiltrerCatalogueStock()
    {
        string filtre = _txtRechercheStock.Text.Trim().ToLowerInvariant();
        using var db = new PharmacieContext();
        var meds = db.Medicaments
            .Include(m => m.Fournisseur)
            .OrderBy(m => m.Nom)
            .ToList()
            .Where(m => string.IsNullOrEmpty(filtre)
                        || m.Code.ToLowerInvariant().Contains(filtre)
                        || m.Nom.ToLowerInvariant().Contains(filtre)
                        || m.Categorie.ToLowerInvariant().Contains(filtre))
            .ToList();

        _dgvStockCatalogue.DataSource = meds.Select(m => new
        {
            m.Code,
            m.Nom,
            m.Categorie,
            PrixDT = m.PrixUnitaire,
            m.QuantiteStock,
            m.SeuilAlerte,
            Etat = m.QuantiteStock <= m.SeuilAlerte ? "ALERTE RUPTURE" : "OK",
            Ordonnance = m.SurOrdonnance ? "Oui" : "Non",
            Fournisseur = m.Fournisseur != null ? m.Fournisseur.Nom : "-"
        }).ToList();
    }

    private void RemplirFournisseurDepuisDictionnaire(TextBox txtNom, TextBox txtTel, TextBox txtAdr, Label lblStatut)
    {
        string nom = txtNom.Text.Trim();
        if (string.IsNullOrEmpty(nom))
        {
            lblStatut.Text = "Saisir le nom du fournisseur";
            lblStatut.ForeColor = Color.DimGray;
            return;
        }

        if (_dictFournisseurs.TryGetValue(nom, out var fournExistant))
        {
            txtTel.Text = fournExistant.Telephone;
            txtAdr.Text = fournExistant.Adresse;
            lblStatut.Text = "✓ Fournisseur existant reconnu (données chargées)";
            lblStatut.ForeColor = Color.FromArgb(46, 125, 50);
        }
        else
        {
            lblStatut.Text = "+ Nouveau fournisseur (sera ajouté automatiquement)";
            lblStatut.ForeColor = Color.FromArgb(21, 101, 192);
        }
    }

    private Fournisseur? ObtenirOuCreerFournisseur(PharmacieContext db, TextBox txtNom, TextBox txtTel, TextBox txtAdr)
    {
        string nomF = txtNom.Text.Trim();
        if (string.IsNullOrWhiteSpace(nomF)) return null;

        if (_dictFournisseurs.TryGetValue(nomF, out var fournCache))
        {
            var enBdd = db.Fournisseurs.Find(fournCache.Id);
            if (enBdd != null) return enBdd;
        }

        var nouveau = new Fournisseur(0, nomF, txtTel.Text.Trim(), txtAdr.Text.Trim());
        db.Fournisseurs.Add(nouveau);
        db.SaveChanges();
        _dictFournisseurs[nomF] = nouveau;
        return nouveau;
    }

    private void ChargerDonneesStock()
    {
        using var db = new PharmacieContext();
        var meds = db.Medicaments.Include(m => m.Fournisseur).OrderBy(m => m.Nom).ToList();

        _dictFournisseurs = db.Fournisseurs
            .AsEnumerable()
            .GroupBy(f => f.Nom.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        ConfigurerAutoComplete(_txtFournNomMed, _dictFournisseurs.Keys);
        ConfigurerAutoComplete(_txtFournNomCmd, _dictFournisseurs.Keys);

        FiltrerCatalogueStock();

        _cmbFluxMed.DataSource = meds.ToList();
        _cmbFluxMed.DisplayMember = "Nom";
        _cmbFluxMed.ValueMember = "Code";

        _cmbCmdMed.DataSource = meds.ToList();
        _cmbCmdMed.DisplayMember = "Nom";
        _cmbCmdMed.ValueMember = "Code";

        _dgvCommandes.DataSource = db.CommandesFournisseurs
            .Include(c => c.Fournisseur)
            .Include(c => c.Medicament)
            .OrderByDescending(c => c.DateCommande)
            .ToList()
            .Select(c => new
            {
                c.Id,
                DateCommande = c.DateCommande.ToString("dd/MM/yyyy HH:mm"),
                Fournisseur = c.Fournisseur.Nom,
                Medicament = c.Medicament.Nom,
                c.QuantiteCommandee,
                c.Statut,
                DateReception = c.DateReception.HasValue ? c.DateReception.Value.ToString("dd/MM/yyyy HH:mm") : "-"
            })
            .ToList();

        ChargerExtraitStock();
    }

    private void DgvStockCatalogue_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        string? code = _dgvStockCatalogue.Rows[e.RowIndex].Cells["Code"].Value?.ToString();
        if (string.IsNullOrEmpty(code)) return;

        using var db = new PharmacieContext();
        var m = db.Medicaments.Include(x => x.Fournisseur).FirstOrDefault(x => x.Code == code);
        if (m == null) return;

        _txtMedCode.Text = m.Code;
        _txtMedCode.ReadOnly = true;
        _txtMedNom.Text = m.Nom;
        _txtMedCat.Text = m.Categorie;
        _numMedPrix.Value = m.PrixUnitaire;
        _numMedSeuil.Value = m.SeuilAlerte;
        _numMedStockInit.Value = m.QuantiteStock;
        _chkMedOrdonnance.Checked = m.SurOrdonnance;
        _txtFournNomMed.Text = m.Fournisseur?.Nom ?? "";
    }

    private void BtnEnregistrerMedicament_Click(object? sender, EventArgs e)
    {
        try
        {
            string code = _txtMedCode.Text.Trim();
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(_txtMedNom.Text))
            {
                MessageBox.Show("Le code et le nom du médicament sont obligatoires.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new PharmacieContext();
            var fournisseur = ObtenirOuCreerFournisseur(db, _txtFournNomMed, _txtFournTelMed, _txtFournAdrMed);

            var existant = db.Medicaments.Find(code);
            if (existant == null)
            {
                var nouveau = new Medicament(
                    code,
                    _txtMedNom.Text.Trim(),
                    _txtMedCat.Text.Trim(),
                    _numMedPrix.Value,
                    _chkMedOrdonnance.Checked,
                    (int)_numMedSeuil.Value,
                    fournisseur)
                {
                    QuantiteStock = (int)_numMedStockInit.Value
                };
                db.Medicaments.Add(nouveau);

                if (nouveau.QuantiteStock > 0)
                {
                    db.MouvementsStock.Add(new MouvementStock
                    {
                        MedicamentCode = nouveau.Code,
                        TypeMouvement = MouvementStock.TypeEntree,
                        Quantite = nouveau.QuantiteStock,
                        DateMouvement = DateTime.Now,
                        Motif = "Stock initial",
                        Responsable = _utilisateurActif?.NomComplet() ?? "Système"
                    });
                }
            }
            else
            {
                existant.Nom = _txtMedNom.Text.Trim();
                existant.Categorie = _txtMedCat.Text.Trim();
                existant.PrixUnitaire = _numMedPrix.Value;
                existant.SeuilAlerte = (int)_numMedSeuil.Value;
                existant.SurOrdonnance = _chkMedOrdonnance.Checked;
                if (fournisseur != null) existant.Fournisseur = fournisseur;
            }

            db.SaveChanges();
            ViderChampsMedicament();
            ChargerDonneesStock();
            MessageBox.Show("Médicament enregistré avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnValiderMouvementManuel_Click(object? sender, EventArgs e)
    {
        if (_cmbFluxMed.SelectedItem is not Medicament medSel) return;

        int qte = (int)_numFluxQte.Value;
        string type = _cmbFluxType.SelectedItem?.ToString() ?? MouvementStock.TypeEntree;

        using var db = new PharmacieContext();
        var med = db.Medicaments.Find(medSel.Code);
        if (med == null) return;

        if (type == MouvementStock.TypeSortie && med.QuantiteStock < qte)
        {
            MessageBox.Show($"Stock insuffisant ({med.QuantiteStock} disponible).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (type == MouvementStock.TypeEntree)
            med.QuantiteStock += qte;
        else
            med.QuantiteStock -= qte;

        db.MouvementsStock.Add(new MouvementStock
        {
            MedicamentCode = med.Code,
            TypeMouvement = type,
            Quantite = qte,
            DateMouvement = DateTime.Now,
            Motif = string.IsNullOrWhiteSpace(_txtFluxMotif.Text) ? "Ajustement manuel" : _txtFluxMotif.Text.Trim(),
            Responsable = _utilisateurActif?.NomComplet() ?? "Système"
        });

        db.SaveChanges();
        _txtFluxMotif.Clear();
        ChargerDonneesStock();
        MessageBox.Show("Mouvement de stock enregistré.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnPasserCommande_Click(object? sender, EventArgs e)
    {
        if (_cmbCmdMed.SelectedItem is not Medicament medSel)
        {
            MessageBox.Show("Sélectionnez un médicament à commander.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var db = new PharmacieContext();
        var fournisseur = ObtenirOuCreerFournisseur(db, _txtFournNomCmd, _txtFournTelCmd, _txtFournAdrCmd);
        if (fournisseur == null)
        {
            MessageBox.Show("Veuillez saisir le nom du fournisseur.", "Fournisseur requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        db.CommandesFournisseurs.Add(new CommandeFournisseur
        {
            FournisseurId = fournisseur.Id,
            MedicamentCode = medSel.Code,
            QuantiteCommandee = (int)_numCmdQte.Value,
            DateCommande = DateTime.Now,
            Statut = CommandeFournisseur.StatutEnAttente
        });

        db.SaveChanges();
        _txtFournNomCmd.Clear(); _txtFournTelCmd.Clear(); _txtFournAdrCmd.Clear();
        ChargerDonneesStock();
        MessageBox.Show("Commande fournisseur enregistrée (Statut : En attente).", "Commande créée", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnConfirmerReception_Click(object? sender, EventArgs e)
    {
        if (_dgvCommandes.CurrentRow == null)
        {
            MessageBox.Show("Sélectionnez une commande dans le tableau ci-dessous.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int cmdId = Convert.ToInt32(_dgvCommandes.CurrentRow.Cells["Id"].Value);

        using var db = new PharmacieContext();
        var cmd = db.CommandesFournisseurs
            .Include(c => c.Medicament)
            .Include(c => c.Fournisseur)
            .FirstOrDefault(c => c.Id == cmdId);

        if (cmd == null) return;
        if (cmd.Statut == CommandeFournisseur.StatutRecue)
        {
            MessageBox.Show("Cette commande a déjà été réceptionnée.", "Déjà reçue", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        cmd.Statut = CommandeFournisseur.StatutRecue;
        cmd.DateReception = DateTime.Now;
        cmd.Medicament.QuantiteStock += cmd.QuantiteCommandee;

        db.MouvementsStock.Add(new MouvementStock
        {
            MedicamentCode = cmd.MedicamentCode,
            TypeMouvement = MouvementStock.TypeEntree,
            Quantite = cmd.QuantiteCommandee,
            DateMouvement = DateTime.Now,
            Motif = $"Réception commande #{cmd.Id} ({cmd.Fournisseur.Nom})",
            Responsable = _utilisateurActif?.NomComplet() ?? "Système"
        });

        db.SaveChanges();
        ChargerDonneesStock();
        MessageBox.Show($"Réception confirmée ! +{cmd.QuantiteCommandee} unités ajoutées au stock de {cmd.Medicament.Nom}.", "Réception validée", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ChargerExtraitStock()
    {
        string periode = _cmbPeriodeStock.SelectedItem?.ToString() ?? "Jour";
        DateTime dateDebut = ObtenirDateDebutPeriode(periode);

        using var db = new PharmacieContext();
        var meds = db.Medicaments.Include(m => m.Fournisseur).ToList();
        var mouvements = db.MouvementsStock
            .Include(m => m.Medicament)
            .Where(m => m.DateMouvement >= dateDebut)
            .OrderByDescending(m => m.DateMouvement)
            .ToList();
        var commandes = db.CommandesFournisseurs
            .Where(c => c.DateCommande >= dateDebut)
            .ToList();

        _dgvExtraitStockEtat.DataSource = meds.Select(m => new
        {
            m.Code,
            m.Nom,
            StockActuel = m.QuantiteStock,
            m.SeuilAlerte,
            ValeurStockDT = $"{m.QuantiteStock * m.PrixUnitaire:0.000} DT",
            Statut = m.QuantiteStock <= m.SeuilAlerte ? "À COMMANDER" : "Disponible"
        }).ToList();

        _dgvExtraitTopMouvements.DataSource = meds.Select(m =>
        {
            int totalEntrees = mouvements.Where(x => x.MedicamentCode == m.Code && x.TypeMouvement == MouvementStock.TypeEntree).Sum(x => x.Quantite);
            int totalSorties = mouvements.Where(x => x.MedicamentCode == m.Code && x.TypeMouvement == MouvementStock.TypeSortie).Sum(x => x.Quantite);
            int totalCmd = commandes.Where(c => c.MedicamentCode == m.Code).Sum(c => c.QuantiteCommandee);
            return new
            {
                m.Code,
                Produit = m.Nom,
                Entrees = totalEntrees,
                Sorties = totalSorties,
                Commandes = totalCmd,
                VolumeTotal = totalEntrees + totalSorties + totalCmd
            };
        })
        .OrderByDescending(x => x.VolumeTotal)
        .ToList();

        _dgvExtraitJournalFlux.DataSource = mouvements.Select(m => new
        {
            Date = m.DateMouvement.ToString("dd/MM/yyyy HH:mm"),
            Produit = m.Medicament.Nom,
            Type = m.TypeMouvement,
            m.Quantite,
            m.Motif,
            m.Responsable
        }).ToList();
    }
}