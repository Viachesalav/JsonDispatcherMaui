using JsonDispatcherMaui.Views;

namespace JsonDispatcherMaui;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new MainPage());
    }
}
