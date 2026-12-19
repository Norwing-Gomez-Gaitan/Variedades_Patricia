using CommunityToolkit.Mvvm.ComponentModel;

namespace VariedadesPatricia.Presentation.ViewModels.Base;

public abstract class ViewModelBase : ObservableObject
{
    // Aquí podemos colocar propiedades globales útiles como IsBusy para loading spinners
    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }
}
