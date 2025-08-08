<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Registrar_moto
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lvMotos = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.TxtPatente = New System.Windows.Forms.TextBox()
        Me.TxtMarca = New System.Windows.Forms.TextBox()
        Me.TxtModelo = New System.Windows.Forms.TextBox()
        Me.BtnRegistar = New System.Windows.Forms.Button()
        Me.BtnVolver = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label1.Font = New System.Drawing.Font("Arial Rounded MT Bold", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(370, 39)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(204, 24)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "REGISTRAR MOTO"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(317, 145)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(40, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Marca:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(312, 184)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(45, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Modelo:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(310, 109)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(47, 13)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Patente:"
        '
        'lvMotos
        '
        Me.lvMotos.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3})
        Me.lvMotos.HideSelection = False
        Me.lvMotos.Location = New System.Drawing.Point(298, 261)
        Me.lvMotos.Name = "lvMotos"
        Me.lvMotos.Size = New System.Drawing.Size(268, 111)
        Me.lvMotos.TabIndex = 4
        Me.lvMotos.UseCompatibleStateImageBehavior = False
        Me.lvMotos.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "Patente"
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "Marca"
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "Modelo"
        '
        'TxtPatente
        '
        Me.TxtPatente.Cursor = System.Windows.Forms.Cursors.Hand
        Me.TxtPatente.Location = New System.Drawing.Point(373, 106)
        Me.TxtPatente.Name = "TxtPatente"
        Me.TxtPatente.Size = New System.Drawing.Size(118, 20)
        Me.TxtPatente.TabIndex = 5
        '
        'TxtMarca
        '
        Me.TxtMarca.Cursor = System.Windows.Forms.Cursors.Hand
        Me.TxtMarca.Location = New System.Drawing.Point(373, 142)
        Me.TxtMarca.Name = "TxtMarca"
        Me.TxtMarca.Size = New System.Drawing.Size(118, 20)
        Me.TxtMarca.TabIndex = 6
        '
        'TxtModelo
        '
        Me.TxtModelo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.TxtModelo.Location = New System.Drawing.Point(373, 181)
        Me.TxtModelo.Name = "TxtModelo"
        Me.TxtModelo.Size = New System.Drawing.Size(118, 20)
        Me.TxtModelo.TabIndex = 7
        '
        'BtnRegistar
        '
        Me.BtnRegistar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnRegistar.Location = New System.Drawing.Point(554, 104)
        Me.BtnRegistar.Name = "BtnRegistar"
        Me.BtnRegistar.Size = New System.Drawing.Size(121, 38)
        Me.BtnRegistar.TabIndex = 8
        Me.BtnRegistar.Text = "Registar"
        Me.BtnRegistar.UseVisualStyleBackColor = True
        '
        'BtnVolver
        '
        Me.BtnVolver.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnVolver.Location = New System.Drawing.Point(554, 163)
        Me.BtnVolver.Name = "BtnVolver"
        Me.BtnVolver.Size = New System.Drawing.Size(121, 38)
        Me.BtnVolver.TabIndex = 9
        Me.BtnVolver.Text = "Volver"
        Me.BtnVolver.UseVisualStyleBackColor = True
        '
        'Registrar_moto
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gray
        Me.ClientSize = New System.Drawing.Size(928, 473)
        Me.Controls.Add(Me.BtnVolver)
        Me.Controls.Add(Me.BtnRegistar)
        Me.Controls.Add(Me.TxtModelo)
        Me.Controls.Add(Me.TxtMarca)
        Me.Controls.Add(Me.TxtPatente)
        Me.Controls.Add(Me.lvMotos)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Registrar_moto"
        Me.Text = "Registrar_moto"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lvMotos As ListView
    Friend WithEvents TxtPatente As TextBox
    Friend WithEvents TxtMarca As TextBox
    Friend WithEvents TxtModelo As TextBox
    Friend WithEvents BtnRegistar As Button
    Friend WithEvents BtnVolver As Button
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
End Class
