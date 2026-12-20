using Avalonia.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ModshopUI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] private ObservableObject _currentPage;
    public MainViewModel()
    {
        _currentPage = new HomeViewModel();
    }
    [RelayCommand] public void GoHome() => CurrentPage = new HomeViewModel();
    [RelayCommand] public void GoMods() => CurrentPage = new ModsViewModel();
    [RelayCommand] public void GoSettings() => CurrentPage = new SettingsViewModel();
}
