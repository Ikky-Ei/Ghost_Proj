using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Hover.Models;

using System.Collections.ObjectModel;

namespace Hover.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    public ObservableCollection<SelectableItem> Items { get; } =
        [
            new() { Id = 1, Name = "Object 01" },
        new() { Id = 2, Name = "Object 02" },
        new() { Id = 3, Name = "Object 03" },
        new() { Id = 4, Name = "Object 04" },
        new() { Id = 5, Name = "Object 05" },
        new() { Id = 6, Name = "Object 06" }
        ];

    [ObservableProperty]
    private SelectableItem? _selectedItem;
}