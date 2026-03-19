namespace NavigateExample;

public partial class Page2 : ContentPage
{
	public Page2()
	{
		InitializeComponent();
	}

    private async void btnClose_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}