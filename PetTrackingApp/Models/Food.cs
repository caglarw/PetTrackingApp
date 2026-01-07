using SQLite;
namespace PetTrackingApp.Models
{ 
    public class Food
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public double ToplamMiktar { get; set; }
        public double GunlukYemeMiktari { get; set; }
        public DateTime MamaBaslangicDate { get; set; }
    }
}