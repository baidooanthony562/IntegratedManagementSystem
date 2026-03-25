Public Class FORM4 ' STUDENT LOAN


    ' Check Eligibility Button
    Private Sub checkEligibilityButton_Click(sender As Object, e As EventArgs) Handles checkButton.Click
        ' Get inputs
        Dim gpa As Double
        Dim familyIncome As Double
        Dim loanAmount As Double

        ' Validate inputs
        If Not Double.TryParse(gpaTextbox.Text, gpa) Then
            MessageBox.Show("Please enter a valid GPA", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            gpaTextbox.Focus()
            Exit Sub
        End If

        If Not Double.TryParse(familyannualincomeTextbox.Text, familyIncome) Then
            MessageBox.Show("Please enter a valid Family Income", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            familyannualincomeTextbox.Focus()
            Exit Sub
        End If

        If Not Double.TryParse(loanamountrequestedTextbox.Text, loanAmount) Then
            MessageBox.Show("Please enter a valid Loan Amount", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            loanamountrequestedTextbox.Focus()
            Exit Sub
        End If

        ' Check eligibility
        If gpa >= 2.5 AndAlso familyIncome < 40000 Then
            eligibilitystatusTextbox.Text = "Eligible"
            repaymentButton.Enabled = True ' Enable repayment calculation
        Else
            eligibilitystatusTextbox.Text = "Loan Application Rejected"
            repaymentButton.Enabled = False ' Disable repayment
            monthlyrepaymentTextbox.Clear()
            totalpaymentTextbox.Clear()
        End If
    End Sub

    ' Calculate Repayment Button
    Private Sub calculateRepaymentButton_Click(sender As Object, e As EventArgs) Handles repaymentButton.Click
        ' Get loan amount
        Dim loanAmount As Double
        If Not Double.TryParse(loanamountrequestedTextbox.Text, loanAmount) Then
            MessageBox.Show("Please enter a valid Loan Amount", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            loanamountrequestedTextbox.Focus()
            Exit Sub
        End If

        ' Loan parameters
        Dim annualRate As Double = 0.08      ' 8% annual interest
        Dim monthlyRate As Double = annualRate / 12
        Dim months As Integer = 5 * 12       ' 5 years

        ' Amortization formula: M = P * r * (1+r)^n / ((1+r)^n - 1)
        Dim monthlyRepayment As Double
        monthlyRepayment = loanAmount * monthlyRate * Math.Pow(1 + monthlyRate, months) / (Math.Pow(1 + monthlyRate, months) - 1)

        ' Total repayment
        Dim totalRepayment As Double = monthlyRepayment * months

        ' Display results
        monthlyrepaymentTextbox.Text = monthlyRepayment.ToString("F2")
        totalpaymentTextbox.Text = totalRepayment.ToString("F2")
    End Sub

    ' Clear Button
    Private Sub clearButton_Click(sender As Object, e As EventArgs) Handles clearButton.Click
        studentnameTextbox.Clear()
        gpaTextbox.Clear()
        familyannualincomeTextbox.Clear()
        loanamountrequestedTextbox.Clear()
        eligibilitystatusTextbox.Clear()
        monthlyrepaymentTextbox.Clear()
        totalpaymentTextbox.Clear()
        repaymentButton.Enabled = False
        studentnameTextbox.Focus()
    End Sub

    ' Back Button
    Private Sub backButton_Click(sender As Object, e As EventArgs) Handles backButton.Click
        FORM2.Show()
        Me.Hide()
    End Sub

End Class