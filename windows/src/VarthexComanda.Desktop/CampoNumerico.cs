using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace VarthexComanda.Desktop;

public static class CampoNumerico
{
    public static readonly DependencyProperty ExemploProperty = DependencyProperty.RegisterAttached(
        "Exemplo", typeof(string), typeof(CampoNumerico), new PropertyMetadata(null, Ativar));

    public static readonly DependencyProperty DecimalProperty = DependencyProperty.RegisterAttached(
        "Decimal", typeof(bool), typeof(CampoNumerico), new PropertyMetadata(false));

    private static readonly DependencyProperty DicaProperty = DependencyProperty.RegisterAttached(
        "Dica", typeof(DicaVazia), typeof(CampoNumerico));

    public static void SetExemplo(DependencyObject campo, string valor) => campo.SetValue(ExemploProperty, valor);
    public static string? GetExemplo(DependencyObject campo) => (string?)campo.GetValue(ExemploProperty);
    public static void SetDecimal(DependencyObject campo, bool valor) => campo.SetValue(DecimalProperty, valor);
    public static bool GetDecimal(DependencyObject campo) => (bool)campo.GetValue(DecimalProperty);

    public static void Aplicar(TextBox campo, string exemplo, bool permiteDecimal = false)
    {
        SetDecimal(campo, permiteDecimal);
        SetExemplo(campo, exemplo);
    }

    private static void Ativar(DependencyObject alvo, DependencyPropertyChangedEventArgs e)
    {
        if (alvo is not TextBox campo) return;
        if (e.OldValue is null)
        {
            campo.PreviewTextInput += ValidarDigitacao;
            campo.PreviewKeyDown += ValidarTecla;
            DataObject.AddPastingHandler(campo, ValidarColagem);
            campo.SetCurrentValue(UIElement.AllowDropProperty, false);
            campo.Loaded += (_, _) => AtualizarDica(campo);
            campo.Unloaded += (_, _) => RemoverDica(campo);
            campo.TextChanged += (_, _) => AtualizarDica(campo);
        }
        if (string.IsNullOrEmpty(AutomationProperties.GetHelpText(campo)))
            AutomationProperties.SetHelpText(campo, $"Exemplo: {e.NewValue}");
        AtualizarDica(campo);
    }

    private static void ValidarDigitacao(object sender, TextCompositionEventArgs e) =>
        e.Handled = !Aceita((TextBox)sender, e.Text);

    private static void ValidarTecla(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space) e.Handled = true;
    }

    private static void ValidarColagem(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(DataFormats.UnicodeText) is not string texto || !Aceita((TextBox)sender, texto))
            e.CancelCommand();
    }

    private static bool Aceita(TextBox campo, string entrada)
    {
        var texto = campo.Text.Remove(campo.SelectionStart, campo.SelectionLength).Insert(campo.SelectionStart, entrada);
        var separadores = GetDecimal(campo) ? 1 : 0;
        return texto.All(c => char.IsAsciiDigit(c) || (c == ',' && separadores-- > 0));
    }

    private static void AtualizarDica(TextBox campo)
    {
        if (!campo.IsLoaded || campo.Text.Length > 0 || GetExemplo(campo) is not { Length: > 0 })
        {
            RemoverDica(campo);
            return;
        }
        if (campo.GetValue(DicaProperty) is DicaVazia atual)
        {
            atual.InvalidateVisual();
            return;
        }
        if (AdornerLayer.GetAdornerLayer(campo) is not { } camada) return;
        var dica = new DicaVazia(campo) { IsHitTestVisible = false };
        camada.Add(dica);
        campo.SetValue(DicaProperty, dica);
    }

    private static void RemoverDica(TextBox campo)
    {
        if (campo.GetValue(DicaProperty) is not DicaVazia dica) return;
        (VisualTreeHelper.GetParent(dica) as AdornerLayer)?.Remove(dica);
        campo.ClearValue(DicaProperty);
    }

    private sealed class DicaVazia : Adorner
    {
        private readonly TextBox _campo;

        public DicaVazia(TextBox campo) : base(campo)
        {
            _campo = campo;
            SetResourceReference(TextElement.ForegroundProperty, "TextMuted");
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            var padding = _campo.Padding;
            var largura = ActualWidth - padding.Left - padding.Right - 4;
            if (largura <= 0 || ActualHeight <= 0) return;
            var texto = new FormattedText(GetExemplo(_campo) ?? "", CultureInfo.GetCultureInfo("pt-BR"),
                FlowDirection.LeftToRight, new Typeface(_campo.FontFamily, _campo.FontStyle, FontWeights.Normal, _campo.FontStretch),
                Math.Min(_campo.FontSize, 14), (Brush?)GetValue(TextElement.ForegroundProperty) ?? _campo.Foreground,
                VisualTreeHelper.GetDpi(_campo).PixelsPerDip)
            {
                MaxTextWidth = largura,
                MaxLineCount = 1,
                Trimming = TextTrimming.CharacterEllipsis,
                TextAlignment = _campo.TextAlignment
            };
            drawingContext.DrawText(texto, new Point(padding.Left + 2, Math.Max(0, (ActualHeight - texto.Height) / 2)));
        }
    }
}
