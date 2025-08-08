Imports System.Data.SQLite

Public Class FormPatentes
    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click
        If TxtPatente.Text.Trim() = "" Then
            MessageBox.Show("Ingrese una patente para buscar.")
            Exit Sub
        End If

        ' Comando para verificar si existe la patente
        Dim cmd As New SQLiteCommand("SELECT COUNT(*) FROM Motos WHERE Patente=@patente", conexion)
        cmd.Parameters.AddWithValue("@patente", TxtPatente.Text.Trim())

        Dim existe As Integer = Convert.ToInt32(cmd.ExecuteScalar())

        If existe > 0 Then
            MessageBox.Show("La patente ya está registrada en la base de datos.")
        Else
            MessageBox.Show("La patente no existe. Puede registrarla.")
        End If
    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Formtrabajo.Show() ' Abre el formulario principal
        Me.Close() ' Cierra el formulario actual (FormPatentes)
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class