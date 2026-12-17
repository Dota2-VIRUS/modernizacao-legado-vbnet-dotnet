// Testes executaveis sem dependencia externa: dotnet run --project tests
using ModernizacaoLegado;

int falhas = 0;
void Verificar(string nome, bool condicao)
{
    Console.WriteLine($"{(condicao ? "OK  " : "FALHA")} {nome}");
    if (!condicao) falhas++;
}

var pequeno = new Pedido();
pequeno.Adicionar(new ItemPedido("Item", 100m, 1));
Verificar("sem desconto ate 1000", pequeno.Desconto == 0m);
Verificar("frete cobrado ate 500", pequeno.Frete == 49.90m);
Verificar("total pequeno", pequeno.Total == 149.90m);

var grande = new Pedido();
grande.Adicionar(new ItemPedido("Item", 420m, 3));
Verificar("desconto 10% acima de 1000", grande.Desconto == 126m);
Verificar("frete gratis acima de 500 pos-desconto", grande.Frete == 0m);
Verificar("total grande", grande.Total == 1134m);

try { new Pedido().Adicionar(new ItemPedido("X", 10m, 0)); Verificar("quantidade invalida rejeitada", false); }
catch (ArgumentException) { Verificar("quantidade invalida rejeitada", true); }

Console.WriteLine(falhas == 0 ? "Todos os testes passaram." : $"{falhas} teste(s) falharam.");
return falhas;
