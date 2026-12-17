using System.Windows;

namespace Hover.Views;

public partial class GreetingWindow : Window
{

    bool _isStartingMainWindow;
    public GreetingWindow()
    {
        InitializeComponent();
        Closed += (_, _) =>
        {
            if (!_isStartingMainWindow)
            {
                Application.Current.Shutdown();
            }
        };
    }



    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        _isStartingMainWindow = true;

        var mainWindow = new MainWindow();
        Application.Current.MainWindow = mainWindow;
        mainWindow.Show();

        Close();
    }
}