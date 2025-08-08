Public Class Form1
    Private Sub BtnIngresar_Click(sender As Object, e As EventArgs) Handles BtnIngresar.Click
        Dim usuario As String = TxtUsuario.Text.Trim()
        Dim contrasena As String = TxtContraseña.Text.Trim()

        ' Verificación simple (podés cambiar esto por validación con base de datos si querés)
        If usuario = "admin" And contrasena = "1234" Then
            ' Abrir el formulario principal (FormTrabajo)
            Dim formTrabajo As New Formtrabajo()
            formTrabajo.Show()

            ' Ocultar el formulario actual (Form1)
            Me.Hide()
        Else
            MessageBox.Show("Usuario o contraseña incorrectos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub TxtContraseña_TextChanged(sender As Object, e As EventArgs) Handles TxtContraseña.TextChanged
        TxtContraseña.UseSystemPasswordChar = True
    End Sub
End Class
