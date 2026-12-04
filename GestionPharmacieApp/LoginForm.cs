using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GestionPharmacie;

namespace GestionPharmacieApp;

public class LoginForm : Form
{
    private readonly TextBox _txtLogin = new() { Width = 220 };
    private readonly TextBox _txtMdp = new() { Width = 220, UseSystemPasswordChar = true };
    private readonly Label _lblErreur = new()
    {
        ForeColor = Color.Firebrick,
        AutoSize = true,
        Visible = false
    };

    public Pharmacien? UtilisateurConnecte { get; private set; }

    public LoginForm(string titreModule)
    {
        Text = $"Connexion - {titreModule}";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(20);
        Font = new Font("Segoe UI", 10F);

        var layout = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 5,
            AutoSize = true,
            Dock = DockStyle.Fill
        };

        var lblTitre = new Label
        {
            Text = $"Authentification requise ({titreModule})",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 14)
        };
        layout.Controls.Add(lblTitre, 0, 0);
        layout.SetColumnSpan(lblTitre, 2);

        layout.Controls.Add(new Label { Text = "Nom d'utilisateur :", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        layout.Controls.Add(_txtLogin, 1, 1);

        layout.Controls.Add(new Label { Text = "Mot de passe :", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 0, 0) }, 0, 2);
        _txtMdp.Margin = new Padding(0, 8, 0, 0);
        layout.Controls.Add(_txtMdp, 1, 2);

        _lblErreur.Margin = new Padding(0, 8, 0, 0);
        layout.Controls.Add(_lblErreur, 0, 3);
        layout.SetColumnSpan(_lblErreur, 2);

        var flowBoutons = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 14, 0, 0)
        };

        var btnValider = new Button { Text = "Se connecter", AutoSize = true, BackColor = Color.FromArgb(21, 101, 192), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        var btnAnnuler = new Button { Text = "Annuler", AutoSize = true };

        btnValider.Click += BtnValider_Click;
        btnAnnuler.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        AcceptButton = btnValider;
        CancelButton = btnAnnuler;

        flowBoutons.Controls.Add(btnValider);
        flowBoutons.Controls.Add(btnAnnuler);

        layout.Controls.Add(flowBoutons, 0, 4);
        layout.SetColumnSpan(flowBoutons, 2);

        Controls.Add(layout);
    }

    private void BtnValider_Click(object? sender, EventArgs e)
    {
        string login = _txtLogin.Text.Trim();
        string mdp = _txtMdp.Text;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(mdp))
        {
            AfficherErreur("Veuillez saisir votre login et votre mot de passe.");
            return;
        }

        using var db = new PharmacieContext();
        var candidat = db.Pharmaciens.AsEnumerable().FirstOrDefault(p => p.Authentifier(login, mdp));

        if (candidat == null)
        {
            AfficherErreur("Identifiants incorrects.");
            return;
        }

        UtilisateurConnecte = candidat;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void AfficherErreur(string message)
    {
        _lblErreur.Text = message;
        _lblErreur.Visible = true;
    }
}