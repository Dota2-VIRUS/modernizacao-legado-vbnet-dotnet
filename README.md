# Modernizacao de Legado: VB.NET -> .NET moderno

Exemplo de portfolio de **Antonio Dhionatan Rodrigues Medeiros** — desenvolvedor de sistemas
(React, Angular, C#/.NET, PHP/Laravel), com atuacao em sustentacao e modernizacao de sistemas legados.

## O problema

Sistema legado em VB.NET onde a regra de negocio mora dentro do formulario:
desconto escondido no clique do botao, regra de frete duplicada em tres telas,
acesso a dados acoplado a interface e nenhum teste. Cada alteracao vira risco.

## Antes / Depois

| Antes (VB.NET) | Depois (.NET moderno) |
|---|---|
| Regra no `btnSalvar_Click` | Dominio isolado (`Pedido`, `ItemPedido`) |
| Numeros magicos na tela | Regras nomeadas: `Desconto`, `Frete`, `Total` |
| Frete duplicado em 3 formularios | Uma unica implementacao testada |
| Sem testes | Testes executaveis cobrindo as regras |

Veja o legado em [`legado-vbnet/frmPedido.vb`](legado-vbnet/frmPedido.vb) e a versao
moderna em [`src/ModernizacaoLegado/Dominio.cs`](src/ModernizacaoLegado/Dominio.cs).

## Arquitetura e decisoes

- **Migracao em etapas, sem big bang:** primeiro extrair a regra de negocio para um
  dominio testavel; a tela antiga continua funcionando enquanto a nova nasce.
- **Dominio sem dependencia de UI/banco:** a mesma regra serve API, tela web ou batch.
- **Validacao na borda do dominio:** quantidade/preco invalidos sao rejeitados na origem,
  nao na tela.
- Target `net8.0` neste exemplo para rodar em qualquer ambiente; em producao o alvo
  e a versao LTS mais recente (.NET 10).

## Como rodar

```bash
dotnet run --project src/ModernizacaoLegado
dotnet run --project tests   # testes das regras de desconto/frete
```
