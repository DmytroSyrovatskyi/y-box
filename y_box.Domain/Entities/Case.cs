using SQLite;

namespace y_box.Domain.Entities;

public class Case : IProductComponent
{
    public int Id { get; set; }
    public int IdProduct { get; set; }
    public string CaseType { get; set; }
    public string SidePanel { get; set; }
    public string Illumination { get; set; }
    public string MotherboardStandards { get; set; }
    public string PsuStandard { get; set; }
    public string InternalDriveBays { get; set; }
    public string ExpansionSlots { get; set; }
    public string MaxGpuLength { get; set; }
    public string MaxCpuCoolerHeight { get; set; }
    public string MaxFans { get; set; }
    public string InstalledFans { get; set; }
    public string InstalledFansDetails { get; set; }
    public string Controls { get; set; }
    public string Connectors { get; set; }
    public string Material { get; set; }
    public string Color { get; set; }
    public string Dimensions { get; set; }
    public double Weight { get; set; }
}