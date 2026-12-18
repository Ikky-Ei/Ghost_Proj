using CommunityToolkit.Mvvm.ComponentModel;

using Hover.Services;

namespace Hover.ViewModels;

public partial class Mode3ViewModel(KnowledgeStore store) : ObservableObject
{
    public KnowledgeStore Store { get; } = store;

    [ObservableProperty]
    private string _title = "Mode 3";
}