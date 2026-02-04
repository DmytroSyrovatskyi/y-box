using SQLite;

namespace y_box.Domain.Entities
{
    public class Disk : IProductComponent
    {
        public int Id { get; set; }
        public int IdProduct { get; set; }
        public string? type { get; set; }
        public string? capacity_gb { get; set; }
        public string? form_factor { get; set; } // M.2
        public string? disk_interface { get; set; } // PCIe NVMe 4.0 x4
        public string? cache_mb { get; set; }
        public string? rotation_speed { get; set; } // Для SSD буде "N/A"
        public string? read_speed_max { get; set; } // 6000 MB/s
        public string? write_speed_max { get; set; } // Додано: 4500 MB/s
        public string? random_read_iops { get; set; } // Додано: 950,000
        public string? random_write_iops { get; set; } // Додано: 950,000
        public string? mtbf { get; set; } // 1,500,000 godz
        public string? tbw { get; set; } // 320 TB
        public string? has_radiator { get; set; } // Nie
        public string? additional_info { get; set; } // SMART, TRIM, etc.
        public string? color { get; set; }
        public string? dimensions { get; set; } // 2.15 x 22 x 80 mm
    }
} 


