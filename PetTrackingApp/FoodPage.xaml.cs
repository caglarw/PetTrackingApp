using PetTrackingApp.Models;
using SQLite;

namespace PetTrackingApp
{
    public partial class FoodPage : ContentPage
    {
        string _dbPath = Path.Combine(FileSystem.AppDataDirectory, "PetDB.db3");
        SQLiteAsyncConnection _db;

        public FoodPage()
        {
            InitializeComponent();
            _db = new SQLiteAsyncConnection(_dbPath);
            _db.CreateTableAsync<Food>().Wait();
        }
        
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await DurumuHesapla();
        }

        private async void YeniMamaBtn_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(PaketInput.Text) || string.IsNullOrEmpty(GunlukInput.Text))
            {
                await DisplayAlert("Hata", "Lütfen gram bilgilerini giriniz.", "Tamam");
                return;
            }

            double ToplamGram = Convert.ToDouble(PaketInput.Text);
            double GunlukGram = Convert.ToDouble(GunlukInput.Text);
            
            await _db.DeleteAllAsync<Food>(); 

            var YeniMama = new Food
            {
                ToplamMiktar = ToplamGram,
                GunlukYemeMiktari = GunlukGram,
                MamaBaslangicDate = DateTime.Now
            };

            await _db.InsertAsync(YeniMama);

            await DisplayAlert("Başarılı", "Mama stoğu güncellendi!","Tamam");
           
            await DurumuHesapla();
        }
        private async Task DurumuHesapla()
        {
            var MamaKaydi = await _db.Table<Food>().FirstOrDefaultAsync();

            if (MamaKaydi == null)
            {
        
                LblKalanMama.Text = "---";
                LblMamaEndDate.Text = "---";
                MamaProgressBar.Progress = 0;
                return;
            }

            TimeSpan GecenSure = DateTime.Now - MamaKaydi.MamaBaslangicDate;
            double GecenGunSayisi = GecenSure.TotalDays;
            
            double YenenMiktar = GecenGunSayisi * MamaKaydi.GunlukYemeMiktari;
            
            double KalanMiktar = MamaKaydi.ToplamMiktar - YenenMiktar;

            if (KalanMiktar < 0)
            {
                KalanMiktar = 0;
            }

            LblKalanMama.Text = $"{KalanMiktar:F0} gr";
            
            double KalanGun = KalanMiktar / MamaKaydi.GunlukYemeMiktari;
            DateTime BitisTarihi = DateTime.Now.AddDays(KalanGun);

            LblMamaEndDate.Text = BitisTarihi.ToString("dd MMM yyyy");
            
            double yuzde = KalanMiktar / MamaKaydi.ToplamMiktar;
            await MamaProgressBar.ProgressTo(yuzde, 1000, Easing.CubicOut); // Animasyonlu geçiş
            
                LblBilgi.Text = $"Yaklaşık {KalanGun:F0} gün yetecek mamanız var.";
                LblBilgi.TextColor = Colors.Gray;
            
        }
    }
}