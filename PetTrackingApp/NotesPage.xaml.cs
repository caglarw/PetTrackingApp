using PetTrackingApp.Models;
using SQLite;

namespace PetTrackingApp
{
    public partial class NotesPage : ContentPage
    {
        string _dbPath = Path.Combine(FileSystem.AppDataDirectory, "PetDB.db3");
        SQLiteAsyncConnection _db;

        public NotesPage()
        {
            InitializeComponent();
            _db = new SQLiteAsyncConnection(_dbPath);
            _db.CreateTableAsync<Note>().Wait();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await ListeyiGuncelle();
        }

        // --- NOT EKLEME ---
        private async void AddNote_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EntryTitle.Text) || string.IsNullOrWhiteSpace(EditorDesc.Text))
            {
                await DisplayAlert("Uyarı", "Başlık ve içerik boş olamaz.", "Tamam");
                return;
            }

            var yeniNot = new Note
            {
                Title = EntryTitle.Text,
                Description = EditorDesc.Text,
                Date = DateTime.Now
            };

            await _db.InsertAsync(yeniNot);

            EntryTitle.Text = "";
            EditorDesc.Text = "";
            await ListeyiGuncelle();
        }
        
        private async void SilBtn_Clicked(object sender, EventArgs e)
        {
            var buton = sender as Button;
            

            int silinecekId = (int)buton.CommandParameter;

            bool cevap = await DisplayAlert("Sil", "Bu notu silmek istiyor musunuz?", "Evet", "Hayır");
            
            if (cevap)
            {
        
                var silinecekNot = new Note { Id = silinecekId };
                await _db.DeleteAsync(silinecekNot);
                
                await ListeyiGuncelle();
            }
        }

        private async Task ListeyiGuncelle()
        {
            var notlar = await _db.Table<Note>()
                                  .OrderByDescending(n => n.Date)
                                  .ToListAsync();
            
            NotesList.ItemsSource = notlar;
        }
    }
}