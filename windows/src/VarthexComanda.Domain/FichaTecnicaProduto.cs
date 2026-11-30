namespace VarthexComanda.Domain;

public enum UnidadeInsumo
{
    Grama = 1,
    Quilograma = 2,
    Mililitro = 3,
    Litro = 4,
    Unidade = 5
}

public static class UnidadeInsumoConversao
{
    public static UnidadeInsumo Base(UnidadeInsumo unidade) => unidade switch
    {
        UnidadeInsumo.Quilograma or UnidadeInsumo.Grama => UnidadeInsumo.Grama,
        UnidadeInsumo.Litro or UnidadeInsumo.Mililitro => UnidadeInsumo.Mililitro,
        UnidadeInsumo.Unidade => UnidadeInsumo.Unidade,
        _ => throw new ArgumentOutOfRangeException(nameof(unidade), "Selecione uma unidade válida.")
    };

    public static decimal ParaBase(decimal quantidade, UnidadeInsumo unidade)
    {
        _ = Base(unidade);
        return unidade is UnidadeInsumo.Quilograma or UnidadeInsumo.Litro ? quantidade * 1000m : quantidade;
    }
}

public sealed record IngredienteFichaTecnica(int InsumoId, decimal Quantidade, UnidadeInsumo Unidade, decimal Aproveitamento = 100m);

public sealed record FichaTecnicaProduto(int Porcoes, IReadOnlyList<IngredienteFichaTecnica> Ingredientes)
{
    public string? Validar()
    {
        if (Porcoes is < 1 or > 100_000) return "Informe de 1 a 100.000 porções.";
        if (Ingredientes is null || Ingredientes.Count is < 1 or > 100)
            return "A ficha deve conter de 1 a 100 ingredientes.";
        foreach (var item in Ingredientes)
        {
            if (item is null || item.InsumoId <= 0 || !Enum.IsDefined(item.Unidade))
                return "Selecione um insumo e uma unidade válidos para cada ingrediente.";
            if (item.Quantidade is < 0.000001m or > 1_000_000_000m || decimal.Round(item.Quantidade, 6) != item.Quantidade)
                return "Informe uma quantidade positiva com até seis casas decimais.";
            if (item.Aproveitamento is < 0.01m or > 100m || decimal.Round(item.Aproveitamento, 2) != item.Aproveitamento)
                return "Informe um aproveitamento entre 0,01% e 100%, com até duas casas decimais.";
        }

        return null;
    }
}
