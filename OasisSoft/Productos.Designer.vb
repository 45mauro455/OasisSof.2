<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Productos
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
        Dim IdProductoLabel As System.Windows.Forms.Label
        Dim IdProductoLabel1 As System.Windows.Forms.Label
        Dim CodigoLabel As System.Windows.Forms.Label
        Dim NombreLabel As System.Windows.Forms.Label
        Dim DetalleLabel As System.Windows.Forms.Label
        Dim CategoriaIdLabel As System.Windows.Forms.Label
        Dim PrecioLabel As System.Windows.Forms.Label
        Dim ProveedorIdLabel As System.Windows.Forms.Label
        Dim CodigoBarraLabel As System.Windows.Forms.Label
        Me.ProductosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.btneliminar = New System.Windows.Forms.Button()
        Me.btnguardar = New System.Windows.Forms.Button()
        Me.btncancelar = New System.Windows.Forms.Button()
        Me.btnnuevo = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.ProductosDataGridView = New System.Windows.Forms.DataGridView()
        Me.IdProductoTextBox = New System.Windows.Forms.TextBox()
        Me.CodigoTextBox = New System.Windows.Forms.TextBox()
        Me.NombreTextBox = New System.Windows.Forms.TextBox()
        Me.DetalleTextBox = New System.Windows.Forms.TextBox()
        Me.CategoriaIdComboBox = New System.Windows.Forms.ComboBox()
        Me.PrecioTextBox = New System.Windows.Forms.TextBox()
        Me.ProveedorIdComboBox = New System.Windows.Forms.ComboBox()
        Me.CodigoBarraTextBox = New System.Windows.Forms.TextBox()
        Me.TextBprod = New System.Windows.Forms.TextBox()
        Me.Btnsearchprod = New System.Windows.Forms.Button()
        Me.ProductosBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.OasisdbDataSet1 = New OasisSoft.oasisdbDataSet1()
        Me.ProductosTableAdapter1 = New OasisSoft.oasisdbDataSet1TableAdapters.productosTableAdapter()
        Me.TableAdapterManager1 = New OasisSoft.oasisdbDataSet1TableAdapters.TableAdapterManager()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        IdProductoLabel = New System.Windows.Forms.Label()
        IdProductoLabel1 = New System.Windows.Forms.Label()
        CodigoLabel = New System.Windows.Forms.Label()
        NombreLabel = New System.Windows.Forms.Label()
        DetalleLabel = New System.Windows.Forms.Label()
        CategoriaIdLabel = New System.Windows.Forms.Label()
        PrecioLabel = New System.Windows.Forms.Label()
        ProveedorIdLabel = New System.Windows.Forms.Label()
        CodigoBarraLabel = New System.Windows.Forms.Label()
        CType(Me.ProductosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductosDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductosBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OasisdbDataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'IdProductoLabel
        '
        IdProductoLabel.AutoSize = True
        IdProductoLabel.Location = New System.Drawing.Point(783, 58)
        IdProductoLabel.Name = "IdProductoLabel"
        IdProductoLabel.Size = New System.Drawing.Size(0, 13)
        IdProductoLabel.TabIndex = 6
        '
        'IdProductoLabel1
        '
        IdProductoLabel1.AutoSize = True
        IdProductoLabel1.Location = New System.Drawing.Point(747, 61)
        IdProductoLabel1.Name = "IdProductoLabel1"
        IdProductoLabel1.Size = New System.Drawing.Size(0, 13)
        IdProductoLabel1.TabIndex = 24
        '
        'CodigoLabel
        '
        CodigoLabel.AutoSize = True
        CodigoLabel.Location = New System.Drawing.Point(758, 61)
        CodigoLabel.Name = "CodigoLabel"
        CodigoLabel.Size = New System.Drawing.Size(42, 13)
        CodigoLabel.TabIndex = 26
        CodigoLabel.Text = "codigo:"
        '
        'NombreLabel
        '
        NombreLabel.AutoSize = True
        NombreLabel.Location = New System.Drawing.Point(758, 90)
        NombreLabel.Name = "NombreLabel"
        NombreLabel.Size = New System.Drawing.Size(45, 13)
        NombreLabel.TabIndex = 28
        NombreLabel.Text = "nombre:"
        '
        'DetalleLabel
        '
        DetalleLabel.AutoSize = True
        DetalleLabel.Location = New System.Drawing.Point(758, 116)
        DetalleLabel.Name = "DetalleLabel"
        DetalleLabel.Size = New System.Drawing.Size(41, 13)
        DetalleLabel.TabIndex = 30
        DetalleLabel.Text = "detalle:"
        '
        'CategoriaIdLabel
        '
        CategoriaIdLabel.AutoSize = True
        CategoriaIdLabel.Location = New System.Drawing.Point(758, 142)
        CategoriaIdLabel.Name = "CategoriaIdLabel"
        CategoriaIdLabel.Size = New System.Drawing.Size(66, 13)
        CategoriaIdLabel.TabIndex = 32
        CategoriaIdLabel.Text = "categoria Id:"
        '
        'PrecioLabel
        '
        PrecioLabel.AutoSize = True
        PrecioLabel.Location = New System.Drawing.Point(758, 169)
        PrecioLabel.Name = "PrecioLabel"
        PrecioLabel.Size = New System.Drawing.Size(39, 13)
        PrecioLabel.TabIndex = 34
        PrecioLabel.Text = "precio:"
        '
        'ProveedorIdLabel
        '
        ProveedorIdLabel.AutoSize = True
        ProveedorIdLabel.Location = New System.Drawing.Point(758, 195)
        ProveedorIdLabel.Name = "ProveedorIdLabel"
        ProveedorIdLabel.Size = New System.Drawing.Size(70, 13)
        ProveedorIdLabel.TabIndex = 36
        ProveedorIdLabel.Text = "proveedor Id:"
        '
        'CodigoBarraLabel
        '
        CodigoBarraLabel.AutoSize = True
        CodigoBarraLabel.Location = New System.Drawing.Point(758, 222)
        CodigoBarraLabel.Name = "CodigoBarraLabel"
        CodigoBarraLabel.Size = New System.Drawing.Size(70, 13)
        CodigoBarraLabel.TabIndex = 38
        CodigoBarraLabel.Text = "codigo Barra:"
        '
        'ProductosBindingSource
        '
        Me.ProductosBindingSource.DataMember = "productos"
        '
        'btneliminar
        '
        Me.btneliminar.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.btneliminar.Image = Global.OasisSoft.My.Resources.Resources.Delete
        Me.btneliminar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btneliminar.Location = New System.Drawing.Point(423, 335)
        Me.btneliminar.Name = "btneliminar"
        Me.btneliminar.Size = New System.Drawing.Size(59, 53)
        Me.btneliminar.TabIndex = 5
        Me.btneliminar.Text = "Eliminar"
        Me.btneliminar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btneliminar.UseVisualStyleBackColor = True
        '
        'btnguardar
        '
        Me.btnguardar.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.btnguardar.Image = Global.OasisSoft.My.Resources.Resources.Save__
        Me.btnguardar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnguardar.Location = New System.Drawing.Point(553, 335)
        Me.btnguardar.Name = "btnguardar"
        Me.btnguardar.Size = New System.Drawing.Size(59, 53)
        Me.btnguardar.TabIndex = 4
        Me.btnguardar.Text = "Guardar"
        Me.btnguardar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnguardar.UseVisualStyleBackColor = True
        '
        'btncancelar
        '
        Me.btncancelar.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.btncancelar.Image = Global.OasisSoft.My.Resources.Resources.Cancel
        Me.btncancelar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btncancelar.Location = New System.Drawing.Point(680, 335)
        Me.btncancelar.Name = "btncancelar"
        Me.btncancelar.Size = New System.Drawing.Size(59, 53)
        Me.btncancelar.TabIndex = 3
        Me.btncancelar.Text = "Cancelar"
        Me.btncancelar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btncancelar.UseVisualStyleBackColor = True
        '
        'btnnuevo
        '
        Me.btnnuevo.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.btnnuevo.Image = Global.OasisSoft.My.Resources.Resources._New
        Me.btnnuevo.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnnuevo.Location = New System.Drawing.Point(299, 335)
        Me.btnnuevo.Name = "btnnuevo"
        Me.btnnuevo.Size = New System.Drawing.Size(59, 53)
        Me.btnnuevo.TabIndex = 2
        Me.btnnuevo.Text = "Nuevo"
        Me.btnnuevo.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnnuevo.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PictureBox1.Location = New System.Drawing.Point(514, 58)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(219, 220)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 24
        Me.PictureBox1.TabStop = False
        '
        'ProductosDataGridView
        '
        Me.ProductosDataGridView.AllowUserToAddRows = False
        Me.ProductosDataGridView.AllowUserToDeleteRows = False
        Me.ProductosDataGridView.AutoGenerateColumns = False
        Me.ProductosDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ProductosDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn10})
        Me.ProductosDataGridView.DataSource = Me.ProductosBindingSource1
        Me.ProductosDataGridView.Location = New System.Drawing.Point(12, 58)
        Me.ProductosDataGridView.Name = "ProductosDataGridView"
        Me.ProductosDataGridView.ReadOnly = True
        Me.ProductosDataGridView.RowHeadersVisible = False
        Me.ProductosDataGridView.Size = New System.Drawing.Size(479, 220)
        Me.ProductosDataGridView.TabIndex = 24
        '
        'IdProductoTextBox
        '
        Me.IdProductoTextBox.BackColor = System.Drawing.SystemColors.MenuBar
        Me.IdProductoTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.IdProductoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductosBindingSource1, "IdProducto", True))
        Me.IdProductoTextBox.ForeColor = System.Drawing.SystemColors.MenuBar
        Me.IdProductoTextBox.Location = New System.Drawing.Point(823, 258)
        Me.IdProductoTextBox.Name = "IdProductoTextBox"
        Me.IdProductoTextBox.Size = New System.Drawing.Size(121, 13)
        Me.IdProductoTextBox.TabIndex = 25
        '
        'CodigoTextBox
        '
        Me.CodigoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductosBindingSource1, "codigo", True))
        Me.CodigoTextBox.Location = New System.Drawing.Point(834, 58)
        Me.CodigoTextBox.Name = "CodigoTextBox"
        Me.CodigoTextBox.Size = New System.Drawing.Size(121, 20)
        Me.CodigoTextBox.TabIndex = 27
        '
        'NombreTextBox
        '
        Me.NombreTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductosBindingSource1, "nombre", True))
        Me.NombreTextBox.Location = New System.Drawing.Point(834, 87)
        Me.NombreTextBox.Name = "NombreTextBox"
        Me.NombreTextBox.Size = New System.Drawing.Size(121, 20)
        Me.NombreTextBox.TabIndex = 29
        '
        'DetalleTextBox
        '
        Me.DetalleTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductosBindingSource1, "detalle", True))
        Me.DetalleTextBox.Location = New System.Drawing.Point(834, 113)
        Me.DetalleTextBox.Name = "DetalleTextBox"
        Me.DetalleTextBox.Size = New System.Drawing.Size(121, 20)
        Me.DetalleTextBox.TabIndex = 31
        '
        'CategoriaIdComboBox
        '
        Me.CategoriaIdComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductosBindingSource1, "categoriaId", True))
        Me.CategoriaIdComboBox.FormattingEnabled = True
        Me.CategoriaIdComboBox.Location = New System.Drawing.Point(834, 139)
        Me.CategoriaIdComboBox.Name = "CategoriaIdComboBox"
        Me.CategoriaIdComboBox.Size = New System.Drawing.Size(121, 21)
        Me.CategoriaIdComboBox.TabIndex = 33
        '
        'PrecioTextBox
        '
        Me.PrecioTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductosBindingSource1, "precio", True))
        Me.PrecioTextBox.Location = New System.Drawing.Point(834, 166)
        Me.PrecioTextBox.Name = "PrecioTextBox"
        Me.PrecioTextBox.Size = New System.Drawing.Size(121, 20)
        Me.PrecioTextBox.TabIndex = 35
        '
        'ProveedorIdComboBox
        '
        Me.ProveedorIdComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductosBindingSource1, "proveedorId", True))
        Me.ProveedorIdComboBox.FormattingEnabled = True
        Me.ProveedorIdComboBox.Location = New System.Drawing.Point(834, 192)
        Me.ProveedorIdComboBox.Name = "ProveedorIdComboBox"
        Me.ProveedorIdComboBox.Size = New System.Drawing.Size(121, 21)
        Me.ProveedorIdComboBox.TabIndex = 37
        '
        'CodigoBarraTextBox
        '
        Me.CodigoBarraTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductosBindingSource1, "codigoBarra", True))
        Me.CodigoBarraTextBox.Location = New System.Drawing.Point(834, 219)
        Me.CodigoBarraTextBox.Name = "CodigoBarraTextBox"
        Me.CodigoBarraTextBox.Size = New System.Drawing.Size(121, 20)
        Me.CodigoBarraTextBox.TabIndex = 39
        '
        'TextBprod
        '
        Me.TextBprod.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.TextBprod.Location = New System.Drawing.Point(237, 12)
        Me.TextBprod.Multiline = True
        Me.TextBprod.Name = "TextBprod"
        Me.TextBprod.Size = New System.Drawing.Size(532, 24)
        Me.TextBprod.TabIndex = 40
        '
        'Btnsearchprod
        '
        Me.Btnsearchprod.Image = Global.OasisSoft.My.Resources.Resources.Search16
        Me.Btnsearchprod.Location = New System.Drawing.Point(775, 12)
        Me.Btnsearchprod.Name = "Btnsearchprod"
        Me.Btnsearchprod.Size = New System.Drawing.Size(33, 24)
        Me.Btnsearchprod.TabIndex = 41
        Me.Btnsearchprod.UseVisualStyleBackColor = True
        '
        'ProductosBindingSource1
        '
        Me.ProductosBindingSource1.DataMember = "productos"
        Me.ProductosBindingSource1.DataSource = Me.OasisdbDataSet1
        '
        'OasisdbDataSet1
        '
        Me.OasisdbDataSet1.DataSetName = "oasisdbDataSet1"
        Me.OasisdbDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ProductosTableAdapter1
        '
        Me.ProductosTableAdapter1.ClearBeforeFill = True
        '
        'TableAdapterManager1
        '
        Me.TableAdapterManager1.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager1.categoriaTableAdapter = Nothing
        Me.TableAdapterManager1.clientesTableAdapter = Nothing
        Me.TableAdapterManager1.comprasTableAdapter = Nothing
        Me.TableAdapterManager1.MediosPagosTableAdapter = Nothing
        Me.TableAdapterManager1.productosTableAdapter = Me.ProductosTableAdapter1
        Me.TableAdapterManager1.proveedoresTableAdapter = Nothing
        Me.TableAdapterManager1.UpdateOrder = OasisSoft.oasisdbDataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager1.usuariosTableAdapter = Nothing
        Me.TableAdapterManager1.ventasTableAdapter = Nothing
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "codigo"
        Me.DataGridViewTextBoxColumn5.HeaderText = "codigo"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        Me.DataGridViewTextBoxColumn5.Width = 70
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "nombre"
        Me.DataGridViewTextBoxColumn7.HeaderText = "nombre"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        Me.DataGridViewTextBoxColumn7.Width = 150
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "detalle"
        Me.DataGridViewTextBoxColumn8.HeaderText = "detalle"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        Me.DataGridViewTextBoxColumn8.Width = 150
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "precio"
        Me.DataGridViewTextBoxColumn10.HeaderText = "precio"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        '
        'Productos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(990, 400)
        Me.Controls.Add(Me.Btnsearchprod)
        Me.Controls.Add(Me.TextBprod)
        Me.Controls.Add(IdProductoLabel1)
        Me.Controls.Add(Me.IdProductoTextBox)
        Me.Controls.Add(CodigoLabel)
        Me.Controls.Add(Me.CodigoTextBox)
        Me.Controls.Add(NombreLabel)
        Me.Controls.Add(Me.NombreTextBox)
        Me.Controls.Add(DetalleLabel)
        Me.Controls.Add(Me.DetalleTextBox)
        Me.Controls.Add(CategoriaIdLabel)
        Me.Controls.Add(Me.CategoriaIdComboBox)
        Me.Controls.Add(PrecioLabel)
        Me.Controls.Add(Me.PrecioTextBox)
        Me.Controls.Add(ProveedorIdLabel)
        Me.Controls.Add(Me.ProveedorIdComboBox)
        Me.Controls.Add(CodigoBarraLabel)
        Me.Controls.Add(Me.CodigoBarraTextBox)
        Me.Controls.Add(Me.ProductosDataGridView)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(IdProductoLabel)
        Me.Controls.Add(Me.btneliminar)
        Me.Controls.Add(Me.btnguardar)
        Me.Controls.Add(Me.btncancelar)
        Me.Controls.Add(Me.btnnuevo)
        Me.Name = "Productos"
        Me.Text = "Productos"
        CType(Me.ProductosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductosDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductosBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OasisdbDataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents OasisdbDataSet As OasisSoft.oasisdbDataSet1
    Friend WithEvents ProductosBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductosTableAdapter As OasisSoft.oasisdbDataSet1TableAdapters.productosTableAdapter
    Friend WithEvents TableAdapterManager As OasisSoft.oasisdbDataSet1TableAdapters.TableAdapterManager
    Friend WithEvents btnnuevo As System.Windows.Forms.Button
    Friend WithEvents btncancelar As System.Windows.Forms.Button
    Friend WithEvents btnguardar As System.Windows.Forms.Button
    Friend WithEvents btneliminar As System.Windows.Forms.Button
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents OasisdbDataSet1 As OasisSoft.oasisdbDataSet1
    Friend WithEvents ProductosBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents ProductosTableAdapter1 As OasisSoft.oasisdbDataSet1TableAdapters.productosTableAdapter
    Friend WithEvents TableAdapterManager1 As OasisSoft.oasisdbDataSet1TableAdapters.TableAdapterManager
    Friend WithEvents ProductosDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents IdProductoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CodigoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents NombreTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DetalleTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CategoriaIdComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents PrecioTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ProveedorIdComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents CodigoBarraTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TextBprod As System.Windows.Forms.TextBox
    Friend WithEvents Btnsearchprod As System.Windows.Forms.Button
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As System.Windows.Forms.DataGridViewTextBoxColumn

End Class
