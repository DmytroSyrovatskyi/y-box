namespace y_box.Domain.Entities;

public class Motherboard : IProductComponent
{
public int Id { get; set; }
public int IdProduct { get; set; }
public string Model { get; set; }
public string Form_Factor { get; set; }
public string Socket { get; set; }
public string Chipset { get; set; }
public string CPU_Support { get; set; }
public string Gaming_Oriented { get; set; }
public string Backlight { get; set; }
public string Type { get; set; }
public string Memory_Slots { get; set; }
public string Max_Capacity { get; set; }
public string Standard_Frequencies { get; set; }
public string OC_Frequencies { get; set; }
public string M2_Slots { get; set; }
public string SATA3 { get; set; }
public string PCIe_x16 { get; set; }
public string PCIe_x1 { get; set; }
public string RAID_Support { get; set; }
public string Multi_GPU { get; set; }
public string Audio { get; set; }
public string LAN { get; set; }
public string Wireless { get; set; }
public string External { get; set; }
public string Internal { get; set; }
}