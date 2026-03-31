using System.Collections.ObjectModel;

namespace AppDeposito.Features.SinUbicar.Views;

public partial class SelectorFechas : ContentPage
{
    public TaskCompletionSource<bool> Tcs { get; set; } = new();
    public ObservableCollection<object> Seleccionadas { get; set; }

    public SelectorFechas(ObservableCollection<DateTime> fechas,
        ObservableCollection<object> seleccionadas)
    {
        InitializeComponent();
        BindingContext = new
        {
            Fechas = fechas
        };
        Seleccionadas = seleccionadas;
    }


    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count > e.PreviousSelection.Count)
        {
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(80));
        }
    }
    private async void OnConfirmarClicked(object sender, EventArgs e)
    {
        Seleccionadas.Clear();

        foreach (var item in cvFechas.SelectedItems)
            Seleccionadas.Add(item);
        Tcs.SetResult(true);
        await Navigation.PopModalAsync();
    }
}