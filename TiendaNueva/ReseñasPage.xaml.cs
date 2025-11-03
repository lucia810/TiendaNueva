using TiendaNueva.Models;
using TiendaNueva.Services;

namespace TiendaNueva;

public partial class ReseñasPage : ContentPage
{
    public ReseñasPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var clientes = await ClienteService.CargarClientesAsync();

        var clientesConReseña = clientes
            .Where(c => !string.IsNullOrWhiteSpace(c.Reseña))
            .ToList();

        ReseñasView.ItemsSource = clientesConReseña;
    }
}
