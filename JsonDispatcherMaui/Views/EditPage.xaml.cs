using JsonDispatcherMaui.Models;
using JsonDispatcherMaui.ViewModels;

namespace JsonDispatcherMaui.Views;

public partial class EditPage : ContentPage
{
    private readonly StudentActivity _workingItem;
    private readonly Action<StudentActivity> _onSaved;
    private readonly EditViewModel _vm;

    public EditPage(StudentActivity workingItem, bool isEditMode, Action<StudentActivity> onSaved)
    {
        InitializeComponent();

        _workingItem = workingItem;
        _onSaved = onSaved;

        _vm = new EditViewModel(workingItem, isEditMode);
        BindingContext = _vm;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (!_vm.TryValidate(out var error))
        {
            await DisplayAlert("Помилка", error, "OK");
            return;
        }

        _vm.ApplyTo(_workingItem);
        _onSaved(_workingItem);

        await Navigation.PopAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
