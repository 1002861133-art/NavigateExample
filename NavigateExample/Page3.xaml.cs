namespace NavigateExample;

public partial class Page3 : ContentPage
{
	public Page3()
	{
		InitializeComponent();
	}

    private async void OnBackToHome(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//home");
    }
}