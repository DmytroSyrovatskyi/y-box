namespace y_box.Domain.Entities;

public class Cooling: IProductComponent
{
public int Id {get; set;}
public int IdProduct {get; set;}
public string Cooling_Type {get; set;}
public string Socket_AMD {get; set;}
public string Socket_Intel {get; set;}
public string TDP_Rating {get; set;}
public string MTBF {get; set;}
public string Radiator_Material {get; set;}
public string Radiator_Size_mm {get; set;}
public string Heatpipes_Count {get; set;}
public string Pump_Connector {get; set;}
public string Fan_Count {get; set;}
public string Fan_Size {get; set;}
public string Rotation_Speed {get; set;}
public string Noise_Level_Max {get; set;}
public string Backlight {get; set;}
public string Dimensions_mm {get; set;}
public string Weight_g {get; set;}
public string Warranty {get; set;}
}