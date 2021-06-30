Public Class login
    Private Sub TextBox1_MouseEnter(sender As Object, e As EventArgs) Handles TextBox1.MouseEnter
        TextBox1.ForeColor = Color.FromArgb(230, 230, 230)
        TextBox1.BackColor = Color.FromArgb(40, 40, 40)
        Label3.ForeColor = Color.FromArgb(230, 230, 230)
    End Sub

    Private Sub TextBox2_MouseEnter(sender As Object, e As EventArgs) Handles TextBox2.MouseEnter
        TextBox2.ForeColor = Color.FromArgb(230, 230, 230)
        TextBox2.BackColor = Color.FromArgb(40, 40, 40)
        Label2.ForeColor = Color.FromArgb(230, 230, 230)
    End Sub

    Private Sub TextBox1_MouseLeave(sender As Object, e As EventArgs) Handles TextBox1.MouseLeave
        TextBox1.ForeColor = Color.FromArgb(200, 200, 200)
        TextBox1.BackColor = Color.FromArgb(30, 30, 30)
        Label3.ForeColor = Color.FromArgb(200, 200, 200)
    End Sub

    Private Sub TextBox2_MouseLeave(sender As Object, e As EventArgs) Handles TextBox2.MouseLeave
        TextBox2.ForeColor = Color.FromArgb(200, 200, 200)
        TextBox2.BackColor = Color.FromArgb(30, 30, 30)
        Label2.ForeColor = Color.FromArgb(200, 200, 200)
    End Sub

    Private Sub Label4_MouseEnter(sender As Object, e As EventArgs) Handles Label4.MouseEnter
        Label4.ForeColor = Color.FromArgb(255, 255, 255)
    End Sub

    Private Sub Label4_MouseLeave(sender As Object, e As EventArgs) Handles Label4.MouseLeave
        Label4.ForeColor = Color.FromArgb(200, 200, 200)
    End Sub
    Private Sub Label5_MouseEnter(sender As Object, e As EventArgs) Handles Label5.MouseEnter
        Label5.ForeColor = Color.FromArgb(255, 255, 255)
    End Sub

    Private Sub Label5_MouseLeave(sender As Object, e As EventArgs) Handles Label5.MouseLeave
        Label5.ForeColor = Color.FromArgb(200, 200, 200)
    End Sub
    Private Sub Label6_MouseEnter(sender As Object, e As EventArgs) Handles Label6.MouseEnter
        Label6.ForeColor = Color.FromArgb(255, 255, 255)
    End Sub

    Private Sub Label6_MouseLeave(sender As Object, e As EventArgs) Handles Label6.MouseLeave
        Label6.ForeColor = Color.FromArgb(200, 200, 200)
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        DesktopPanel.Location = New Point(0, 0)
        Dim DeskForm As New desktop
        DeskForm.TopLevel = False
        DesktopPanel.Controls.Add(DeskForm)
        DeskForm.Show()
    End Sub
End Class