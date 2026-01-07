using SQLite;
namespace PetTrackingApp.Models
{
    public class Note
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Title { get; set; } 
        public string Description { get; set; }
        public DateTime Date { get; set; } 
    }
}