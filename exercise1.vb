Public Class exercise1
    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        Dim inputTime As DateTime

        If DateTime.TryParseExact(txtTime.Text, "HH:mm", Nothing, Globalization.DateTimeStyles.None, inputTime) Then
            Dim hour As Integer = inputTime.Hour

            If hour >= 8 And hour < 12 Then
                lblGreeting.Text = "Доброе утро!"
            ElseIf hour >= 12 And hour < 17 Then
                lblGreeting.Text = "Добрый день!"
            ElseIf hour >= 17 And hour < 23 Then
                lblGreeting.Text = "Добрый вечер!"
            Else
                lblGreeting.Text = "Доброй ночи!"
            End If
        Else
            MessageBox.Show("Введите время в формате 15:35")
        End If
    End Sub

    Private Sub clean_btn_Click(sender As Object, e As EventArgs) Handles clean_btn.Click
        txtTime.Clear()
        lblGreeting.Text = ""
    End Sub

    Private Sub exit_btn_Click(sender As Object, e As EventArgs) Handles exit_btn.Click
        Me.Close()
    End Sub

    Private Sub lblGreeting_Click(sender As Object, e As EventArgs) Handles lblGreeting.Click

    End Sub
End Class