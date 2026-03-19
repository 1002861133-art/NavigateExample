namespace NavigateExample
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();


            // Register a route for a page NOT shown in TabBar or Flyout
            Routing.RegisterRoute("third", typeof(Page3));
        }
    }
}
