using SQLite;
namespace PetTrackingApp.Models
{
    public class Pet
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; } 
        public int Age { get; set; }  
        public double Weight { get; set; }
    }
}