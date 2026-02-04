using SQLite;

namespace y_box.Domain.Entities;

public class Charger : IProductComponent
{
    public int Id {get; set; }
    public int IdProduct {get; set; }
    public string Standard {get; set; }
    public string Power {get; set; }
    public string Efficiency {get; set; }
    public string PFC {get; set; }
    public string Cabling {get; set; }
    public string Protection {get; set; }
    public string Main {get; set; }
    public string CPU {get; set; }
    public string PCI_E {get; set; }
    public string SATA {get; set; }
    public string Molex_FDD {get; set; }
}