using SQLite;

namespace y_box.Domain.Entities
{
    public class Cart
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int IdUser{ get; set; }
        public string JsonProduct { get; set; }
    }
} 
