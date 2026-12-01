using System.Globalization;

namespace Bhaskara;

public partial class MainPage : ContentPage
{
    public MainPage() => InitializeComponent();

    private static bool Ler(Entry campo, out decimal valor)
    {
        string texto = (campo.Text ?? "").Trim().Replace(',', '.');
        return decimal.TryParse(texto, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out valor);
    }

    private void Calcular(object sender, EventArgs e)
    {
        if (!Ler(campoA, out decimal a) ||
            !Ler(campoB, out decimal b) ||
            !Ler(campoC, out decimal c))
        {
            resultado.Text = "Preencha todos os campos com números válidos.";
            return;
        }

        if (a == 0)
        {
            resultado.Text = "A deve ser diferente de zero.";
            return;
        }

        try
        {
            decimal delta = b * b - 4 * a * c;
            string texto = $"Δ = {delta:G29}\n";
            if (delta < 0)
                texto += "A equação não possui raízes reais";
            else if (delta == 0)
                texto += $"X = {-b / (2 * a):G10}";
            else
            {
                double raiz = Math.Sqrt((double)delta);
                double divisor = 2 * (double)a;
                texto += $"X₁ = {(-(double)b + raiz) / divisor:G10}\nX₂ = {(-(double)b - raiz) / divisor:G10}";
            }
            resultado.Text = texto;
        }
        catch (OverflowException)
        {
            resultado.Text = "Valores fora do intervalo.";
        }
    }
}
