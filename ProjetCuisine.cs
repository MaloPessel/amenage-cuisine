// Importation du namespace nécessaire à la sérialisation JSON
using System.Text.Json;

namespace ProjetCuisine
{
    public partial class ProjetCuisine : Form
    {
        // Panneau principal représentant la cuisine
        private Panel panelCuisine;

        // Variables pour la gestion du drag-and-drop
        private bool isDragging;
        private Point mouseDownLocation;

        // Variables pour le déplacement des meubles
        private Control meubleEnCours = null;
        private Point positionInitiale;
        private bool enDeplacement = false;

        // Dictionnaire contenant les meubles disponibles
        private Dictionary<string, MeubleInfo> meublesDisponibles = new();

        // Constante d’échelle entre les mètres et les pixels
        private const int EchellePixelParMetre = 50;

        // Menu contextuel (clic droit) et contrôle ciblé
        private ContextMenuStrip menuContextuel;
        private Control meubleClicDroit;

        public ProjetCuisine()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;

            // Formulaire pour entrer les dimensions de la cuisine
            DimensionForm dimForm = new DimensionForm();
            if (dimForm.ShowDialog() == DialogResult.OK)
            {
                int largeur = dimForm.CuisineLargeur;
                int hauteur = dimForm.CuisineHauteur;

                // Initialisation de la cuisine avec les dimensions saisies
                InitialiserCuisine(largeur, hauteur);
            }
            else
            {
                this.Close(); // Ferme l'application si annulé
            }
        }

        // Méthode qui instancie l'interface principale de la cuisine
        private void InitialiserCuisine(int largeur, int hauteur)
        {
            // Création du panneau principal de la cuisine avec grille
            panelCuisine = new PanelCuisineAvecGrille();
            panelCuisine.Location = new Point(200, 20);
            panelCuisine.Size = new Size(largeur * EchellePixelParMetre, hauteur * EchellePixelParMetre);
            panelCuisine.BackColor = Color.LightGray;
            panelCuisine.BorderStyle = BorderStyle.FixedSingle;
            panelCuisine.AllowDrop = true;
            panelCuisine.DragEnter += PanelCuisine_DragEnter;
            panelCuisine.DragDrop += PanelCuisine_DragDrop;
            this.Controls.Add(panelCuisine);

            // Panneau latéral gauche contenant les boutons des meubles
            Panel panelGauche = new Panel();
            panelGauche.Location = new Point(10, 20);
            panelGauche.Size = new Size(180, this.Height - 50);
            panelGauche.BackColor = Color.WhiteSmoke;
            panelGauche.AutoScroll = true;
            panelGauche.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            this.Controls.Add(panelGauche);

            AjouterMeublesDansPanel(panelGauche); // Ajout des meubles

            // Boutons Sauvegarder / Charger
            int buttonWidth = 100;
            int buttonHeight = 30;
            int margin = 10;

            Button btnSave = new Button();
            btnSave.Text = "Sauvegarder";
            btnSave.Size = new Size(buttonWidth, buttonHeight);
            btnSave.Location = new Point(this.ClientSize.Width - 2 * buttonWidth - 2 * margin, margin);
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Click += (s, e) => SauvegarderCuisine("cuisine.json");
            this.Controls.Add(btnSave);

            Button btnLoad = new Button();
            btnLoad.Text = "Charger";
            btnLoad.Size = new Size(buttonWidth, buttonHeight);
            btnLoad.Location = new Point(this.ClientSize.Width - buttonWidth - margin, margin);
            btnLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoad.Click += (s, e) => ChargerCuisine("cuisine.json");
            this.Controls.Add(btnLoad);

            // Menu contextuel pour les meubles
            menuContextuel = new ContextMenuStrip();
            menuContextuel.Items.Add("Redimensionner", null, Redimensionner_Click);
            menuContextuel.Items.Add("Faire pivoter", null, Rotation_Click);
            menuContextuel.Items.Add("Supprimer", null, Supprimer_Click);
        }

        // Génère dynamiquement les boutons des meubles dans le panneau latéral
        private void AjouterMeublesDansPanel(Panel panelGauche)
        {
            List<MeubleInfo> listeMeubles = new List<MeubleInfo>
            {
                new MeubleInfo("Réfrigérateur", "Électroménager", new Size(60, 100), Color.LightBlue),
                new MeubleInfo("Four", "Électroménager", new Size(60, 60), Color.Orange),
                new MeubleInfo("Meuble bas", "Rangement", new Size(80, 60), Color.BurlyWood),
                new MeubleInfo("Lave-vaisselle", "Électroménager", new Size(60, 60), Color.LightSteelBlue),
                new MeubleInfo("Évier", "Rangement", new Size(80, 60), Color.LightGreen)
            };

            int y = 10;
            string lastCategorie = "";

            // Regroupe les meubles par catégorie avec un label
            foreach (var meuble in listeMeubles)
            {
                meublesDisponibles[meuble.Nom] = meuble;

                if (meuble.Categorie != lastCategorie)
                {
                    Label lblCategorie = new Label();
                    lblCategorie.Text = meuble.Categorie;
                    lblCategorie.Font = new Font("Arial", 10, FontStyle.Bold);
                    lblCategorie.Location = new Point(10, y);
                    lblCategorie.AutoSize = true;
                    panelGauche.Controls.Add(lblCategorie);
                    y += 20;
                    lastCategorie = meuble.Categorie;
                }

                // Création du bouton meuble
                Button btnMeuble = new Button();
                btnMeuble.Text = meuble.Nom;
                btnMeuble.Tag = meuble.Nom;
                btnMeuble.Size = new Size(150, 30);
                btnMeuble.Location = new Point(10, y);
                btnMeuble.Click += BtnMeuble_Click;
                btnMeuble.MouseDown += BtnMeuble_MouseDown;
                btnMeuble.MouseMove += BtnMeuble_MouseMove;
                panelGauche.Controls.Add(btnMeuble);
                y += 35;
            }
        }

        // Détection du clic gauche sur un bouton meuble
        private void BtnMeuble_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
                mouseDownLocation = e.Location;
            }
        }

        // Lorsqu'on clique sur un bouton meuble, on l’ajoute automatiquement au centre du plan
        private void BtnMeuble_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string nomMeuble = btn.Tag.ToString();

            if (meublesDisponibles.TryGetValue(nomMeuble, out MeubleInfo info))
            {
                Button meuble = new Button();
                meuble.TextAlign = ContentAlignment.MiddleCenter;

                // Affiche les dimensions en cm dans le texte du bouton
                int largeurCm = Unites.PixelsToCm(info.Taille.Width);
                int hauteurCm = Unites.PixelsToCm(info.Taille.Height);
                meuble.Text = $"{nomMeuble}\n({largeurCm}x{hauteurCm} cm)";
                meuble.Size = info.Taille;
                meuble.BackColor = info.Couleur;
                meuble.Tag = info.Couleur;

                // Placement automatique au centre du panneau
                meuble.Location = new Point(
                    (panelCuisine.Width - meuble.Width) / 2,
                    (panelCuisine.Height - meuble.Height) / 2
                );

                // Surligne en rouge si la position est invalide
                if (!EstPositionValide(meuble))
                    meuble.BackColor = Color.Red;

                // Ajout du meuble à la cuisine
                panelCuisine.Controls.Add(meuble);

                // Abonnement aux événements de manipulation
                meuble.MouseDown += Meuble_MouseDown;
                meuble.MouseMove += Meuble_MouseMove;
                meuble.MouseUp += Meuble_MouseUp;
            }
        }

        // Détection du début du drag and drop depuis le panneau latéral
        private void BtnMeuble_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (!isDragging &&
                    (Math.Abs(e.X - mouseDownLocation.X) > SystemInformation.DragSize.Width / 2 ||
                     Math.Abs(e.Y - mouseDownLocation.Y) > SystemInformation.DragSize.Height / 2))
                {
                    isDragging = true;
                    Button btn = sender as Button;
                    if (btn != null)
                    {
                        // Déclenche le drag & drop
                        DoDragDrop(btn.Tag.ToString(), DragDropEffects.Copy);
                    }
                }
            }
        }

        // Indique qu’on accepte le drop (si c’est une chaîne)
        private void PanelCuisine_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.StringFormat))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        // Gestion du drop sur le panneau de cuisine
        private void PanelCuisine_DragDrop(object sender, DragEventArgs e)
        {
            string nomMeuble = e.Data.GetData(DataFormats.StringFormat).ToString();
            Point dropPosition = panelCuisine.PointToClient(new Point(e.X, e.Y));

            if (meublesDisponibles.TryGetValue(nomMeuble, out MeubleInfo info))
            {
                Button meuble = new Button();
                meuble.TextAlign = ContentAlignment.MiddleCenter;

                int largeurCm = Unites.PixelsToCm(info.Taille.Width);
                int hauteurCm = Unites.PixelsToCm(info.Taille.Height);
                meuble.Text = $"{nomMeuble}\n({largeurCm}x{hauteurCm} cm)";
                meuble.Size = info.Taille;
                meuble.BackColor = info.Couleur;
                meuble.Location = dropPosition;
                meuble.Tag = info.Couleur;

                if (!EstPositionValide(meuble))
                    meuble.BackColor = Color.Red;

                panelCuisine.Controls.Add(meuble);
                meuble.MouseDown += Meuble_MouseDown;
                meuble.MouseMove += Meuble_MouseMove;
                meuble.MouseUp += Meuble_MouseUp;
            }
        }

        // Quand on commence à déplacer ou clic droit un meuble
        private void Meuble_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                meubleEnCours = sender as Control;
                positionInitiale = meubleEnCours.Location;
                enDeplacement = true;
                meubleEnCours.BringToFront();
            }
            else if (e.Button == MouseButtons.Right)
            {
                meubleClicDroit = sender as Control;
                menuContextuel.Show(Cursor.Position); // Affiche le menu contextuel
            }
        }

        // Déplacement du meuble à la souris
        private void Meuble_MouseMove(object sender, MouseEventArgs e)
        {
            if (enDeplacement && meubleEnCours != null && e.Button == MouseButtons.Left)
            {
                Point nouvellePosition = meubleEnCours.Location;
                nouvellePosition.Offset(e.X, e.Y);
                meubleEnCours.Location = nouvellePosition;

                if (EstPositionValide(meubleEnCours))
                {
                    // Restaure la couleur si la position est valide
                    if (meubleEnCours.Tag is Color couleur)
                        meubleEnCours.BackColor = couleur;
                }
                else
                {
                    // Rouge = collision ou hors zone
                    meubleEnCours.BackColor = Color.Red;
                }
            }
        }

        // Fin du déplacement : annule ou aligne sur la grille
        private void Meuble_MouseUp(object sender, MouseEventArgs e)
        {
            if (meubleEnCours != null)
            {
                if (!EstPositionValide(meubleEnCours))
                {
                    meubleEnCours.Location = positionInitiale;
                    if (!EstPositionValide(meubleEnCours))
                        meubleEnCours.BackColor = Color.Red;
                    else
                        meubleEnCours.BackColor = Color.LightBlue;
                }
                else
                {
                    AlignerSurGrille(meubleEnCours);
                }

                meubleEnCours = null;
                enDeplacement = false;
            }
        }

        // Vérifie si un meuble est dans les limites et non superposé
        private bool EstPositionValide(Control nouveauMeuble)
        {
            int tolerance = 5; // autorise un petit dépassement

            if (nouveauMeuble.Right > panelCuisine.Width + tolerance ||
                nouveauMeuble.Bottom > panelCuisine.Height + tolerance ||
                nouveauMeuble.Left < -tolerance ||
                nouveauMeuble.Top < -tolerance)
            {
                return false;
            }

            foreach (Control ctrl in panelCuisine.Controls)
            {
                if (ctrl != nouveauMeuble && ctrl.Bounds.IntersectsWith(nouveauMeuble.Bounds))
                {
                    return false;
                }
            }

            return true;
        }


        // Aligne un meuble sur la grille pour un rendu propre
        private void AlignerSurGrille(Control meuble, int tailleGrille = 20)
        {
            Point p = meuble.Location;
            p.X = (p.X / tailleGrille) * tailleGrille;
            p.Y = (p.Y / tailleGrille) * tailleGrille;
            meuble.Location = p;
        }

        // Sauvegarde la disposition actuelle de la cuisine au format JSON
        private void SauvegarderCuisine(string cheminFichier)
        {
            List<MeubleSauvegarde> meubles = new List<MeubleSauvegarde>();

            foreach (Control ctrl in panelCuisine.Controls)
            {
                if (ctrl is Button)
                {
                    meubles.Add(new MeubleSauvegarde
                    {
                        Nom = ctrl.Text,
                        X = ctrl.Location.X,
                        Y = ctrl.Location.Y,
                        Largeur = ctrl.Width,
                        Hauteur = ctrl.Height,
                        CouleurHex = ColorTranslator.ToHtml(ctrl.BackColor),
                        Orientation = ctrl.Width > ctrl.Height ? 0 : 90
                    });
                }
            }

            string json = JsonSerializer.Serialize(meubles, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(cheminFichier, json);
            MessageBox.Show("Cuisine sauvegardée !");
        }

        // Charge une configuration JSON enregistrée
        private void ChargerCuisine(string cheminFichier)
        {
            if (!File.Exists(cheminFichier))
            {
                MessageBox.Show("Fichier introuvable.");
                return;
            }

            string json = File.ReadAllText(cheminFichier);
            List<MeubleSauvegarde> meubles = JsonSerializer.Deserialize<List<MeubleSauvegarde>>(json);

            panelCuisine.Controls.Clear();

            foreach (var m in meubles)
            {
                Button meuble = new Button();
                meuble.Text = m.Nom;
                meuble.Size = new Size(m.Largeur, m.Hauteur);
                meuble.Location = new Point(m.X, m.Y);
                meuble.BackColor = ColorTranslator.FromHtml(m.CouleurHex);
                meuble.Tag = meuble.BackColor;

                // Applique l’orientation si pivoté
                if (m.Orientation == 90)
                    meuble.Size = new Size(m.Hauteur, m.Largeur);

                meuble.MouseDown += Meuble_MouseDown;
                meuble.MouseMove += Meuble_MouseMove;
                meuble.MouseUp += Meuble_MouseUp;

                panelCuisine.Controls.Add(meuble);
            }

            MessageBox.Show("Cuisine chargée !");
        }

        // Redimensionne un meuble via un formulaire
        private void Redimensionner_Click(object sender, EventArgs e)
        {
            if (meubleClicDroit != null)
            {
                ResizeForm resizeForm = new ResizeForm(meubleClicDroit.Width, meubleClicDroit.Height);
                if (resizeForm.ShowDialog() == DialogResult.OK)
                {
                    Size ancienneTaille = meubleClicDroit.Size;
                    meubleClicDroit.Size = new Size(resizeForm.NouvelleLargeur, resizeForm.NouvelleHauteur);

                    if (!EstPositionValide(meubleClicDroit))
                    {
                        meubleClicDroit.Size = ancienneTaille;
                        MessageBox.Show("Redimensionnement invalide : collision ou hors limites.");
                    }
                    else
                    {
                        AlignerSurGrille(meubleClicDroit);
                    }
                }
            }
        }

        // Fait pivoter un meuble de 90°
        private void Rotation_Click(object sender, EventArgs e)
        {
            if (meubleClicDroit != null)
            {
                int nouvelleLargeur = meubleClicDroit.Height;
                int nouvelleHauteur = meubleClicDroit.Width;
                Size ancienneTaille = meubleClicDroit.Size;

                meubleClicDroit.Size = new Size(nouvelleLargeur, nouvelleHauteur);

                if (!EstPositionValide(meubleClicDroit))
                {
                    meubleClicDroit.Size = ancienneTaille;
                    MessageBox.Show("Rotation impossible : collision ou hors limite.");
                }
                else
                {
                    AlignerSurGrille(meubleClicDroit);
                }
            }
        }

        // Supprime le meuble sélectionné (clic droit)
        private void Supprimer_Click(object sender, EventArgs e)
        {
            if (meubleClicDroit != null)
            {
                panelCuisine.Controls.Remove(meubleClicDroit);
                meubleClicDroit.Dispose();
                meubleClicDroit = null;
            }
        }
    }
}

// Panneau personnalisé qui dessine une grille pour mieux aligner les meubles
public class PanelCuisineAvecGrille : Panel
{
    // Taille d'une cellule de la grille en pixels
    public int TailleGrille { get; set; } = 20;

    public PanelCuisineAvecGrille()
    {
        // Améliore le rendu graphique (évite les scintillements)
        this.DoubleBuffered = true;
        this.ResizeRedraw = true;
    }

    // Redessine la grille à chaque rafraîchissement du panneau
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using (Pen pen = new Pen(Color.LightSlateGray, 1))
        {
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;

            // Lignes verticales
            for (int x = 0; x < this.Width; x += TailleGrille)
            {
                e.Graphics.DrawLine(pen, x, 0, x, this.Height);
            }

            // Lignes horizontales
            for (int y = 0; y < this.Height; y += TailleGrille)
            {
                e.Graphics.DrawLine(pen, 0, y, this.Width, y);
            }
        }
    }
}

// Informations d’un meuble disponible dans le panneau latéral
public class MeubleInfo
{
    public string Nom { get; set; }            // Nom du meuble
    public string Categorie { get; set; }      // Catégorie : Électroménager, Rangement, etc.
    public Size Taille { get; set; }           // Taille en pixels
    public Color Couleur { get; set; }         // Couleur d’affichage

    public MeubleInfo(string nom, string categorie, Size taille, Color couleur)
    {
        Nom = nom;
        Categorie = categorie;
        Taille = taille;
        Couleur = couleur;
    }
}

// Structure utilisée pour la sauvegarde/chargement d’un meuble en JSON
public class MeubleSauvegarde
{
    public string Nom { get; set; }         // Nom du meuble
    public int X { get; set; }              // Position X
    public int Y { get; set; }              // Position Y
    public int Largeur { get; set; }        // Largeur en pixels
    public int Hauteur { get; set; }        // Hauteur en pixels
    public string CouleurHex { get; set; }  // Couleur HTML (ex: #FFAABB)
    public int Orientation { get; set; }    // 0° ou 90° selon la rotation
}

// Fenêtre de dialogue pour redimensionner un meuble
public class ResizeForm : Form
{
    public int NouvelleLargeur { get; private set; }
    public int NouvelleHauteur { get; private set; }

    private NumericUpDown numericLargeur;
    private NumericUpDown numericHauteur;

    public ResizeForm(int largeurPixels, int hauteurPixels)
    {
        this.Text = "Redimensionner le meuble (en cm)";
        this.ClientSize = new Size(280, 150);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.StartPosition = FormStartPosition.CenterParent;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        // Conversion des pixels en centimètres
        int largeurCm = Unites.PixelsToCm(largeurPixels);
        int hauteurCm = Unites.PixelsToCm(hauteurPixels);

        // Label et champ pour la largeur
        Label lblLargeur = new Label() { Text = "Largeur (cm):", Location = new Point(10, 20), AutoSize = true };
        numericLargeur = new NumericUpDown()
        {
            Location = new Point(120, 18),
            Minimum = 10,
            Maximum = 500,
            Value = largeurCm,
            Width = 100
        };

        // Label et champ pour la hauteur
        Label lblHauteur = new Label() { Text = "Hauteur (cm):", Location = new Point(10, 60), AutoSize = true };
        numericHauteur = new NumericUpDown()
        {
            Location = new Point(120, 58),
            Minimum = 10,
            Maximum = 500,
            Value = hauteurCm,
            Width = 100
        };

        // Boutons de validation/annulation
        Button btnOK = new Button() { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(40, 100), Width = 80 };
        Button btnCancel = new Button() { Text = "Annuler", DialogResult = DialogResult.Cancel, Location = new Point(140, 100), Width = 80 };

        btnOK.Click += (s, e) =>
        {
            // Conversion des cm en pixels pour renvoyer les nouvelles dimensions
            NouvelleLargeur = Unites.CmToPixels((int)numericLargeur.Value);
            NouvelleHauteur = Unites.CmToPixels((int)numericHauteur.Value);
        };

        Controls.Add(lblLargeur);
        Controls.Add(numericLargeur);
        Controls.Add(lblHauteur);
        Controls.Add(numericHauteur);
        Controls.Add(btnOK);
        Controls.Add(btnCancel);

        AcceptButton = btnOK;
        CancelButton = btnCancel;
    }
}

// Classe utilitaire pour convertir entre cm et pixels
public static class Unites
{
    public const int PixelsParMetre = 50; // 50 pixels = 1 mètre

    // Convertit des centimètres en pixels
    public static int CmToPixels(int cm) => (int)(cm * PixelsParMetre / 100.0);

    // Convertit des pixels en centimètres
    public static int PixelsToCm(int px) => (int)(px * 100.0 / PixelsParMetre);
}


