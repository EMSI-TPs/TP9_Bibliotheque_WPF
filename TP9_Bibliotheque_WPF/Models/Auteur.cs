namespace TP9_Bibliotheque_WPF.Models;

public class Auteur
{
    public int ID { get; set; }
    public string Nom { get; set; } = string.Empty;

    public override string ToString() => Nom;
}
