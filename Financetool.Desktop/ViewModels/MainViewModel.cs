using CommunityToolkit.Mvvm.ComponentModel;

namespace Financetool.Desktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string Greeting { get; set; } = "Welcome to the Financetool!";
}