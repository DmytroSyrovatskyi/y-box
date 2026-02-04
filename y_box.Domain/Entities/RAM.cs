namespace y_box.Domain.Entities;

public class RAM : IProductComponent
{
    public int Id { get; set; }
    public int IdProduct { get; set; }
    public string series {get; set; }
    public string memory_type {get; set; }
    public string total_capacity {get; set; }
    public string module_capacity {get; set; }
    public string modules_count {get; set; }
    public string clock_speed {get; set; }
    public string transfer_rate {get; set; }
    public string cas_latency {get; set; }
    public string oc_profiles {get; set; }
    public string cooling {get; set; }
    public string ecc_support {get; set; }
    public string rgb {get; set; }
    public string color {get; set; }
}