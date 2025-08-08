Imports System.Data.SQLite

Public Class FomListar
    Private Sub FomListar_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Formtrabajo.Show() ' Abre el formulario principal
        Me.Close() ' Cierra el formulario actual 
    End Sub

    Private Sub BtnAlta_Click(sender As Object, e As EventArgs) Handles BtnAlta.Click
        Dim connectionString As String = "Data Source=bd_taller.db;Version=3;"
        Dim patente As String = TextBox1.Text.Trim()

        If patente = "" Then
            MessageBox.Show("Por favor ingrese una patente.")
            Exit Sub
        End If

        Try
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()

                Dim query As String = "SELECT marca, modelo, trabajo_realizado FROM motos WHERE patente = @patente"
                Using cmd As New SQLiteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@patente", patente)

                    Using reader As SQLiteDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            TextBox2.Text = reader("marca").ToString()
                            TextBox3.Text = reader("modelo").ToString()
                            TextBox4.Text = reader("trabajo_realizado").ToString()
                        Else
                            MessageBox.Show("No se encontró una moto con esa patente.")
                            TextBox2.Clear()
                            TextBox3.Clear()
                            TextBox4.Clear()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al acceder a la base de datos: " & ex.Message)
        End Try
    End Sub
End Class