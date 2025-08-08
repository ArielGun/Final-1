Imports System.Data.SQLite
Public Class Registrar_moto
    Private Sub Registrar_moto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lvMotos.View = View.Details
        lvMotos.Columns.Clear()
        lvMotos.Columns.Add("Patente", 100)
        lvMotos.Columns.Add("Marca", 100)
        lvMotos.Columns.Add("Modelo", 100)
        lvMotos.Columns.Add("Año", 60)
    End Sub

    Private Sub ListView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvMotos.SelectedIndexChanged
        Dim patente As String = TxtPatente.Text.Trim()
        Dim marca As String = TxtMarca.Text.Trim()
        Dim modelo As String = TxtModelo.Text.Trim()
        Dim año As String = TxtModelo.Text.Trim()

        ' Validación básica (podés mejorarla)
        If patente = "" Or marca = "" Or modelo = "" Or año = "" Then
            MessageBox.Show("Por favor, completá todos los campos.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Crear un nuevo item para el ListView
        Dim item As New ListViewItem(patente)
        item.SubItems.Add(marca)
        item.SubItems.Add(modelo)
        item.SubItems.Add(año)

        ' Agregar al ListView
        lvMotos.Items.Add(item)

        ' Limpiar campos


        TxtPatente.Focus()
    End Sub

    Private Sub BtnRegistar_Click(sender As Object, e As EventArgs) Handles BtnRegistar.Click
        ConectarBD()

        Dim patente As String = TxtPatente.Text.Trim()
        Dim marca As String = TxtMarca.Text.Trim()
        Dim modelo As String = TxtModelo.Text.Trim()

        If patente = "" Or marca = "" Or modelo = "" Then
            MessageBox.Show("Por favor, completá todos los campos.")
            Exit Sub
        End If

        Dim comando As New SQLiteCommand("INSERT INTO Motos (patente, marca, modelo, año) VALUES (@patente, @marca, @modelo, @año)", conexion)
        comando.Parameters.AddWithValue("@patente", patente)
        comando.Parameters.AddWithValue("@marca", marca)
        comando.Parameters.AddWithValue("@modelo", modelo)

        Try
            comando.ExecuteNonQuery()
            MessageBox.Show("Moto registrada correctamente.")
        Catch ex As Exception
            MessageBox.Show("Error al guardar la moto: " & ex.Message)
        End Try

        conexion.Close()
    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Dim frmTrabajo As New Formtrabajo()
        frmTrabajo.Show()

        ' Cerrar el formulario actual
        Me.Close()
    End Sub
End Class