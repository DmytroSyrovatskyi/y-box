using SQLite;

namespace y_box.Domain.Entities
{
    public class PC : IProductComponent
    {
        public int Id { get; set; }
        public int IdProduct { get; set; }
        public string processor { get; set; }
        public string processor_series { get; set; }
        public string cpu_cores { get; set; }
        public string cpu_threads { get; set; }
        public string frequency { get; set; }
        public string video_card { get; set; }
        public string multi_monitor { get; set; }
        public string memory_config { get; set; }
        public string ram { get; set; }
        public string ram_type { get; set; }
        public string ram_frequencies { get; set; }
        public string ram_capacity { get; set; }
        public string power_supply { get; set; }
        public string ssd { get; set; }
        public string hdd { get; set; }
        public string korpus { get; set; }
    }
} 
