using CommunityToolkit.Mvvm.ComponentModel;

namespace Hover.Models;

public partial class SelectableItem : ObservableObject
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    [ObservableProperty]
    private bool _isSelected;
}