using System.Text;
using Microsoft.EntityFrameworkCore;
using VarthexComanda.Application.Abstractions;
using VarthexComanda.Application.Catalogo;
using VarthexComanda.Application.Estoque;
using VarthexComanda.Domain;

namespace VarthexComanda.Infrastructure.Persistence.Estoque;

public sealed class EfEstoqueInsumos(
    IDbContextFactory<VarthexComandaDbContext> fabrica, IClock relogio, Func<bool> autorizar) : IEstoqueInsumos
{
    private const string AcessoNegado = "Você não tem permissão para acessar o estoque.";
    private const decimal SaldoMaximo = 1_000_000_000_000m;

    public IReadOnlyList<InsumoEstoque> Listar()
    {
        if (!EstaAutorizado()) throw new UnauthorizedAccessException(AcessoNegado);
        using var db = fabrica.CreateDbContext();
        return db.Set<InsumoRegistro>().AsNoTracking().OrderBy(i => i.Nome)
            .Select(i => new InsumoEstoque(i.Id, i.Nome, i.UnidadeBase, i.Saldo, i.CustoMedioCentavos)).ToArray();
    }

    public IReadOnlyList<CompraInsumo> ListarCompras(int? insumoId = null)
    {
        if (!EstaAutorizado()) throw new UnauthorizedAccessException(AcessoNegado);
        using var db = fabrica.CreateDbContext();
        return db.Set<CompraInsumoRegistro>().AsNoTracking()
            .Where(c => insumoId == null || c.InsumoId == insumoId)
            .OrderByDescending(c => c.RegistradaEm).ThenBy(c => c.Id)
            .Select(c => new CompraInsumo(c.Id, c.InsumoId, c.Nome, c.Quantidade, c.Unidade, c.TotalCentavos, c.RegistradaEm))
            .ToArray();
    }

    public Resultado<CompraInsumo> RegistrarCompra(EntradaInsumo entrada)
    {
        if (!EstaAutorizado()) return Resultado<CompraInsumo>.Falha(AcessoNegado);
        if (entrada.Id == Guid.Empty || entrada.InsumoId is <= 0 || !Enum.IsDefined(entrada.Unidade))
            return Resultado<CompraInsumo>.Falha("Selecione uma unidade válida e identifique a compra.");
        if (entrada.Quantidade is < 0.000001m or > 1_000_000_000m ||
            decimal.Round(entrada.Quantidade, 6) != entrada.Quantidade || entrada.TotalCentavos < 0)
            return Resultado<CompraInsumo>.Falha("Informe uma quantidade positiva, com até seis casas decimais, e um valor não negativo.");
        var nome = (entrada.Nome ?? "").Trim().Normalize(NormalizationForm.FormC);
        if (entrada.InsumoId is null && nome.Length is < 1 or > 100)
            return Resultado<CompraInsumo>.Falha("Informe o nome do insumo com até 100 caracteres.");

        var unidadeBase = UnidadeInsumoConversao.Base(entrada.Unidade);
        var quantidadeBase = UnidadeInsumoConversao.ParaBase(entrada.Quantidade, entrada.Unidade);
        using var db = fabrica.CreateDbContext();
        // SQLite abre a transação de escrita antes das leituras, serializando a atualização de saldo e de custo.
        using var transacao = db.Database.BeginTransaction();
        var anterior = db.Set<CompraInsumoRegistro>().Find(entrada.Id);
        if (anterior is not null)
        {
            var mesmoInsumo = entrada.InsumoId == anterior.InsumoSolicitadoId &&
                (entrada.InsumoId is not null || Chave(nome) == Chave(anterior.Nome));
            return mesmoInsumo && anterior.Quantidade == entrada.Quantidade && anterior.Unidade == entrada.Unidade &&
                anterior.TotalCentavos == entrada.TotalCentavos
                ? Resultado<CompraInsumo>.Ok(anterior.Resumo())
                : Resultado<CompraInsumo>.Falha("Esta identificação de compra já foi usada com outros dados.");
        }

        var insumos = db.Set<InsumoRegistro>();
        InsumoRegistro insumo;
        if (entrada.InsumoId is int id)
        {
            var existente = insumos.Find(id);
            if (existente is null) return Resultado<CompraInsumo>.Falha("Insumo não encontrado.");
            if (existente.UnidadeBase != unidadeBase)
                return Resultado<CompraInsumo>.Falha("A unidade da compra não é compatível com o insumo.");
            insumo = existente;
        }
        else
        {
            var chave = Chave(nome);
            if (insumos.Any(i => i.NomeChave == chave))
                return Resultado<CompraInsumo>.Falha("Este insumo já existe. Selecione-o na lista para registrar a compra.");
            insumo = new InsumoRegistro { Nome = nome, NomeChave = chave, UnidadeBase = unidadeBase };
            insumos.Add(insumo);
        }

        var novoSaldo = insumo.Saldo + quantidadeBase;
        if (novoSaldo > SaldoMaximo)
            return Resultado<CompraInsumo>.Falha("A compra excede o limite de saldo para este insumo.");
        insumo.CustoMedioCentavos = (insumo.Saldo * insumo.CustoMedioCentavos + entrada.TotalCentavos) / novoSaldo;
        insumo.Saldo = novoSaldo;
        var compra = new CompraInsumoRegistro
        {
            Id = entrada.Id, Insumo = insumo, InsumoSolicitadoId = entrada.InsumoId, Nome = insumo.Nome,
            Quantidade = entrada.Quantidade, Unidade = entrada.Unidade, TotalCentavos = entrada.TotalCentavos,
            RegistradaEm = relogio.UtcNow
        };
        db.Set<CompraInsumoRegistro>().Add(compra);
        db.SaveChanges();
        transacao.Commit();
        return Resultado<CompraInsumo>.Ok(compra.Resumo());
    }

    public Resultado<EstimativaFichaTecnica> CalcularCustoPorPorcao(FichaTecnicaProduto ficha)
    {
        if (!EstaAutorizado()) return Resultado<EstimativaFichaTecnica>.Falha(AcessoNegado);
        using var db = fabrica.CreateDbContext();
        return CalcularCustoPorPorcao(db, ficha);
    }

    internal static Resultado<EstimativaFichaTecnica> CalcularCustoPorPorcao(VarthexComandaDbContext db, FichaTecnicaProduto ficha)
    {
        if (ficha.Validar() is string erro) return Resultado<EstimativaFichaTecnica>.Falha(erro);
        var ids = ficha.Ingredientes.Select(i => i.InsumoId).Distinct().ToArray();
        var insumos = db.Set<InsumoRegistro>().AsNoTracking().Where(i => ids.Contains(i.Id)).ToDictionary(i => i.Id);
        try
        {
            decimal custo = 0;
            foreach (var ingrediente in ficha.Ingredientes)
            {
                if (!insumos.TryGetValue(ingrediente.InsumoId, out var insumo))
                    return Resultado<EstimativaFichaTecnica>.Falha("Um ingrediente da ficha não existe mais no estoque.");
                if (insumo.UnidadeBase != UnidadeInsumoConversao.Base(ingrediente.Unidade))
                    return Resultado<EstimativaFichaTecnica>.Falha($"A unidade de {insumo.Nome} não é compatível com o estoque.");
                var quantidade = UnidadeInsumoConversao.ParaBase(ingrediente.Quantidade, ingrediente.Unidade);
                custo += quantidade / (ingrediente.Aproveitamento / 100m) * insumo.CustoMedioCentavos;
            }

            var centavos = custo / ficha.Porcoes;
            if (centavos > long.MaxValue)
                return Resultado<EstimativaFichaTecnica>.Falha("O custo por porção supera o limite suportado pelo cadastro.");
            return Resultado<EstimativaFichaTecnica>.Ok(new(centavos));
        }
        catch (OverflowException)
        {
            return Resultado<EstimativaFichaTecnica>.Falha("O custo por porção supera o limite suportado pelo cadastro.");
        }
    }

    private bool EstaAutorizado() => autorizar?.Invoke() == true;

    private static string Chave(string nome) => nome.ToUpperInvariant();
}

internal sealed class InsumoRegistro
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string NomeChave { get; set; } = "";
    public UnidadeInsumo UnidadeBase { get; set; }
    public decimal Saldo { get; set; }
    public decimal CustoMedioCentavos { get; set; }
}

internal sealed class CompraInsumoRegistro
{
    public Guid Id { get; set; }
    public int InsumoId { get; set; }
    public InsumoRegistro Insumo { get; set; } = null!;
    public int? InsumoSolicitadoId { get; set; }
    public string Nome { get; set; } = "";
    public decimal Quantidade { get; set; }
    public UnidadeInsumo Unidade { get; set; }
    public long TotalCentavos { get; set; }
    public DateTime RegistradaEm { get; set; }

    public CompraInsumo Resumo() => new(Id, InsumoId, Nome, Quantidade, Unidade, TotalCentavos, RegistradaEm);
}
