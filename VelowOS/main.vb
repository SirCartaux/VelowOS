Public Class main
    Private Sub main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim BootForm As New boot
        BootForm.TopLevel = False
        SystemPanel.Controls.Add(BootForm)
        BootForm.Show()
    End Sub
End Class