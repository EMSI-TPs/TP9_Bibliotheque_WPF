namespace TP9_Bibliotheque_WPF.Models;

public class Livre
{
    public int ID { get; set; }
    public string Titre { get; set; } = string.Empty;
    public int IDAuteur { get; set; }
    public int NbPages { get; set; }
    public DateTime DatePublication { get; set; }
    public decimal Prix { get; set; }
}
