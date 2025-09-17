Public Class Oasis_Drugstore


    Private Sub ListaDeProductosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ListaDeProductosToolStripMenuItem.Click

        '********* fijar form listaprod al menuform ********
        'Dim menuforma As New Productos
        'menuforma.MdiParent = Me
        'menuforma.Show()

        Productos.Show() '*** (solo muestra form)

    End Sub

    Private Sub ClientesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClientesToolStripMenuItem.Click

        '********* fijar form clientes al menuform ********

        'Dim menuforma As New Clientes
        'menuforma.MdiParent = Me
        'menuforma.Show()

        Clientes.Show()

    End Sub

    Private Sub Oasis_Drugstore_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Inicio.Visible = False
    End Sub

    Private Sub Oasis_Drugstore_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Inicio.Visible = True
    End Sub
End Class