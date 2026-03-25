Public Class FORM3

    Private Sub calculateButton_Click(sender As Object, e As EventArgs) Handles billcalculateButton.Click
        ' Step 1: Get ward rate based on selection
        Dim wardRate As Double

        If GWradioButton.Checked Then
            wardRate = 200
        ElseIf spradioButton.Checked Then
            wardRate = 350
        ElseIf pradioButton.Checked Then
            wardRate = 500
        End If

        ' Step 2: Get number of days
        Dim daysAdmitted As Integer = numericupdown.Value

        ' Step 3: Calculate Ward Charges
        Dim wardCharges As Double = wardRate * daysAdmitted
        wardTextbox.Text = wardCharges.ToString("F2")

        ' Step 4: Calculate Treatment Charges
        Dim treatmentCharges As Double = 0
        If labCheckbox.Checked Then treatmentCharges += 150
        If xraycheckBox.Checked Then treatmentCharges += 100
        If surgerycheckBox.Checked Then treatmentCharges += 1000
        treatmentTextbox.Text = treatmentCharges.ToString("F2")

        ' Step 5: Calculate Subtotal
        Dim subtotal As Double = wardCharges + treatmentCharges
        subtotalTextbox.Text = subtotal.ToString("F2")

        ' Step 6: Calculate VAT (12%)
        Dim vat As Double = subtotal * 0.12
        vatTextbox.Text = vat.ToString("F2")

        ' Step 7: Calculate Final Bill
        Dim finalBill As Double = subtotal + vat
        finalbillTextbox.Text = finalBill.ToString("F2")

        ' Step 8: Display Premium Billing Category if Final Bill > 5000
        If finalBill > 5000 Then
            MessageBox.Show("Premium Billing Category", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

    End Sub

    ' Clear all fields
    Private Sub clearButton_Click(sender As Object, e As EventArgs) Handles clearButton.Click
        patientsnameTextbox.Clear()
        GWradioButton.Checked = True
        spradioButton.Checked = False
        pradioButton.Checked = False
        numericupdown.Value = 1
        labCheckbox.Checked = False
        xrayCheckBox.Checked = False
        surgerycheckBox.Checked = False
        wardTextbox.Clear()
        treatmentTextbox.Clear()
        subtotalTextbox.Clear()
        vatTextbox.Clear()
        finalbillTextbox.Clear()
        patientsnameTextbox.Focus()
    End Sub

    ' Back to Dashboard
    Private Sub backButton_Click(sender As Object, e As EventArgs) Handles backButton.Click
        FORM2.Show()
        Me.Hide()
    End Sub

End Class