using System.Windows;
using VariedadesPatricia.Presentation.ViewModels;

namespace VariedadesPatricia.Presentation.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}