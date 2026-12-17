using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Hover.Models;
using Hover.Services;

namespace Hover.ViewModels;

public partial class AddKnowledgeViewModel : ObservableObject
{
    private readonly KnowledgeStore _store = KnowledgeStore.Shared;

    public ObservableCollection<KnowledgeItem> Items => _store.Items;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddItemCommand))]
    private string _term = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddItemCommand))]
    private string _meaning = string.Empty;

    [ObservableProperty]
    private string _statusText = "Chưa có mục nào được thêm trong phiên này.";

    private bool CanAddItem() =>
        !string.IsNullOrWhiteSpace(Term) && !string.IsNullOrWhiteSpace(Meaning);

    [RelayCommand(CanExecute = nameof(CanAddItem))]
    private void AddItem()
    {
        var term = Term.Trim();
        var meaning = Meaning.Trim();

        Items.Add(new KnowledgeItem
        {
            Term = term,
            Meaning = meaning
        });

        Term = string.Empty;
        Meaning = string.Empty;
        StatusText = $"Đã thêm: \"{term}\" — \"{meaning}\" (Tổng: {Items.Count} mục)";
    }
}