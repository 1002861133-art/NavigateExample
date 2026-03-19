using NavigateExample.Models;

namespace NavigateExample;

[QueryProperty(nameof(UserName), "username")]
public partial class Page3 : ContentPage
{
    public string UserName { get; set; } 
    
    public Page3()
	{
		InitializeComponent();
    }

    private async void OnBackToHome(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//home");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        lblTitle.Text = $"Hello, {UserName}!";
    }
}