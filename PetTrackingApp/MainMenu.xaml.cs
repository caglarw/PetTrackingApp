using PetTrackingApp.Models;
using SQLite;

namespace PetTrackingApp
{
    public partial class MainMenu : ContentPage
    {
        public MainMenu()
        {
            InitializeComponent();
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            string dosyaYolu = Path.Combine(FileSystem.AppDataDirectory, "PetDB.db3");
            SQLiteAsyncConnection db = new SQLiteAsyncConnection(dosyaYolu);

            await db.CreateTableAsync<Vaccine>();
            await db.CreateTableAsync<Pet>();

            var kedi = await db.Table<Pet>().FirstOrDefaultAsync();
            if (kedi != null)
            {
                TextKarsilama.Text = $"Merhaba, {kedi.Name}! 🐾";
                LblOzet.Text = $"{kedi.Age} Yaşında | {kedi.Weight} Kg";
            }
            else
            {
                TextKarsilama.Text = "Merhaba Dostum!";
                LblOzet.Text = "Henüz bilgi girilmedi.";
            }

            var tumAsilar = await db.Table<Vaccine>().ToListAsync();

            var siradakiAsi = tumAsilar
                .Where(a => a.NextDate > DateTime.Now)
                .OrderBy(a => a.NextDate)
                .FirstOrDefault();

            if (siradakiAsi != null)
            {
                LblGelecekAsi.Text = $"{siradakiAsi.Name}\n{siradakiAsi.NextDate:dd.MM.yyyy}";
                LblGelecekAsi.TextColor = Colors.OrangeRed;
            }
            else
            {
                LblGelecekAsi.Text = "Yakın zamanda\naşı yok ✅";
                LblGelecekAsi.TextColor = Colors.Green;
            }
        }
        
        
        private async void AsiButonu_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VaccinePage());
        }

        private async void MamaButonu_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync((new FoodPage()));
        }

        private async void SaglikButonu_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new HealthPage());
        }

        private async void NotlarimButonu_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new NotesPage());
        }
        private async void VerileriSilButonu_Clicked(object sender, EventArgs e)
        {
        
            bool cevap = await DisplayAlert("Dikkat!", 
                "Tüm veriler silinecek. Emin misin?", 
                "Evet, Sil", "Vazgeç");

            if (cevap)
            {
              
                string dosyaYolu = Path.Combine(FileSystem.AppDataDirectory, "PetDB.db3");
                SQLiteAsyncConnection db = new SQLiteAsyncConnection(dosyaYolu);


                await db.DeleteAllAsync<Pet>();
                await db.DeleteAllAsync<Vaccine>();
                await db.DeleteAllAsync<Food>();
                await db.DeleteAllAsync<Weight>();
                await db.DeleteAllAsync<Note>();
                
                await DisplayAlert("Sıfırlandı", "Tüm veriler temizlendi. Giriş sayfasına dönülüyor.", "Tamam");
                
                Application.Current.MainPage = new NavigationPage(new MainPage());
            }
        }
    }
    
    
}