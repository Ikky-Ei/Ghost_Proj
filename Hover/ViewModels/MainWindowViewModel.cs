using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hover.Services;

namespace Hover.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly KnowledgeStore _store = KnowledgeStore.Shared;

    private readonly Mode1ViewModel _mode1;
    private readonly Mode2ViewModel _mode2;
    private readonly Mode3ViewModel _mode3;

    [ObservableProperty]
    private ObservableObject? _currentModeViewModel;

    public MainWindowViewModel()
    {
        _mode1 = new Mode1ViewModel(_store);
        _mode2 = new Mode2ViewModel(_store);
        _mode3 = new Mode3ViewModel(_store);

        CurrentModeViewModel = _mode1;
    }

    [RelayCommand]
    private void SelectMode1() => CurrentModeViewModel = _mode1;

    [RelayCommand]
    private void SelectMode2() => CurrentModeViewModel = _mode2;

    [RelayCommand]
    private void SelectMode3() => CurrentModeViewModel = _mode3;
}