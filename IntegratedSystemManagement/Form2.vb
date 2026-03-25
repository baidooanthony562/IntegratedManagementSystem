Public Class FORM2 ' DASHBOARD

    ' Open Hospital Billing (Form3)
    Private Sub hospitalButton_Click(sender As Object, e As EventArgs) Handles hospitalbillButton.Click
        FORM3.Show()   ' Open Hospital Billing
        Me.Hide()      ' Hide Dashboard
    End Sub

    ' Open Student Loan (Form4)
    Private Sub loanButton_Click(sender As Object, e As EventArgs) Handles studentloanButton.Click
        Form4.Show()   ' Open Student Loan
        Me.Hide()      ' Hide Dashboard
    End Sub

    Private Sub logoutButton_Click(sender As Object, e As EventArgs) Handles logoutButton.Click

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            FORM1.Show()   ' Go back to Login
            Me.Hide()      ' Hide Dashboard
        End If

    End Sub
End Class