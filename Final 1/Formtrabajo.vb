Imports System.Data.SQLite

Public Class Formtrabajo
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Me.Close()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim frmRegistrarMoto As New Registrar_moto()
        frmRegistrarMoto.ShowDialog()
        Me.Hide()
    End Sub


    Private Sub btnPatentes_Click(sender As Object, e As EventArgs) Handles btnPatentes.Click
        FormPatentes.Show()
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FomListar.Show() ' Abre el formulario de listado
    End Sub

    Private Sub Formtrabajo_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class