Imports System.Data.SQLite

Module ConexionBD
    Public conexion As SQLiteConnection

    Public Sub ConectarBD()
        ' Obtiene la ruta del ejecutable y concatena el archivo de la base de datos
        Dim basePath As String = Application.StartupPath
        Dim ruta As String = $"Data Source={System.IO.Path.Combine(basePath, "bd_taller.db")};Version=3;"

        conexion = New SQLiteConnection(ruta)

        Try
            conexion.Open()
            'MessageBox.Show("Conexión exitosa.")
        Catch ex As Exception
            MessageBox.Show("Error al conectar a la base de datos: " & ex.Message)
        End Try


    End Sub

End Module
