using System.Security.Cryptography.X509Certificates;
using PetTrackingApp.Models;
using SQLite;

namespace PetTrackingApp
{
    public partial class VaccinePage : ContentPage
    {
        string _dbPath = Path.Combine(FileSystem.AppDataDirectory, "PetDB.db3");
        SQLiteAsyncConnection _db;

        public VaccinePage()
        { 
            InitializeComponent();
            _db = new SQLiteAsyncConnection(_dbPath);
            _db.CreateTableAsync<Vaccine>().Wait();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await ListeleriGuncelle();
        }

        private async void AsiEkleBtn_Clicked(object sender, EventArgs e)
        {
            
            string SecilenAsi = VaccinePicker.SelectedItem.ToString();
            DateTime YapilanTarih = VaccineDate.Date;
            DateTime SonrakiTarih;
            
            if (SecilenAsi.Contains("İç Parazit"))
            {
                SonrakiTarih = YapilanTarih.AddMonths(2);
            }
            else if (SecilenAsi.Contains("Dış Parazit"))
            {
                SonrakiTarih = YapilanTarih.AddMonths(3);
            }
            else
            {
                SonrakiTarih = YapilanTarih.AddYears(1);
            }
            
            var YeniAsi = new Vaccine
            {
                Name = SecilenAsi,
                DateDone = YapilanTarih,
                NextDate = SonrakiTarih
            };
            
            await _db.InsertAsync(YeniAsi);
            await DisplayAlert("Başarılı", "Aşı takvime eklendi!", "Tamam");
            await ListeleriGuncelle();
        }

        private async Task ListeleriGuncelle()
        {
            var TumAsilar = await _db.Table<Vaccine>().ToListAsync();

            
            YaklasanAsilarList.ItemsSource = TumAsilar
                                        .OrderBy(x => x.NextDate)
                                        .ToList();

            GecmisAsilarList.ItemsSource = TumAsilar
                                       .OrderByDescending(x => x.DateDone)
                                       .ToList();
        }
    }
}