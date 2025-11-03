namespace TiendaNueva;

public partial class BienvenidaPage : ContentPage
{
    public BienvenidaPage()
    {
        InitializeComponent();
        Device.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            RelojLabel.Text = DateTime.Now.ToString("HH:mm:ss");
            return true;
        });
    }
}
