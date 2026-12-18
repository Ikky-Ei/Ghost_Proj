using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Hover.Services;

namespace Hover.ViewModels;

public partial class Mode1ViewModel(KnowledgeStore store) : ObservableObject
{
    public KnowledgeStore Store { get; } = store;

    [RelayCommand]
    private void FilterJapan() { }

    [RelayCommand]
    private void FilterKorean() { }

    [RelayCommand]
    private void FilterChinese() { }

    [RelayCommand]
    private void Start() { }

    [RelayCommand]
    private void Restart() { }
}