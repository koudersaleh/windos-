Public Class Form3
    Public x, y As Integer

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim x As Integer
        Dim y As Integer
        x = Integer.Parse(TextBox1.Text)
        y = Integer.Parse(TextBox1.Text)
        TextBox3.Text = (x ^ y).ToString
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim x As Double
        x = Double.Parse(TextBox1.Text)
        TextBox3.Text = Math.Sqrt(x).ToString
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim x As Double
        x = Double.Parse(TextBox1.Text)
        TextBox3.Text = Math.Abs(x).ToString
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form1.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        x = Integer.Parse(TextBox1.Text)
        y = Integer.Parse(TextBox2.Text)
        TextBox3.Text = (x Mod y).ToString
    End Sub
End Class