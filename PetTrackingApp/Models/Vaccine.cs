using SQLite;
namespace PetTrackingApp.Models
{
    public class Vaccine
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; } 
        public string Name { get; set; }
        public DateTime DateDone { get; set; }
        public DateTime NextDate { get; set; }
    }
}