Public Class sam_rab
    Private Sub clean_btn_Click(sender As Object, e As EventArgs) Handles clean_btn.Click
        txtTime.Clear()
        lblGreeting.Text = ""
    End Sub

    Private Sub exit_btn_Click(sender As Object, e As EventArgs) Handles exit_btn.Click
        Me.Close()
    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        Dim currentTime As DateTime = DateTime.Now
        Dim currentHour As Integer = currentTime.Hour

        txtTime.Text = currentTime.ToString("HH:mm")

        If currentHour >= 8 And currentHour < 12 Then
            lblGreeting.Text = "Доброе утро!"
        ElseIf currentHour >= 12 And currentHour < 17 Then
            lblGreeting.Text = "Добрый день!"
        ElseIf currentHour >= 17 And currentHour < 23 Then
            lblGreeting.Text = "Добрый вечер!"
        Else
            lblGreeting.Text = "Доброй ночи!"
        End If
    End Sub
End Class