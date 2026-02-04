using SQLite;

namespace y_box.Domain.Entities
{
    public class FilterRequest
    {
        public List<string>? Processor { get; set; }
        public List<string>? RAM { get; set; }
        public List<string>? VD { get; set; }

        public List<string>? Company { get; set; }
        public List<string>? Type { get; set; }
        public List<string>? Socket { get; set; }


        public List<string>? Model { get; set; }        
        public List<string>? Series { get; set; }        
        public List<string>? MemorySize { get; set; } 
    }
}
