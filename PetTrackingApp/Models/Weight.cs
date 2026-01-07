using SQLite;
namespace PetTrackingApp.Models
{
    public class Weight
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public double Value { get; set; }
        public DateTime Date { get; set; }
    }
}