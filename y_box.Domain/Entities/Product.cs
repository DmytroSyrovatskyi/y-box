using SQLite;

namespace y_box.Domain.Entities
{
    public class Product
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        
        [MaxLength(100)]
        public string Title { get; set; }

        public string ImgPath { get; set; }
        
        public int Price { get; set; }
        public int Quantity { get; set; }
        public string Description { get; set; }
        
    }
} 
