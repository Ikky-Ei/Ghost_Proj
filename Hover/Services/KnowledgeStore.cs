using System.Collections.ObjectModel;

using Hover.Models;

namespace Hover.Services;

public class KnowledgeStore
{
    public static KnowledgeStore Shared { get; } = new();

    public ObservableCollection<KnowledgeItem> Items { get; } = [];
}