' Legado VB.NET (exemplo representativo): regra de negocio dentro do formulario,
' acesso a dados acoplado a tela, sem testes e com numeros magicos.
Public Class frmPedido
    Private Sub btnSalvar_Click(sender As Object, e As EventArgs) Handles btnSalvar.Click
        Dim total As Decimal = 0
        For Each linha As DataGridViewRow In dgvItens.Rows
            total += CDec(linha.Cells("Preco").Value) * CInt(linha.Cells("Qtd").Value)
        Next
        If total > 1000 Then total = total * 0.9D          ' desconto escondido na tela
        Dim frete As Decimal = If(total > 500, 0, 49.9D)  ' regra de frete duplicada em 3 telas
        Using cmd As New SqlCommand("INSERT INTO Pedidos VALUES (@t,@f)", conexaoGlobal)
            cmd.Parameters.AddWithValue("@t", total + frete)
            cmd.Parameters.AddWithValue("@f", frete)
            cmd.ExecuteNonQuery()
        End Using
        MsgBox("Pedido salvo: " & (total + frete).ToString("C"))
    End Sub
End Class
