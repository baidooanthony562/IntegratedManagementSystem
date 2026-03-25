Public Class FORM1

    Private Sub loginButton_Click(sender As Object, e As EventArgs) Handles loginButton.Click
        ' Hardcoded credentials
        Dim correctUsername As String = "admin"
        Dim correctPassword As String = "level300"

        ' Get user input
        Dim enteredUsername As String = usernameTextbox.Text
        Dim enteredPassword As String = passwordTextbox.Text

        ' Check credentials
        If enteredUsername = correctUsername AndAlso enteredPassword = correctPassword Then
            ' Login successful → open dashboard
            MessageBox.Show("Login Successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information)
            FORM2.Show()   ' Open your dashboard form
            Me.Hide()              ' Hide login form
        Else
            ' Login failed → show error
            MessageBox.Show("Invalid Login Credentials", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            passwordTextbox.Clear()   ' Clear password field
            passwordTextbox.Focus()   ' Focus back to password
        End If
    End Sub

    Private Sub passwordTextBox_KeyDown(sender As Object, e As KeyEventArgs) Handles passwordTextbox.KeyDown
        ' Check if Enter key is pressed
        If e.KeyCode = Keys.Enter Then
            loginButton.PerformClick()  ' Trigger the loginButton click
            e.Handled = True
            e.SuppressKeyPress = True  ' Prevent the ding sound
        End If
    End Sub

    Private Sub FORM1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub closeButton_Click(sender As Object, e As EventArgs) Handles closeButton.Click
        Me.Close()
    End Sub
End Class