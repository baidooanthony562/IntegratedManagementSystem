<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        studentnameTextbox = New TextBox()
        gpaTextbox = New TextBox()
        familyannualincomeTextbox = New TextBox()
        loanamountrequestedTextbox = New TextBox()
        eligibilitystatusTextbox = New TextBox()
        monthlyrepaymentTextbox = New TextBox()
        totalpaymentTextbox = New TextBox()
        Label1 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label2 = New Label()
        Label8 = New Label()
        checkButton = New Button()
        repaymentButton = New Button()
        clearButton = New Button()
        backButton = New Button()
        SuspendLayout()
        ' 
        ' studentnameTextbox
        ' 
        studentnameTextbox.Location = New Point(182, 15)
        studentnameTextbox.Name = "studentnameTextbox"
        studentnameTextbox.Size = New Size(398, 31)
        studentnameTextbox.TabIndex = 0
        ' 
        ' gpaTextbox
        ' 
        gpaTextbox.Location = New Point(182, 71)
        gpaTextbox.Name = "gpaTextbox"
        gpaTextbox.Size = New Size(93, 31)
        gpaTextbox.TabIndex = 1
        ' 
        ' familyannualincomeTextbox
        ' 
        familyannualincomeTextbox.Location = New Point(265, 118)
        familyannualincomeTextbox.Name = "familyannualincomeTextbox"
        familyannualincomeTextbox.Size = New Size(146, 31)
        familyannualincomeTextbox.TabIndex = 2
        ' 
        ' loanamountrequestedTextbox
        ' 
        loanamountrequestedTextbox.Location = New Point(284, 170)
        loanamountrequestedTextbox.Name = "loanamountrequestedTextbox"
        loanamountrequestedTextbox.Size = New Size(165, 31)
        loanamountrequestedTextbox.TabIndex = 3
        ' 
        ' eligibilitystatusTextbox
        ' 
        eligibilitystatusTextbox.Location = New Point(182, 221)
        eligibilitystatusTextbox.Name = "eligibilitystatusTextbox"
        eligibilitystatusTextbox.ReadOnly = True
        eligibilitystatusTextbox.Size = New Size(301, 31)
        eligibilitystatusTextbox.TabIndex = 4
        ' 
        ' monthlyrepaymentTextbox
        ' 
        monthlyrepaymentTextbox.Location = New Point(222, 266)
        monthlyrepaymentTextbox.Name = "monthlyrepaymentTextbox"
        monthlyrepaymentTextbox.ReadOnly = True
        monthlyrepaymentTextbox.Size = New Size(165, 31)
        monthlyrepaymentTextbox.TabIndex = 5
        ' 
        ' totalpaymentTextbox
        ' 
        totalpaymentTextbox.Location = New Point(198, 321)
        totalpaymentTextbox.Name = "totalpaymentTextbox"
        totalpaymentTextbox.ReadOnly = True
        totalpaymentTextbox.Size = New Size(165, 31)
        totalpaymentTextbox.TabIndex = 6
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(33, 21)
        Label1.Name = "Label1"
        Label1.Size = New Size(139, 25)
        Label1.TabIndex = 7
        Label1.Text = "Student Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(33, 118)
        Label3.Name = "Label3"
        Label3.Size = New Size(205, 25)
        Label3.TabIndex = 9
        Label3.Text = "Family Annual Income:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(33, 170)
        Label4.Name = "Label4"
        Label4.Size = New Size(227, 25)
        Label4.TabIndex = 10
        Label4.Text = "Loan Amount Requested:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(33, 224)
        Label5.Name = "Label5"
        Label5.Size = New Size(154, 25)
        Label5.TabIndex = 11
        Label5.Text = "Eligibility Status:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(33, 272)
        Label6.Name = "Label6"
        Label6.Size = New Size(180, 25)
        Label6.TabIndex = 12
        Label6.Text = "Monthly Repaymet:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(33, 321)
        Label7.Name = "Label7"
        Label7.Size = New Size(139, 25)
        Label7.TabIndex = 13
        Label7.Text = "Total Payment:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(33, 71)
        Label2.Name = "Label2"
        Label2.Size = New Size(53, 25)
        Label2.TabIndex = 8
        Label2.Text = "GPA:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(0, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(0, 25)
        Label8.TabIndex = 14
        ' 
        ' checkButton
        ' 
        checkButton.BackColor = Color.CornflowerBlue
        checkButton.Location = New Point(21, 437)
        checkButton.Name = "checkButton"
        checkButton.Size = New Size(171, 69)
        checkButton.TabIndex = 15
        checkButton.Text = "Check Eligibility"
        checkButton.UseVisualStyleBackColor = False
        ' 
        ' repaymentButton
        ' 
        repaymentButton.BackColor = Color.CornflowerBlue
        repaymentButton.Location = New Point(198, 437)
        repaymentButton.Name = "repaymentButton"
        repaymentButton.Size = New Size(224, 69)
        repaymentButton.TabIndex = 16
        repaymentButton.Text = "Calculate Repayment"
        repaymentButton.UseVisualStyleBackColor = False
        ' 
        ' clearButton
        ' 
        clearButton.BackColor = Color.CornflowerBlue
        clearButton.Location = New Point(428, 437)
        clearButton.Name = "clearButton"
        clearButton.Size = New Size(201, 66)
        clearButton.TabIndex = 17
        clearButton.Text = "Clear"
        clearButton.UseVisualStyleBackColor = False
        ' 
        ' backButton
        ' 
        backButton.BackColor = Color.CornflowerBlue
        backButton.Location = New Point(635, 437)
        backButton.Name = "backButton"
        backButton.Size = New Size(252, 66)
        backButton.TabIndex = 18
        backButton.Text = "Back"
        backButton.UseVisualStyleBackColor = False
        ' 
        ' FORM4
        ' 
        AutoScaleDimensions = New SizeF(11F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(944, 523)
        Controls.Add(backButton)
        Controls.Add(clearButton)
        Controls.Add(repaymentButton)
        Controls.Add(checkButton)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(totalpaymentTextbox)
        Controls.Add(monthlyrepaymentTextbox)
        Controls.Add(eligibilitystatusTextbox)
        Controls.Add(loanamountrequestedTextbox)
        Controls.Add(familyannualincomeTextbox)
        Controls.Add(gpaTextbox)
        Controls.Add(studentnameTextbox)
        Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Name = "FORM4"
        Text = "STUDENT LOAN"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents studentnameTextbox As TextBox
    Friend WithEvents gpaTextbox As TextBox
    Friend WithEvents familyannualincomeTextbox As TextBox
    Friend WithEvents loanamountrequestedTextbox As TextBox
    Friend WithEvents eligibilitystatusTextbox As TextBox
    Friend WithEvents monthlyrepaymentTextbox As TextBox
    Friend WithEvents totalpaymentTextbox As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents checkButton As Button
    Friend WithEvents repaymentButton As Button
    Friend WithEvents clearButton As Button
    Friend WithEvents backButton As Button
End Class
