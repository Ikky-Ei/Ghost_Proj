using System.Windows;

namespace Hover.Views;

public partial class AddKnowledgeWindow : Window
{
    public AddKnowledgeWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => TermTextBox.Focus();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        TermTextBox.Focus();
    }
}