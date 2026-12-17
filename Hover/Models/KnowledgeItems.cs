using CommunityToolkit.Mvvm.ComponentModel;

namespace Hover.Models;

public partial class KnowledgeItem : ObservableObject
{
    public string Term { get; init; } = string.Empty;

    public string Meaning { get; init; } = string.Empty;

    [ObservableProperty]
    private bool _isSelected;
}