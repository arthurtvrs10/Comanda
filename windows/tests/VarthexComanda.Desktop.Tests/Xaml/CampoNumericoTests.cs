using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace VarthexComanda.Desktop.Tests.Xaml;

public class CampoNumericoTests
{
    [Theory]
    [InlineData(false, "", "12", true)]
    [InlineData(false, "", "12a", false)]
    [InlineData(false, "", "2,5", false)]
    [InlineData(true, "", "2,5", true)]
    [InlineData(true, "2,5", ",", false)]
    [InlineData(true, "", "2 5", false)]
    public void DigitarEColarRespeitamOTipoDoCampo(bool decimalPermitido, string inicial, string entrada, bool aceita)
    {
        ThreadingHelper.EmSta(() =>
        {
            var campo = new TextBox { Text = inicial };
            CampoNumerico.Aplicar(campo, "Ex.: 2", decimalPermitido);
            campo.CaretIndex = inicial.Length;

            var digitacao = new TextCompositionEventArgs(
                Keyboard.PrimaryDevice, new TextComposition(InputManager.Current, campo, entrada))
            {
                RoutedEvent = TextCompositionManager.PreviewTextInputEvent
            };
            campo.RaiseEvent(digitacao);
            Assert.Equal(!aceita, digitacao.Handled);

            var dados = new DataObject(DataFormats.UnicodeText, entrada);
            var colagem = new DataObjectPastingEventArgs(dados, false, DataFormats.UnicodeText)
            {
                RoutedEvent = DataObject.PastingEvent
            };
            campo.RaiseEvent(colagem);
            Assert.Equal(!aceita, colagem.CommandCancelled);
        });
    }
}
