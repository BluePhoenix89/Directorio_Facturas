using Directorio.Client.Wpf.ViewModels;
using System.Windows;

namespace Directorio.Client.Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = (PersonaFormViewModel)App.Services.GetService(typeof(PersonaFormViewModel))!;
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is PersonaFormViewModel vm)
            await vm.InitializeAsync();
    }
}
