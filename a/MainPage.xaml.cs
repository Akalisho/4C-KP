namespace ConvertersPracticeMauiApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            // Zadanie 9: przykładowe dane
            BooksView.ItemsSource = new List<Book>
            {
                new Book { Title = "Lalka", IsAvailable = true },
                new Book { Title = "Pan Tadeusz", IsAvailable = false },
                new Book { Title = "Solaris", IsAvailable = true }
            };
        }
    }
}
