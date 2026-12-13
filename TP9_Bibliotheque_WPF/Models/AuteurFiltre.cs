namespace TP9_Bibliotheque_WPF.Models;

public class AuteurFiltre
{
    public int? ID { get; set; }
    public string Nom { get; set; } = "Tous les auteurs";
    public int NombreLivres { get; set; }
    public string Libelle => $"{Nom} ({NombreLivres} livre(s))";
}
