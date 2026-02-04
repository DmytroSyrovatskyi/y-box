using SQLite;

namespace y_box.Domain.Entities
{
    public class VideoCard : IProductComponent
    {
        public int Id { get; set; }
        public int IdProduct { get; set; }
        public string model { get; set; }
        public string series { get; set; }
        public string base_clock { get; set; }
        public string boost_clock { get; set; }
        public string memory_config { get; set; }
        public string memory_interface  { get; set; }
        public string memory_type { get; set; }
        public string multi_monitor { get; set; }
        public string max_temperature { get; set; }
    }
} 
