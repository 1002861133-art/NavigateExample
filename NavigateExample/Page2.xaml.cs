namespace NavigateExample;

public partial class Page2 : ContentPage
{
	public Page2()
	{
		InitializeComponent();
	}

    private async void GotoPage3(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"third?username=Itamar");
    }

    private async void OnBackToHome(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//home");
    }


}