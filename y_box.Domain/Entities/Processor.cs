using SQLite;

namespace y_box.Domain.Entities
{
    public class Processor : IProductComponent
    {
        public int Id { get; set; }
        public int IdProduct { get; set; }
        
        public string company { get; set; }
        public string model_processora { get; set; }
        public string series { get; set; }
        public string socket { get; set; }
        public string cores { get; set; }
        public string threads { get; set; }
        public string frequency { get; set; }
        public string max_turbo_frequency { get; set; }
        public string memory_types { get; set; }
        public string max_memory_size { get; set; }
        public string power { get; set; }
    }
} 
