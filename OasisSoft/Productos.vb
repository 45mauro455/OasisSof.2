Public Class Productos

    Private Sub ProductosBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs)
        Me.Validate()
        Me.ProductosBindingSource1.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.OasisdbDataSet1)

    End Sub


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'TODO: esta línea de código carga datos en la tabla 'OasisdbDataSet1.productos' Puede moverla o quitarla según sea necesario.
        ActualizarBd()

    End Sub

    ' *** bloquear botones mientras se crea nuevo archivo
    Private Sub BloqueoNvo()

        ProductosDataGridView.Enabled = False
        btnnuevo.Visible = False
        btneliminar.Visible = False
        TextBprod.Enabled = False
        Btnsearchprod.Enabled = False

    End Sub

    ' *** desbloquear botones mientras se crea nuevo archivo
    Private Sub DBloqueoNvo()

        ProductosDataGridView.Enabled = True
        btnnuevo.Visible = True
        btneliminar.Visible = True
        TextBprod.Enabled = True
        Btnsearchprod.Enabled = True

    End Sub


    Private Sub ActualizarBd()

        '*** Manipulamos la bd con el procedimiento privado ActualizarBd, try catch por si genera algun error en la edicion ******

        Try
            Me.ProductosTableAdapter1.Fill(Me.OasisdbDataSet1.productos)
        Catch
            MsgBox(" Error de conexion ")
        End Try

    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click

        '  **** funcion de boton nuevo *******

        ProductosBindingSource1.AddNew()
        IdProductoTextBox.Focus()
        BloqueoNvo()

    End Sub

    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click

        '  **** funcion de botone eliminar *******

        Dim borrarprod
        borrarprod = MsgBox("¿Eliminar Registro? ", vbCritical + vbYesNo + vbDefaultButton2, " C O N F I R M A R ") ' *** msg de advertencia antes de eliminar 
        If borrarprod = vbYes Then
            ProductosBindingSource1.RemoveCurrent()
            ProductosTableAdapter1.Update(OasisdbDataSet1.productos)
            ActualizarBd()
        End If

    End Sub

    ' ********* creamos la funcion Vacio para verificar los campos*******
    Function Vacio() As Boolean

        If NombreTextBox.Text = "" And DetalleTextBox.Text = "" And PrecioTextBox.Text = "" Then
            Vacio = False
        Else
            Vacio = True
        End If
    End Function


    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click

        '**** funcion de boton guradar *******

        '------------> ----------> corroboramos campos con func Vacio <------------------

        If Vacio() Then

            ProductosBindingSource1.EndEdit()
            ProductosTableAdapter1.Update(OasisdbDataSet1.productos)
            ActualizarBd()
            DBloqueoNvo()

        Else
            MsgBox(" Complete todos los campos ")

        End If

    End Sub

    Private Sub btncancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click

        '****** funcion de boton cancelar *******

        ProductosBindingSource1.CancelEdit()
        DBloqueoNvo()

    End Sub


    ' -------------> -----------------> verificamos TIPO de datos ingresados en textbox <---------------- 
    Private Sub NombreTextBox_KeyPress(sender As Object, e As KeyPressEventArgs)

        e.Handled = Not Char.IsLetter(e.KeyChar) And Not Char.IsSeparator(e.KeyChar)

    End Sub

    Private Sub DetalleTextBox_KeyPress(sender As Object, e As KeyPressEventArgs)

        e.Handled = Not Char.IsLetter(e.KeyChar) And Not Char.IsSeparator(e.KeyChar) And Not Char.IsNumber(e.KeyChar) And Not Char.IsPunctuation(e.KeyChar) And Not Char.IsSymbol(e.KeyChar)


        ' ¡¡¡¡¡¡¡¡¡¡¡¡¡¡¡¡¡¡¡ PENDIENTE SEGUIR CONFIGURANDO INGRESO DE DATOS EN TEXTBOX !!!!!!!!!!!!!!!!!!


    End Sub


    Private Sub CodigoTextBox_TextChanged(sender As Object, e As EventArgs) Handles CodigoTextBox.TextChanged

        Dim idfoto
        idfoto = "C:\TecnicaturaSuperiorEnDesarrolloDeSoftware\Iconos\Producto\" & CodigoTextBox.Text & ".jpg"

        Try
            PictureBox1.Load(idfoto)
        Catch ex As Exception
            PictureBox1.Load("C:\TecnicaturaSuperiorEnDesarrolloDeSoftware\Iconos\Producto\noimg.jpg")
        End Try

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBprod.TextChanged

        If TextBprod.Text = "" Then   ' si nuestro textbox esta vacio -> devuelve lista
            ActualizarBd()
        End If

    End Sub

    Private Sub search_Click(sender As Object, e As EventArgs) Handles Btnsearchprod.Click
        If TextBprod.Text = "" Then   ' si nuestro textbox esta vacio -> devuelve lista
            ActualizarBd()
        Else
            Me.ProductosTableAdapter1.FillByProductos(Me.OasisdbDataSet1.productos, TextBprod.Text)

        End If
    End Sub
End Class
