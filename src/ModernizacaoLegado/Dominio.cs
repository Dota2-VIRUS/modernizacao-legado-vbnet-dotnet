namespace ModernizacaoLegado;

/// <summary>Item de pedido. Regra antes espalhada nas telas VB.NET.</summary>
public sealed record ItemPedido(string Produto, decimal PrecoUnitario, int Quantidade)
{
    public decimal Subtotal => PrecoUnitario * Quantidade;
}

/// <summary>Pedido com regras de desconto e frete centralizadas e testaveis.</summary>
public sealed class Pedido
{
    private readonly List<ItemPedido> _itens = new();
    public IReadOnlyList<ItemPedido> Itens => _itens;
    public decimal Subtotal => _itens.Sum(i => i.Subtotal);

    // Antes: "If total > 1000 Then total * 0.9" dentro do clique do botao.
    public decimal Desconto => Subtotal > 1000m ? Subtotal * 0.10m : 0m;

    // Antes: regra de frete duplicada em tres formularios.
    public decimal Frete => Subtotal - Desconto > 500m ? 0m : 49.90m;

    public decimal Total => Subtotal - Desconto + Frete;

    public void Adicionar(ItemPedido item)
    {
        if (item.Quantidade <= 0) throw new ArgumentException("Quantidade deve ser positiva.");
        if (item.PrecoUnitario < 0) throw new ArgumentException("Preco nao pode ser negativo.");
        _itens.Add(item);
    }
}
