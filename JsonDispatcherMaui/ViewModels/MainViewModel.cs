using System.Collections.ObjectModel;
using JsonDispatcherMaui.Models;
using JsonDispatcherMaui.Services;
using JsonDispatcherMaui.Views;

namespace JsonDispatcherMaui.ViewModels;

public sealed class MainViewModel : BaseViewModel
{
    private readonly INavigation _nav;
    private readonly JsonFileService _json = new();

    private string? _currentFilePath;
    private StudentActivity? _selectedItem;
    private string _searchText = "";

    private object _selectedTypeOption = "All";
    private object _selectedDayOption = "All";
    private object _selectedCourseOption = "All";

    public ObservableCollection<StudentActivity> AllItems { get; } = new();

    private ObservableCollection<StudentActivity> _filteredItems = new();
    public ObservableCollection<StudentActivity> FilteredItems
    {
        get => _filteredItems;
        set => SetProperty(ref _filteredItems, value);
    }

    public StudentActivity? SelectedItem
    {
        get => _selectedItem;
        set => SetProperty(ref _selectedItem, value);
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                ApplyFilter();
        }
    }

    public List<object> TypeOptions { get; } = new() { "All", ActivityType.Club, ActivityType.Seminar };
    public List<object> DayOptions { get; } = new()
    {
        "All",
        WeekDay.Monday, WeekDay.Tuesday, WeekDay.Wednesday, WeekDay.Thursday,
        WeekDay.Friday, WeekDay.Saturday, WeekDay.Sunday
    };
    public List<object> CourseOptions { get; } = new() { "All", 1, 2, 3, 4, 5, 6 };

    public object SelectedTypeOption
    {
        get => _selectedTypeOption;
        set { _selectedTypeOption = value; OnPropertyChanged(); ApplyFilter(); }
    }

    public object SelectedDayOption
    {
        get => _selectedDayOption;
        set { _selectedDayOption = value; OnPropertyChanged(); ApplyFilter(); }
    }

    public object SelectedCourseOption
    {
        get => _selectedCourseOption;
        set { _selectedCourseOption = value; OnPropertyChanged(); ApplyFilter(); }
    }

    public Command OpenCommand => new(async () => await OpenAsync());
    public Command SaveCommand => new(async () => await SaveAsync());
    public Command AddCommand => new(async () => await AddAsync());
    public Command EditCommand => new(async () => await EditAsync());
    public Command DeleteCommand => new(async () => await DeleteAsync());
    public Command AboutCommand => new(async () => await _nav.PushAsync(new AboutPage()));

    public MainViewModel(INavigation nav)
    {
        _nav = nav;

        // дефолт
        FilteredItems = new ObservableCollection<StudentActivity>(AllItems);
    }

    private async Task OpenAsync()
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Виберіть файл"
        });

        if (result is null) return;

        if (!result.FileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
        {
            await Application.Current!.MainPage!.DisplayAlert("Помилка", "Оберіть файл з розширенням .json", "OK");
            return;
        }
        if (result is null) return;

        _currentFilePath = result.FullPath;

        var root = await _json.LoadAsync<StudentActivity>(_currentFilePath);

        AllItems.Clear();
        foreach (var it in root.Items)
            AllItems.Add(it);

        ApplyFilter();
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(_currentFilePath))
        {
            await Application.Current!.MainPage!.DisplayAlert("Помилка", "Спочатку відкрийте JSON файл (Open).", "OK");
            return;
        }

        var root = new Root<StudentActivity> { Items = AllItems.ToList() };
        await _json.SaveAsync(_currentFilePath, root);

        await Application.Current!.MainPage!.DisplayAlert("Готово", "Файл збережено.", "OK");
    }

    private void ApplyFilter()
    {
        IEnumerable<StudentActivity> q = AllItems;

        if (_selectedTypeOption is ActivityType t)
            q = q.Where(x => x.Type == t);

        if (_selectedDayOption is WeekDay d)
            q = q.Where(x => x.DayOfWeek == d);

        if (_selectedCourseOption is int c)
            q = q.Where(x => x.TargetCourse == c);

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var s = SearchText.Trim();
            q = q.Where(x =>
                x.Title.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Topic.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.LeaderFullName.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.HeadmanFullName.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Faculty.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Department.Contains(s, StringComparison.OrdinalIgnoreCase));
        }

        FilteredItems = new ObservableCollection<StudentActivity>(q);
    }

    private static StudentActivity Clone(StudentActivity src) => new()
    {
        Id = src.Id,
        Type = src.Type,
        Title = src.Title,
        Faculty = src.Faculty,
        Department = src.Department,
        DayOfWeek = src.DayOfWeek,
        StartTime = src.StartTime,
        HeadmanFullName = src.HeadmanFullName,
        TargetCourse = src.TargetCourse,
        Topic = src.Topic,
        LeaderFullName = src.LeaderFullName
    };

    private async Task AddAsync()
    {
        var item = new StudentActivity
        {
            Type = ActivityType.Club,
            DayOfWeek = WeekDay.Monday,
            StartTime = "12:00",
            TargetCourse = 1
        };

        var page = new EditPage(item, isEditMode: false, onSaved: saved =>
        {
            AllItems.Add(saved);
            ApplyFilter();
        });

        await _nav.PushAsync(page);
    }

    private async Task EditAsync()
    {
        if (SelectedItem is null)
        {
            await Application.Current!.MainPage!.DisplayAlert("Увага", "Оберіть рядок для редагування.", "OK");
            return;
        }

        var original = SelectedItem;
        var workingCopy = Clone(original);

        var page = new EditPage(workingCopy, isEditMode: true, onSaved: saved =>
        {
            // застосувати назад в оригінал
            original.Type = saved.Type;
            original.Title = saved.Title;
            original.Faculty = saved.Faculty;
            original.Department = saved.Department;
            original.DayOfWeek = saved.DayOfWeek;
            original.StartTime = saved.StartTime;
            original.HeadmanFullName = saved.HeadmanFullName;
            original.TargetCourse = saved.TargetCourse;
            original.Topic = saved.Topic;
            original.LeaderFullName = saved.LeaderFullName;

            ApplyFilter();
        });

        await _nav.PushAsync(page);
    }

    private async Task DeleteAsync()
    {
        if (SelectedItem is null)
        {
            await Application.Current!.MainPage!.DisplayAlert("Увага", "Оберіть рядок для видалення.", "OK");
            return;
        }

        var ok = await Application.Current!.MainPage!.DisplayAlert("Підтвердження", "Видалити вибраний запис?", "Так", "Ні");
        if (!ok) return;

        AllItems.Remove(SelectedItem);
        SelectedItem = null;
        ApplyFilter();
    }
}
