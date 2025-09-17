<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Inicio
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
        Me.components = New System.ComponentModel.Container()
        Dim IdUsuarioLabel As System.Windows.Forms.Label
        Dim ContrasenaLabel As System.Windows.Forms.Label
        Dim RolusuarioLabel As System.Windows.Forms.Label
        Me.txtbuser = New System.Windows.Forms.TextBox()
        Me.txtbpass = New System.Windows.Forms.TextBox()
        Me.LabelUser = New System.Windows.Forms.Label()
        Me.LabelPass = New System.Windows.Forms.Label()
        Me.btningresar = New System.Windows.Forms.Button()
        Me.OasisdbDataSet1 = New OasisSoft.oasisdbDataSet1()
        Me.UsuariosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.UsuariosTableAdapter = New OasisSoft.oasisdbDataSet1TableAdapters.usuariosTableAdapter()
        Me.TableAdapterManager = New OasisSoft.oasisdbDataSet1TableAdapters.TableAdapterManager()
        Me.IdUsuarioTextBox = New System.Windows.Forms.TextBox()
        Me.ContrasenaTextBox = New System.Windows.Forms.TextBox()
        Me.RolusuarioTextBox = New System.Windows.Forms.TextBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        IdUsuarioLabel = New System.Windows.Forms.Label()
        ContrasenaLabel = New System.Windows.Forms.Label()
        RolusuarioLabel = New System.Windows.Forms.Label()
        CType(Me.OasisdbDataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UsuariosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'IdUsuarioLabel
        '
        IdUsuarioLabel.AutoSize = True
        IdUsuarioLabel.Location = New System.Drawing.Point(121, 33)
        IdUsuarioLabel.Name = "IdUsuarioLabel"
        IdUsuarioLabel.Size = New System.Drawing.Size(58, 13)
        IdUsuarioLabel.TabIndex = 7
        IdUsuarioLabel.Text = "Id Usuario:"
        '
        'ContrasenaLabel
        '
        ContrasenaLabel.AutoSize = True
        ContrasenaLabel.Location = New System.Drawing.Point(121, 73)
        ContrasenaLabel.Name = "ContrasenaLabel"
        ContrasenaLabel.Size = New System.Drawing.Size(63, 13)
        ContrasenaLabel.TabIndex = 9
        ContrasenaLabel.Text = "contrasena:"
        '
        'RolusuarioLabel
        '
        RolusuarioLabel.AutoSize = True
        RolusuarioLabel.Location = New System.Drawing.Point(125, 105)
        RolusuarioLabel.Name = "RolusuarioLabel"
        RolusuarioLabel.Size = New System.Drawing.Size(55, 13)
        RolusuarioLabel.TabIndex = 11
        RolusuarioLabel.Text = "rolusuario:"
        '
        'txtbuser
        '
        Me.txtbuser.BackColor = System.Drawing.Color.Goldenrod
        Me.txtbuser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtbuser.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtbuser.Location = New System.Drawing.Point(84, 243)
        Me.txtbuser.MaxLength = 50
        Me.txtbuser.Multiline = True
        Me.txtbuser.Name = "txtbuser"
        Me.txtbuser.Size = New System.Drawing.Size(137, 25)
        Me.txtbuser.TabIndex = 0
        Me.txtbuser.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtbpass
        '
        Me.txtbpass.BackColor = System.Drawing.Color.Goldenrod
        Me.txtbpass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtbpass.Location = New System.Drawing.Point(84, 289)
        Me.txtbpass.MaxLength = 50
        Me.txtbpass.Multiline = True
        Me.txtbpass.Name = "txtbpass"
        Me.txtbpass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtbpass.Size = New System.Drawing.Size(137, 26)
        Me.txtbpass.TabIndex = 1
        Me.txtbpass.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'LabelUser
        '
        Me.LabelUser.AutoSize = True
        Me.LabelUser.Font = New System.Drawing.Font("Book Antiqua", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelUser.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LabelUser.Location = New System.Drawing.Point(119, 220)
        Me.LabelUser.Name = "LabelUser"
        Me.LabelUser.Size = New System.Drawing.Size(66, 20)
        Me.LabelUser.TabIndex = 2
        Me.LabelUser.Text = "Usuario"
        '
        'LabelPass
        '
        Me.LabelPass.AutoSize = True
        Me.LabelPass.BackColor = System.Drawing.Color.Transparent
        Me.LabelPass.Font = New System.Drawing.Font("Book Antiqua", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelPass.ForeColor = System.Drawing.SystemColors.WindowText
        Me.LabelPass.Location = New System.Drawing.Point(108, 269)
        Me.LabelPass.Name = "LabelPass"
        Me.LabelPass.Size = New System.Drawing.Size(89, 20)
        Me.LabelPass.TabIndex = 3
        Me.LabelPass.Text = "Contraseña"
        '
        'btningresar
        '
        Me.btningresar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btningresar.AutoSize = True
        Me.btningresar.BackColor = System.Drawing.Color.Goldenrod
        Me.btningresar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btningresar.Font = New System.Drawing.Font("Book Antiqua", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btningresar.ForeColor = System.Drawing.SystemColors.WindowText
        Me.btningresar.Location = New System.Drawing.Point(110, 332)
        Me.btningresar.Name = "btningresar"
        Me.btningresar.Size = New System.Drawing.Size(84, 59)
        Me.btningresar.TabIndex = 4
        Me.btningresar.Text = "Ingresar"
        Me.btningresar.UseVisualStyleBackColor = False
        '
        'OasisdbDataSet1
        '
        Me.OasisdbDataSet1.DataSetName = "oasisdbDataSet1"
        Me.OasisdbDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'UsuariosBindingSource
        '
        Me.UsuariosBindingSource.DataMember = "usuarios"
        Me.UsuariosBindingSource.DataSource = Me.OasisdbDataSet1
        '
        'UsuariosTableAdapter
        '
        Me.UsuariosTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.categoriaTableAdapter = Nothing
        Me.TableAdapterManager.clientesTableAdapter = Nothing
        Me.TableAdapterManager.comprasTableAdapter = Nothing
        Me.TableAdapterManager.MediosPagosTableAdapter = Nothing
        Me.TableAdapterManager.productosTableAdapter = Nothing
        Me.TableAdapterManager.proveedoresTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = OasisSoft.oasisdbDataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.usuariosTableAdapter = Me.UsuariosTableAdapter
        Me.TableAdapterManager.ventasTableAdapter = Nothing
        '
        'IdUsuarioTextBox
        '
        Me.IdUsuarioTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UsuariosBindingSource, "IdUsuario", True))
        Me.IdUsuarioTextBox.Location = New System.Drawing.Point(94, 50)
        Me.IdUsuarioTextBox.Name = "IdUsuarioTextBox"
        Me.IdUsuarioTextBox.Size = New System.Drawing.Size(100, 20)
        Me.IdUsuarioTextBox.TabIndex = 8
        '
        'ContrasenaTextBox
        '
        Me.ContrasenaTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UsuariosBindingSource, "contrasena", True))
        Me.ContrasenaTextBox.Location = New System.Drawing.Point(102, 82)
        Me.ContrasenaTextBox.Name = "ContrasenaTextBox"
        Me.ContrasenaTextBox.Size = New System.Drawing.Size(100, 20)
        Me.ContrasenaTextBox.TabIndex = 10
        '
        'RolusuarioTextBox
        '
        Me.RolusuarioTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.UsuariosBindingSource, "rolusuario", True))
        Me.RolusuarioTextBox.Location = New System.Drawing.Point(102, 120)
        Me.RolusuarioTextBox.Name = "RolusuarioTextBox"
        Me.RolusuarioTextBox.Size = New System.Drawing.Size(100, 20)
        Me.RolusuarioTextBox.TabIndex = 12
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.PictureBox1.ErrorImage = Nothing
        Me.PictureBox1.Image = Global.OasisSoft.My.Resources.Resources.Fondo
        Me.PictureBox1.Location = New System.Drawing.Point(65, 27)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(174, 177)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 5
        Me.PictureBox1.TabStop = False
        '
        'Inicio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DimGray
        Me.ClientSize = New System.Drawing.Size(304, 411)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(RolusuarioLabel)
        Me.Controls.Add(Me.RolusuarioTextBox)
        Me.Controls.Add(ContrasenaLabel)
        Me.Controls.Add(Me.ContrasenaTextBox)
        Me.Controls.Add(IdUsuarioLabel)
        Me.Controls.Add(Me.IdUsuarioTextBox)
        Me.Controls.Add(Me.btningresar)
        Me.Controls.Add(Me.LabelPass)
        Me.Controls.Add(Me.LabelUser)
        Me.Controls.Add(Me.txtbpass)
        Me.Controls.Add(Me.txtbuser)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(320, 450)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(320, 450)
        Me.Name = "Inicio"
        Me.Text = "Iniciar Sesion"
        CType(Me.OasisdbDataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UsuariosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtbuser As System.Windows.Forms.TextBox
    Friend WithEvents txtbpass As System.Windows.Forms.TextBox
    Friend WithEvents LabelUser As System.Windows.Forms.Label
    Friend WithEvents LabelPass As System.Windows.Forms.Label
    Friend WithEvents btningresar As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents OasisdbDataSet1 As OasisSoft.oasisdbDataSet1
    Friend WithEvents UsuariosBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents UsuariosTableAdapter As OasisSoft.oasisdbDataSet1TableAdapters.usuariosTableAdapter
    Friend WithEvents TableAdapterManager As OasisSoft.oasisdbDataSet1TableAdapters.TableAdapterManager

    Private Sub UsuariosBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Inicio_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub
    Friend WithEvents IdUsuarioTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ContrasenaTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RolusuarioTextBox As System.Windows.Forms.TextBox

    Private Sub btningresar_Click(sender As Object, e As EventArgs) Handles btningresar.Click

        '-----------------> ********** comparamos datos de textbox con base de datos para obtener usuarios validos

        If txtbuser.Text <> "" And txtbpass.Text <> "" Then
            Me.UsuariosTableAdapter.FillByusuario(Me.OasisdbDataSet1.usuarios, txtbuser.Text)
            If txtbpass.Text = ContrasenaTextBox.Text Then
                idUser = IdUsuarioTextBox.Text
                rolusuario = RolusuarioTextBox.Text
                txtbuser.Text = "" : txtbpass.Text = ""
                Oasis_Drugstore.Show()
            End If

        End If
    End Sub
End Class
