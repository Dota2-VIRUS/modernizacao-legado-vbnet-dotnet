using ModernizacaoLegado;

var pedido = new Pedido();
pedido.Adicionar(new ItemPedido("Tecido algodao (rolo)", 420m, 3));
pedido.Adicionar(new ItemPedido("Linha industrial", 35m, 4));

Console.WriteLine($"Subtotal: {pedido.Subtotal:C}");
Console.WriteLine($"Desconto: {pedido.Desconto:C}");
Console.WriteLine($"Frete:    {pedido.Frete:C}");
Console.WriteLine($"Total:    {pedido.Total:C}");
