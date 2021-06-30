Public Class boot
    Dim bootVersion As String = "dev-build v0.00.1"
    Private Sub StartTimer_Tick(sender As Object, e As EventArgs) Handles StartTimer.Tick
        bootFunction()
        StartTimer.Enabled = False
    End Sub

    Private Sub bootFunction()
        Label2.Text = "Starting up..."
        Threading.Thread.CurrentThread.Sleep(500)
        Label2.Text = "Creating system folders..."
        Threading.Thread.CurrentThread.Sleep(500)
        Label2.Text = "Checking system files..."
        Threading.Thread.CurrentThread.Sleep(500)
        Label2.Text = "Starting system UI..."
        Threading.Thread.CurrentThread.Sleep(500)
        LoginPanel.Location = New Point(0, 0)
        Dim LoginForm As New login
        LoginForm.TopLevel = False
        LoginPanel.Controls.Add(LoginForm)
        LoginForm.Show()
    End Sub

    Private Sub boot_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label3.Text = bootVersion
    End Sub
End Class