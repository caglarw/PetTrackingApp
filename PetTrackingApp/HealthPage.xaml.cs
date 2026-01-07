using PetTrackingApp.Models;
using SQLite;

namespace PetTrackingApp
{
    public partial class HealthPage : ContentPage
    {
        string _dbPath = Path.Combine(FileSystem.AppDataDirectory, "PetDB.db3");
        SQLiteAsyncConnection _db;

        public HealthPage()
        {
            InitializeComponent();
            _db = new SQLiteAsyncConnection(_dbPath);
            _db.CreateTableAsync<Weight>().Wait();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await ListeyiGuncelle();
        }

        private async void AddWeight_Clicked(object sender, EventArgs e)
        {
            double GirilenKilo;
            if (string.IsNullOrEmpty(KiloInput.Text))
            {
                await DisplayAlert("Hata", "Lütfen bir sayı girin.", "Tamam");
                return;
            }

            else
            {
                GirilenKilo  = Convert.ToDouble(KiloInput.Text);
            }

        
            var YeniKayit = new Weight
            {
                Value = GirilenKilo,
                Date = DateTime.Now
            };
            await _db.InsertAsync(YeniKayit);
            
            var Kedi = await _db.Table<Pet>().FirstOrDefaultAsync();
            if (Kedi != null)
            {
                Kedi.Weight = GirilenKilo;
                await _db.UpdateAsync(Kedi);
            }
            
            await DisplayAlert("Başarılı", "Kilo kaydedildi!", "Tamam");
            KiloInput.Text = "";
            await ListeyiGuncelle();
        }

        private async Task ListeyiGuncelle()
        {
            var gecmisListesi = await _db.Table<Weight>()
                                         .OrderByDescending(w => w.Date)
                                         .ToListAsync();
            
            KiloListesi.ItemsSource = gecmisListesi;
        }
    }
}