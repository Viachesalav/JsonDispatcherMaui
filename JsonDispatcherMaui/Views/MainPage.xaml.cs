using JsonDispatcherMaui.ViewModels;

namespace JsonDispatcherMaui.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainViewModel(Navigation);
    }
}
