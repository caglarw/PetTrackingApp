using PetTrackingApp.Models;
using SQLite;

namespace PetTrackingApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        private async void KaydetButonu_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(NameGiris.Text) || 
                string.IsNullOrEmpty(YasGiris.Text) || 
                string.IsNullOrEmpty(KiloGiris.Text))
            {
                await DisplayAlert("Hata", "Lütfen tüm boşlukları doldurun!", "Tamam");
                return;
            }


            string dosyaYolu = Path.Combine(FileSystem.AppDataDirectory, "PetDB.db3");
            
            SQLiteAsyncConnection baglanti = new SQLiteAsyncConnection(dosyaYolu);
            
            await baglanti.CreateTableAsync<Pet>();
            
            Pet YeniKedi = new Pet();
            
            YeniKedi.Name = NameGiris.Text;
            int GirilenYas = Convert.ToInt32(YasGiris.Text);
            YeniKedi.Age = GirilenYas;
            double GirilenKilo = Convert.ToDouble(KiloGiris.Text);
            YeniKedi.Weight = GirilenKilo;
            
            await baglanti.InsertAsync(YeniKedi);
            
            await DisplayAlert("Başarılı!", "Kedinizin bilgileri kaydedildi.", "Tamam");
            
            await Navigation.PushAsync(new MainMenu());

            NameGiris.Text = "";
            YasGiris.Text = "";
            KiloGiris.Text = "";
        }
    }
}