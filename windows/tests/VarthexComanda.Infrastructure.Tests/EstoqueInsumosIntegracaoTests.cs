using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using VarthexComanda.Application.Abstractions;
using VarthexComanda.Application.Estoque;
using VarthexComanda.Domain;
using VarthexComanda.Infrastructure.Persistence.Catalogo;
using VarthexComanda.Infrastructure.Persistence.Estoque;
using VarthexComanda.Infrastructure.Tests.Homologacao;

namespace VarthexComanda.Infrastructure.Tests;

public class EstoqueInsumosIntegracaoTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CompraFichaEProdutoFuncionamEmInstalacaoNovaEEmUpgrade(bool atualizar)
    {
        using var banco = new BancoDeHomologacao(migrar: !atualizar);
        if (atualizar)
        {
            using var contexto = banco.Fabrica.CreateDbContext();
            contexto.GetService<IMigrator>().Migrate("20261029190000_AddTipoPedido");
            contexto.Database.ExecuteSqlRaw("INSERT INTO configuracao (chave, valor, atualizado_em) VALUES ('teste.preexistente','preservado','2026-11-01');");
            contexto.Database.Migrate();
            Assert.Equal("preservado", contexto.Database.SqlQueryRaw<string>("SELECT valor AS Value FROM configuracao WHERE chave='teste.preexistente'").Single());
        }

        var estoque = new EfEstoqueInsumos(banco.Fabrica, new Relogio(), () => true);
        var primeira = new EntradaInsumo(Guid.NewGuid(), null, "Frango", 2, UnidadeInsumo.Quilograma, 4000);
        var registro = estoque.RegistrarCompra(primeira);
        Assert.True(registro.Sucesso);
        Assert.True(estoque.RegistrarCompra(primeira).Sucesso);
        Assert.False(estoque.RegistrarCompra(primeira with { TotalCentavos = 4100 }).Sucesso);
        var id = registro.Valor!.InsumoId;
        Assert.Equal(2000m, Assert.Single(estoque.Listar()).Saldo);
        Assert.True(estoque.RegistrarCompra(new(Guid.NewGuid(), id, "Frango", 3, UnidadeInsumo.Quilograma, 7500)).Sucesso);
        Assert.Equal(2, estoque.ListarCompras().Count);
        var insumo = Assert.Single(estoque.Listar());
        Assert.Equal(5000m, insumo.Saldo);
        Assert.Equal(2.3m, insumo.CustoMedioCentavos);

        var ficha = new FichaTecnicaProduto(1, [new(id, 300, UnidadeInsumo.Grama)]);
        Assert.Equal(690m, estoque.CalcularCustoPorPorcao(ficha).Valor!.Centavos);
        var produto = banco.CriarProduto("Frango grelhado", 2900);
        var produtos = new EfProdutoRepository(banco.Fabrica);
        produto.FichaTecnica = ficha;
        produtos.Salvar(produto);
        var salvo = produtos.BuscarPorId(produto.Id)!;
        Assert.Equal(690, salvo.CustoCentavos);
        Assert.Equal(2900, salvo.PrecoCentavos);
        Assert.Equal(ficha.Ingredientes[0], Assert.Single(salvo.FichaTecnica!.Ingredientes));
        Assert.Equal(5000m, Assert.Single(estoque.Listar()).Saldo);

        salvo.FichaTecnica = new(1, [new(id, 1, UnidadeInsumo.Litro)]);
        Assert.Throws<FichaTecnicaInvalidaException>(() => produtos.Salvar(salvo));
        Assert.Equal(690, produtos.BuscarPorId(produto.Id)!.CustoCentavos);
    }

    [Fact]
    public void EstoqueNegaConsultaECompraSemPermissao()
    {
        using var banco = new BancoDeHomologacao();
        var estoque = new EfEstoqueInsumos(banco.Fabrica, new Relogio(), () => false);
        Assert.Throws<UnauthorizedAccessException>(() => estoque.Listar());
        Assert.False(estoque.RegistrarCompra(new(Guid.NewGuid(), null, "Frango", 1, UnidadeInsumo.Quilograma, 2000)).Sucesso);
        var gestor = new EfEstoqueInsumos(banco.Fabrica, new Relogio(), () => true);
        Assert.Empty(gestor.Listar());
    }

    private sealed class Relogio : IClock
    {
        public DateTime UtcNow => new(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc);
    }
}
