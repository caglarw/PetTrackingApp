using PetTrackingApp.Models;
using SQLite;

namespace PetTrackingApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            
            
            string dbYolu = Path.Combine(FileSystem.AppDataDirectory, "PetDB.db3");
            
            
            var db = new SQLiteConnection(dbYolu);

          
            db.CreateTable<Pet>();


            if (db.Table<Pet>().Count() > 0)
            {

                MainPage = new NavigationPage(new MainMenu());
            }
            else
            {
    
                MainPage = new NavigationPage(new MainPage());
            }
        }
    }
}