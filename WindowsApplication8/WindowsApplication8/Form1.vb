Public Class Form1
    Dim hours As Integer = 0
    Dim minutes As Integer = 0
    Dim seconds As Integer = 0
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Interval = 1000
        Label1.Text = "00"
        Label2.Text = "00"
        Label3.Text = "00"
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Timer1.Start()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Timer1.Stop()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        seconds += 1
        If seconds = 60 Then
            seconds = 0
            minutes += 1

        End If
        If minutes = 60 Then
            minutes = 0
            hours += 1
        End If
        Label3.Text = hours.ToString("00")
        Label2.Text = minutes.ToString("00")
        Label1.Text = seconds.ToString("00")
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ListBox1.Items.Add(TimeOfDay.ToString(hours & ":" & minutes & ":" & seconds))
    End Sub
End Class
