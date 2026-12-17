using System.Windows;

namespace Hover.Views;

public partial class GreetingWindow : Window
{
    private bool _isOpeningChildView;

    public GreetingWindow()
    {
        InitializeComponent();
        Closed += (_, _) =>
        {
            if (!_isOpeningChildView)
            {
                Application.Current.Shutdown();
            }
        };
    }

    private void OpenViewAndReturnLater(Window childView)
    {
        _isOpeningChildView = true;

        childView.Closed += (_, _) =>
        {
            _isOpeningChildView = false;
            Application.Current.MainWindow = this;
            Show();
            Activate();
        };

        Application.Current.MainWindow = childView;
        childView.Show();
        Hide();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        OpenViewAndReturnLater(new AddKnowledgeWindow());
    }

    private void ReviewButton_Click(object sender, RoutedEventArgs e)
    {
        OpenViewAndReturnLater(new MainWindow());
    }
}