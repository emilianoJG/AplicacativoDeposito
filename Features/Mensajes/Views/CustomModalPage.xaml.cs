namespace AppDeposito.Features.Mensajes.Views;

public partial class CustomModalPage : ContentPage
{
    private TaskCompletionSource<bool> _tcs;

    public CustomModalPage(string titulo, string mensaje, bool requiereConfirmacion)
    {
        InitializeComponent();
        LblTitulo.Text = titulo;
        LblMensaje.Text = mensaje;
        if (titulo.Equals("ERROR", StringComparison.OrdinalIgnoreCase))
        {
            FilaTitulo.BackgroundColor = Color.FromArgb("#FF4D4D");
        }
        else if (titulo.Equals("ATENCIÓN", StringComparison.OrdinalIgnoreCase))
        {
            FilaTitulo.BackgroundColor = Color.FromArgb("#FFA500");
        }
        else
        {
            FilaTitulo.BackgroundColor = Color.FromArgb("#00d0ff");
        }
        _tcs = new TaskCompletionSource<bool>();
        if (requiereConfirmacion)
            CrearBotonesConfirmacion();
        else
            CrearBotonAceptar();
    }

    void CrearBotonAceptar()
    {
        var btn = new Button
        {
            Text = "Aceptar",
            BackgroundColor = Colors.SteelBlue,
            TextColor = Colors.White,
            CornerRadius = 10,
            WidthRequest = 120
        };

        btn.Clicked += (s, e) => CerrarAsync(true);
        Botonera.Children.Add(btn);
    }

    void CrearBotonesConfirmacion()
    {
        var btnSi = new Button
        {
            Text = "Sí",
            BackgroundColor = Colors.Green,
            TextColor = Colors.White,
            CornerRadius = 10,
            WidthRequest = 100
        };

        var btnNo = new Button
        {
            Text = "No",
            BackgroundColor = Colors.DarkRed,
            TextColor = Colors.White,
            CornerRadius = 10,
            WidthRequest = 100
        };

        btnSi.Clicked += (s, e) => CerrarAsync(true);
        btnNo.Clicked += (s, e) => CerrarAsync(false);

        Botonera.Children.Add(btnSi);
        Botonera.Children.Add(btnNo);
    }

    private async Task CerrarAsync(bool resultado)
    {
        await Shell.Current.Navigation.PopModalAsync();
        _tcs.TrySetResult(resultado);        
    }

    public Task<bool> ResultadoAsync => _tcs.Task;
}