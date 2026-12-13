using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using TP9_Bibliotheque_WPF.Models;

namespace TP9_Bibliotheque_WPF;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<Auteur> auteurs = new();
    private readonly ObservableCollection<Livre> livres = new();
    private int prochainAuteurId = 1;
    private int prochainLivreId = 1;
    private bool chargement = false;

    private sealed class LivreAffichage
    {
        public int ID { get; set; }
        public string Titre { get; set; } = "";
        public string NomAuteur { get; set; } = "";
        public int NbPages { get; set; }
        public DateTime DatePublication { get; set; }
        public decimal Prix { get; set; }
    }

    private sealed class AuteurAffichage
    {
        public int ID { get; set; }
        public string Nom { get; set; } = "";
        public int NombreLivres { get; set; }
    }

    public MainWindow()
    {
        InitializeComponent();
        InitialiserDonnees();
        ActualiserTout();
    }

    private void InitialiserDonnees()
    {
        auteurs.Add(new Auteur { ID = prochainAuteurId++, Nom = "Victor Hugo" });
        auteurs.Add(new Auteur { ID = prochainAuteurId++, Nom = "Molière" });
        auteurs.Add(new Auteur { ID = prochainAuteurId++, Nom = "Albert Camus" });
        auteurs.Add(new Auteur { ID = prochainAuteurId++, Nom = "Leïla Slimani" });

        livres.Add(new Livre { ID = prochainLivreId++, Titre = "Les Misérables", IDAuteur = 1, NbPages = 1488, DatePublication = new DateTime(1862, 4, 3), Prix = 120 });
        livres.Add(new Livre { ID = prochainLivreId++, Titre = "Notre-Dame de Paris", IDAuteur = 1, NbPages = 940, DatePublication = new DateTime(1831, 3, 16), Prix = 95 });
        livres.Add(new Livre { ID = prochainLivreId++, Titre = "L'Avare", IDAuteur = 2, NbPages = 160, DatePublication = new DateTime(1668, 9, 9), Prix = 45 });
        livres.Add(new Livre { ID = prochainLivreId++, Titre = "L'Étranger", IDAuteur = 3, NbPages = 186, DatePublication = new DateTime(1942, 5, 19), Prix = 60 });
        livres.Add(new Livre { ID = prochainLivreId++, Titre = "Chanson douce", IDAuteur = 4, NbPages = 240, DatePublication = new DateTime(2016, 8, 18), Prix = 85 });
    }

    private string NomAuteur(int id) => auteurs.FirstOrDefault(a => a.ID == id)?.Nom ?? "Auteur inconnu";

    private List<LivreAffichage> ConstruireLivresAffichage(IEnumerable<Livre> source) =>
        source.Select(l => new LivreAffichage
        {
            ID = l.ID, Titre = l.Titre, NomAuteur = NomAuteur(l.IDAuteur),
            NbPages = l.NbPages, DatePublication = l.DatePublication, Prix = l.Prix
        }).ToList();

    private void ActualiserTout()
    {
        chargement = true;
        dgLivres.ItemsSource = ConstruireLivresAffichage(livres);
        dgLivresCrud.ItemsSource = ConstruireLivresAffichage(livres);
        dgAuteurs.ItemsSource = auteurs.Select(a => new AuteurAffichage
        {
            ID = a.ID, Nom = a.Nom, NombreLivres = livres.Count(l => l.IDAuteur == a.ID)
        }).ToList();

        var selection = cbFiltreAuteur.SelectedItem as AuteurFiltre;
        var filtres = new List<AuteurFiltre> { new() { ID = null, Nom = "Tous les auteurs", NombreLivres = livres.Count } };
        filtres.AddRange(auteurs.Select(a => new AuteurFiltre
        {
            ID = a.ID, Nom = a.Nom, NombreLivres = livres.Count(l => l.IDAuteur == a.ID)
        }));
        cbFiltreAuteur.ItemsSource = filtres;
        cbFiltreAuteur.SelectedItem = filtres.FirstOrDefault(x => x.ID == selection?.ID) ?? filtres[0];
        cbLivreAuteur.ItemsSource = auteurs.ToList();
        if (cbLivreAuteur.SelectedItem == null && auteurs.Count > 0) cbLivreAuteur.SelectedIndex = 0;
        chargement = false;
        AppliquerFiltres();
        lblTotalLivres.Text = $"Nombre total de livres : {livres.Count}";
        decimal moyenne = livres.Count == 0 ? 0 : livres.Average(l => l.Prix);
        lblMoyennePrix.Text = $"Moyenne des prix : {moyenne:N2} DH";
    }

    private void AppliquerFiltres(DateTime? debut = null, DateTime? fin = null)
    {
        IEnumerable<Livre> resultat = livres;
        string titre = txtFiltreTitre.Text.Trim();
        if (!string.IsNullOrWhiteSpace(titre))
            resultat = resultat.Where(l => l.Titre.Contains(titre, StringComparison.CurrentCultureIgnoreCase));
        if (cbFiltreAuteur.SelectedItem is AuteurFiltre auteur && auteur.ID.HasValue)
            resultat = resultat.Where(l => l.IDAuteur == auteur.ID.Value);
        if (debut.HasValue) resultat = resultat.Where(l => l.DatePublication.Date >= debut.Value.Date);
        if (fin.HasValue) resultat = resultat.Where(l => l.DatePublication.Date <= fin.Value.Date);
        dgLivres.ItemsSource = ConstruireLivresAffichage(resultat);
    }

    private void txtFiltreTitre_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!chargement) AppliquerFiltres();
    }

    private void cbFiltreAuteur_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!chargement && IsInitialized) AppliquerFiltres();
    }

    private void btnFiltrerDates_Click(object sender, RoutedEventArgs e)
    {
        if (dpDateDebut.SelectedDate.HasValue && dpDateFin.SelectedDate.HasValue &&
            dpDateDebut.SelectedDate.Value.Date > dpDateFin.SelectedDate.Value.Date)
        {
            MessageBox.Show("La date de début doit être antérieure ou égale à la date de fin.", "Dates invalides",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        AppliquerFiltres(dpDateDebut.SelectedDate, dpDateFin.SelectedDate);
    }

    private void btnReinitialiser_Click(object sender, RoutedEventArgs e)
    {
        txtFiltreTitre.Clear();
        dpDateDebut.SelectedDate = null;
        dpDateFin.SelectedDate = null;
        cbFiltreAuteur.SelectedIndex = 0;
        AppliquerFiltres();
    }

    private void Trier(bool ascendant)
    {
        IEnumerable<Livre> resultat = livres;
        string critere = (cbTri.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Titre";
        resultat = critere switch
        {
            "Nombre de pages" => ascendant ? resultat.OrderBy(l => l.NbPages) : resultat.OrderByDescending(l => l.NbPages),
            "Prix" => ascendant ? resultat.OrderBy(l => l.Prix) : resultat.OrderByDescending(l => l.Prix),
            _ => ascendant ? resultat.OrderBy(l => l.Titre) : resultat.OrderByDescending(l => l.Titre)
        };
        dgLivres.ItemsSource = ConstruireLivresAffichage(resultat);
    }

    private void btnTriAsc_Click(object sender, RoutedEventArgs e) => Trier(true);
    private void btnTriDesc_Click(object sender, RoutedEventArgs e) => Trier(false);
    private void btnNouveauLivre_Click(object sender, RoutedEventArgs e)
    {
        tabPrincipal.SelectedIndex = 2;
        btnViderLivre_Click(sender, e);
    }

    private void dgAuteurs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgAuteurs.SelectedItem is AuteurAffichage item)
        {
            txtAuteurNom.Text = item.Nom;
            txtAuteurNom.Tag = item.ID;
        }
    }

    private void btnAjouterAuteur_Click(object sender, RoutedEventArgs e)
    {
        string nom = txtAuteurNom.Text.Trim();
        if (nom.Length == 0) { Alerte("Saisissez le nom de l'auteur."); return; }
        if (auteurs.Any(a => a.Nom.Equals(nom, StringComparison.CurrentCultureIgnoreCase)))
        { Alerte("Cet auteur existe déjà."); return; }
        auteurs.Add(new Auteur { ID = prochainAuteurId++, Nom = nom });
        txtAuteurNom.Clear(); txtAuteurNom.Tag = null; ActualiserTout();
    }

    private void btnModifierAuteur_Click(object sender, RoutedEventArgs e)
    {
        if (txtAuteurNom.Tag is not int id) { Alerte("Sélectionnez un auteur à modifier."); return; }
        string nom = txtAuteurNom.Text.Trim();
        if (nom.Length == 0) { Alerte("Le nom ne peut pas être vide."); return; }
        if (auteurs.Any(a => a.ID != id && a.Nom.Equals(nom, StringComparison.CurrentCultureIgnoreCase)))
        { Alerte("Un autre auteur porte déjà ce nom."); return; }
        Auteur? auteur = auteurs.FirstOrDefault(a => a.ID == id);
        if (auteur != null) auteur.Nom = nom;
        ActualiserTout();
    }

    private void btnSupprimerAuteur_Click(object sender, RoutedEventArgs e)
    {
        if (txtAuteurNom.Tag is not int id) { Alerte("Sélectionnez un auteur à supprimer."); return; }
        if (livres.Any(l => l.IDAuteur == id))
        { Alerte("Impossible de supprimer cet auteur : il possède encore des livres. Supprimez ou réaffectez d'abord ses livres."); return; }
        Auteur? auteur = auteurs.FirstOrDefault(a => a.ID == id);
        if (auteur != null) auteurs.Remove(auteur);
        btnViderAuteur_Click(sender, e); ActualiserTout();
    }

    private void btnViderAuteur_Click(object sender, RoutedEventArgs e)
    {
        txtAuteurNom.Clear(); txtAuteurNom.Tag = null; dgAuteurs.SelectedItem = null;
    }

    private void dgLivresCrud_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgLivresCrud.SelectedItem is LivreAffichage item)
        {
            Livre? livre = livres.FirstOrDefault(l => l.ID == item.ID);
            if (livre == null) return;
            txtLivreTitre.Text = livre.Titre;
            cbLivreAuteur.SelectedItem = auteurs.FirstOrDefault(a => a.ID == livre.IDAuteur);
            txtLivrePages.Text = livre.NbPages.ToString();
            dpLivreDate.SelectedDate = livre.DatePublication;
            txtLivrePrix.Text = livre.Prix.ToString(CultureInfo.InvariantCulture);
            txtLivreTitre.Tag = livre.ID;
        }
    }

    private bool LireLivreForm(out string titre, out int auteurId, out int pages, out DateTime date, out decimal prix)
    {
        titre = txtLivreTitre.Text.Trim(); auteurId = 0; pages = 0; date = default; prix = 0;
        if (titre.Length == 0) { Alerte("Saisissez le titre du livre."); return false; }
        if (cbLivreAuteur.SelectedItem is not Auteur auteur) { Alerte("Sélectionnez un auteur."); return false; }
        auteurId = auteur.ID;
        if (!int.TryParse(txtLivrePages.Text, out pages) || pages <= 0) { Alerte("Le nombre de pages doit être un entier positif."); return false; }
        if (dpLivreDate.SelectedDate is not DateTime d) { Alerte("Sélectionnez la date de publication."); return false; }
        date = d;
        if (!decimal.TryParse(txtLivrePrix.Text.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out prix) || prix < 0)
        { Alerte("Saisissez un prix valide et positif."); return false; }
        return true;
    }

    private void btnAjouterLivre_Click(object sender, RoutedEventArgs e)
    {
        if (!LireLivreForm(out string titre, out int auteurId, out int pages, out DateTime date, out decimal prix)) return;
        livres.Add(new Livre { ID = prochainLivreId++, Titre = titre, IDAuteur = auteurId, NbPages = pages, DatePublication = date, Prix = prix });
        btnViderLivre_Click(sender, e); ActualiserTout();
    }

    private void btnModifierLivre_Click(object sender, RoutedEventArgs e)
    {
        if (txtLivreTitre.Tag is not int id) { Alerte("Sélectionnez un livre à modifier dans le tableau."); return; }
        if (!LireLivreForm(out string titre, out int auteurId, out int pages, out DateTime date, out decimal prix)) return;
        Livre? livre = livres.FirstOrDefault(l => l.ID == id);
        if (livre == null) return;
        livre.Titre = titre; livre.IDAuteur = auteurId; livre.NbPages = pages; livre.DatePublication = date; livre.Prix = prix;
        ActualiserTout();
    }

    private void btnSupprimerLivre_Click(object sender, RoutedEventArgs e)
    {
        if (txtLivreTitre.Tag is not int id) { Alerte("Sélectionnez un livre à supprimer dans le tableau."); return; }
        if (MessageBox.Show("Voulez-vous vraiment supprimer ce livre ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        Livre? livre = livres.FirstOrDefault(l => l.ID == id);
        if (livre != null) livres.Remove(livre);
        btnViderLivre_Click(sender, e); ActualiserTout();
    }

    private void btnViderLivre_Click(object sender, RoutedEventArgs e)
    {
        txtLivreTitre.Clear(); txtLivreTitre.Tag = null; cbLivreAuteur.SelectedIndex = auteurs.Count > 0 ? 0 : -1;
        txtLivrePages.Clear(); dpLivreDate.SelectedDate = null; txtLivrePrix.Clear(); dgLivresCrud.SelectedItem = null;
    }

    private void dgLivres_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

    private static void Alerte(string message) =>
        MessageBox.Show(message, "Gestion de bibliothèque", MessageBoxButton.OK, MessageBoxImage.Information);
}
