
namespace NavigateExample
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnGoToSecondPage(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//second");
        }
    }
}
