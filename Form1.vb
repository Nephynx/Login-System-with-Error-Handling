Public Class Form1

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = "user"
        Dim password As String = "pass"

        Dim enterUsername As String = txtUsername.Text
        Dim enterPassword As String = txtPassword.Text
        Try
            If (username = enterUsername AndAlso password = enterPassword) Then
                lblResult.Text = "You have successfully login!"
            ElseIf (username = enterUsername AndAlso password <> enterPassword) Then
                lblResult.Text = "failed to login, incorrect password!"
            ElseIf (username <> enterUsername AndAlso password = enterPassword) Then
                lblResult.Text = "failed to login, incorrect username!"
            ElseIf (String.IsNullOrWhiteSpace(username And password)) Then
                lblResult.Text = "Cannot be whitespace"
            Else
                lblResult.Text = "failed to login, incorrect user input!"
            End If
        Catch ex As Exception
            lblResult.Text = "Cannot be Empty or WhiteSpace"
        End Try
    End Sub
End Class
