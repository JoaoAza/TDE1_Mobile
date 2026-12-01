using System.Globalization;

namespace Distancia;

public partial class MainPage : ContentPage
{
    public MainPage() => InitializeComponent();

    private static bool Ler(Entry campo, out double valor)
    {
        string texto = (campo.Text ?? "").Trim().Replace(',', '.');
        return double.TryParse(texto, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out valor) && double.IsFinite(valor);
    }

    private void Calcular(object sender, EventArgs e)
    {
        if (!Ler(campoX1, out double x1) ||
            !Ler(campoY1, out double y1) ||
            !Ler(campoX2, out double x2) ||
            !Ler(campoY2, out double y2))
        {
            resultado.Text = "Preencha todos os campos com números válidos.";
            return;
        }

        double dx = x2 - x1;
        double dy = y2 - y1;
        double distancia = double.Hypot(dx, dy);
        resultado.Text = double.IsFinite(distancia) ? $"Distância = {distancia:G10}" : "Valores fora do intervalo.";
    }
}
