using VarthexComanda.Application.Catalogo;
using VarthexComanda.Domain;

namespace VarthexComanda.Application.Estoque;

public sealed record EntradaInsumo(Guid Id, int? InsumoId, string Nome, decimal Quantidade, UnidadeInsumo Unidade, long TotalCentavos);
public sealed record InsumoEstoque(int Id, string Nome, UnidadeInsumo UnidadeBase, decimal Saldo, decimal CustoMedioCentavos);
public sealed record CompraInsumo(Guid Id, int InsumoId, string Nome, decimal Quantidade, UnidadeInsumo Unidade, long TotalCentavos, DateTime RegistradaEm);
public sealed record EstimativaFichaTecnica(decimal Centavos);

public interface IEstoqueInsumos
{
    IReadOnlyList<InsumoEstoque> Listar();
    IReadOnlyList<CompraInsumo> ListarCompras(int? insumoId = null);
    Resultado<CompraInsumo> RegistrarCompra(EntradaInsumo entrada);
    Resultado<EstimativaFichaTecnica> CalcularCustoPorPorcao(FichaTecnicaProduto ficha);
}

public sealed class FichaTecnicaInvalidaException(string mensagem) : InvalidOperationException(mensagem);
