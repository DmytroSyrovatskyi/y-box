namespace y_box.Application.Products.DTOs;

public class CaseDto
{
    public string case_type { get; set; } // Middle Tower
    public string side_panel { get; set; } // Szkło hartowane
    public string illumination { get; set; } // Podświetlane wentylatory
    public string motherboard_standards { get; set; } // ATX, m-ATX, Mini-ITX
    public string psu_standard { get; set; } // ATX
    public string internal_drive_bays { get; set; } // 2x2.5", 2x3.5"
    public string expansion_slots { get; set; } // 7 + 2 vertical
    public string max_gpu_length_mm { get; set; } // 370
    public string max_cpu_cooler_height_mm { get; set; } // 165
    public string max_fans_count { get; set; } // 9
    public string installed_fans_count { get; set; } // 4
    public string installed_fans_details { get; set; } // 3x120mm front, 1x120mm back
    public string controls { get; set; } // LED Controller, Power, Reset
    public string connectors { get; set; } // USB-C, USB 3.2, etc.
    public string material { get; set; } // Stal, Szkło
    public string color { get; set; } // Czarny
    public string dimensions_mm { get; set; } // 490x216x477
    public double weight_kg { get; set; } // 10.1
}