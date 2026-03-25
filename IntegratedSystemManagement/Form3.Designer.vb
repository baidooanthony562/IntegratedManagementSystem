<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        wardtype = New GroupBox()
        pradioButton = New RadioButton()
        spradioButton = New RadioButton()
        GWradioButton = New RadioButton()
        optionalservices = New GroupBox()
        xraycheckBox = New CheckBox()
        surgerycheckBox = New CheckBox()
        labCheckbox = New CheckBox()
        patientsnameTextbox = New TextBox()
        wardTextbox = New TextBox()
        treatmentTextbox = New TextBox()
        subtotalTextbox = New TextBox()
        vatTextbox = New TextBox()
        Label1 = New Label()
        daysadmittedLabel = New Label()
        wardLabel = New Label()
        treatmentLabel = New Label()
        subtotalLabel = New Label()
        numericupdown = New NumericUpDown()
        vatLabel = New Label()
        finalbillLabel = New Label()
        finalbillTextbox = New TextBox()
        billcalculateButton = New Button()
        clearButton = New Button()
        backButton = New Button()
        wardtype.SuspendLayout()
        optionalservices.SuspendLayout()
        CType(numericupdown, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' wardtype
        ' 
        wardtype.Controls.Add(pradioButton)
        wardtype.Controls.Add(spradioButton)
        wardtype.Controls.Add(GWradioButton)
        wardtype.Location = New Point(24, 55)
        wardtype.Name = "wardtype"
        wardtype.Size = New Size(339, 140)
        wardtype.TabIndex = 0
        wardtype.TabStop = False
        wardtype.Text = "Ward Type"
        ' 
        ' pradioButton
        ' 
        pradioButton.AutoSize = True
        pradioButton.Location = New Point(7, 101)
        pradioButton.Name = "pradioButton"
        pradioButton.Size = New Size(180, 29)
        pradioButton.TabIndex = 2
        pradioButton.TabStop = True
        pradioButton.Text = "Private(500/day)"
        pradioButton.UseVisualStyleBackColor = True
        ' 
        ' spradioButton
        ' 
        spradioButton.AutoSize = True
        spradioButton.Location = New Point(7, 66)
        spradioButton.Name = "spradioButton"
        spradioButton.Size = New Size(228, 29)
        spradioButton.TabIndex = 1
        spradioButton.TabStop = True
        spradioButton.Text = "Semi-Private(350/day)"
        spradioButton.UseVisualStyleBackColor = True
        ' 
        ' GWradioButton
        ' 
        GWradioButton.AutoSize = True
        GWradioButton.Location = New Point(7, 30)
        GWradioButton.Name = "GWradioButton"
        GWradioButton.Size = New Size(241, 29)
        GWradioButton.TabIndex = 0
        GWradioButton.TabStop = True
        GWradioButton.Text = "General Ward (200/day)"
        GWradioButton.UseVisualStyleBackColor = True
        ' 
        ' optionalservices
        ' 
        optionalservices.Controls.Add(xraycheckBox)
        optionalservices.Controls.Add(surgerycheckBox)
        optionalservices.Controls.Add(labCheckbox)
        optionalservices.Location = New Point(24, 240)
        optionalservices.Name = "optionalservices"
        optionalservices.Size = New Size(243, 142)
        optionalservices.TabIndex = 0
        optionalservices.TabStop = False
        optionalservices.Text = "Optional Services"
        ' 
        ' xraycheckBox
        ' 
        xraycheckBox.AutoSize = True
        xraycheckBox.Location = New Point(7, 72)
        xraycheckBox.Name = "xraycheckBox"
        xraycheckBox.Size = New Size(138, 29)
        xraycheckBox.TabIndex = 4
        xraycheckBox.Text = "X-Ray (100)"
        xraycheckBox.UseVisualStyleBackColor = True
        ' 
        ' surgerycheckBox
        ' 
        surgerycheckBox.AutoSize = True
        surgerycheckBox.Location = New Point(7, 107)
        surgerycheckBox.Name = "surgerycheckBox"
        surgerycheckBox.Size = New Size(164, 29)
        surgerycheckBox.TabIndex = 5
        surgerycheckBox.Text = "Surgery (1000)"
        surgerycheckBox.UseVisualStyleBackColor = True
        ' 
        ' labCheckbox
        ' 
        labCheckbox.AutoSize = True
        labCheckbox.Location = New Point(7, 30)
        labCheckbox.Name = "labCheckbox"
        labCheckbox.Size = New Size(181, 29)
        labCheckbox.TabIndex = 3
        labCheckbox.Text = "Laboratory (150)"
        labCheckbox.UseVisualStyleBackColor = True
        ' 
        ' patientsnameTextbox
        ' 
        patientsnameTextbox.Location = New Point(178, 18)
        patientsnameTextbox.Name = "patientsnameTextbox"
        patientsnameTextbox.Size = New Size(389, 31)
        patientsnameTextbox.TabIndex = 1
        ' 
        ' wardTextbox
        ' 
        wardTextbox.Location = New Point(160, 391)
        wardTextbox.Name = "wardTextbox"
        wardTextbox.ReadOnly = True
        wardTextbox.Size = New Size(165, 31)
        wardTextbox.TabIndex = 2
        ' 
        ' treatmentTextbox
        ' 
        treatmentTextbox.Location = New Point(198, 431)
        treatmentTextbox.Name = "treatmentTextbox"
        treatmentTextbox.ReadOnly = True
        treatmentTextbox.Size = New Size(165, 31)
        treatmentTextbox.TabIndex = 3
        ' 
        ' subtotalTextbox
        ' 
        subtotalTextbox.Location = New Point(160, 471)
        subtotalTextbox.Name = "subtotalTextbox"
        subtotalTextbox.ReadOnly = True
        subtotalTextbox.Size = New Size(203, 31)
        subtotalTextbox.TabIndex = 4
        ' 
        ' vatTextbox
        ' 
        vatTextbox.Location = New Point(160, 513)
        vatTextbox.Name = "vatTextbox"
        vatTextbox.ReadOnly = True
        vatTextbox.Size = New Size(203, 31)
        vatTextbox.TabIndex = 5
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(24, 18)
        Label1.Name = "Label1"
        Label1.Size = New Size(146, 25)
        Label1.TabIndex = 6
        Label1.Text = "Patients Name :"
        ' 
        ' daysadmittedLabel
        ' 
        daysadmittedLabel.AutoSize = True
        daysadmittedLabel.Location = New Point(33, 201)
        daysadmittedLabel.Name = "daysadmittedLabel"
        daysadmittedLabel.Size = New Size(143, 25)
        daysadmittedLabel.TabIndex = 7
        daysadmittedLabel.Text = "Days Admitted:"
        ' 
        ' wardLabel
        ' 
        wardLabel.AutoSize = True
        wardLabel.Location = New Point(13, 394)
        wardLabel.Name = "wardLabel"
        wardLabel.Size = New Size(135, 25)
        wardLabel.TabIndex = 8
        wardLabel.Text = "Ward Charges:"
        ' 
        ' treatmentLabel
        ' 
        treatmentLabel.AutoSize = True
        treatmentLabel.Location = New Point(9, 434)
        treatmentLabel.Name = "treatmentLabel"
        treatmentLabel.Size = New Size(178, 25)
        treatmentLabel.TabIndex = 9
        treatmentLabel.Text = "Treatment Charges:"
        ' 
        ' subtotalLabel
        ' 
        subtotalLabel.AutoSize = True
        subtotalLabel.Location = New Point(13, 471)
        subtotalLabel.Name = "subtotalLabel"
        subtotalLabel.Size = New Size(89, 25)
        subtotalLabel.TabIndex = 10
        subtotalLabel.Text = "Subtotal:"
        ' 
        ' numericupdown
        ' 
        numericupdown.Location = New Point(240, 201)
        numericupdown.Name = "numericupdown"
        numericupdown.Size = New Size(97, 31)
        numericupdown.TabIndex = 11
        ' 
        ' vatLabel
        ' 
        vatLabel.AutoSize = True
        vatLabel.Location = New Point(13, 519)
        vatLabel.Name = "vatLabel"
        vatLabel.Size = New Size(101, 25)
        vatLabel.TabIndex = 12
        vatLabel.Text = "VAT (12%)"
        ' 
        ' finalbillLabel
        ' 
        finalbillLabel.AutoSize = True
        finalbillLabel.Location = New Point(24, 559)
        finalbillLabel.Name = "finalbillLabel"
        finalbillLabel.Size = New Size(89, 25)
        finalbillLabel.TabIndex = 13
        finalbillLabel.Text = "Final Bill:"
        ' 
        ' finalbillTextbox
        ' 
        finalbillTextbox.Location = New Point(160, 556)
        finalbillTextbox.Name = "finalbillTextbox"
        finalbillTextbox.ReadOnly = True
        finalbillTextbox.Size = New Size(203, 31)
        finalbillTextbox.TabIndex = 14
        ' 
        ' billcalculateButton
        ' 
        billcalculateButton.BackColor = Color.CornflowerBlue
        billcalculateButton.Location = New Point(30, 605)
        billcalculateButton.Name = "billcalculateButton"
        billcalculateButton.Size = New Size(223, 50)
        billcalculateButton.TabIndex = 15
        billcalculateButton.Text = "Calculate Bill"
        billcalculateButton.UseVisualStyleBackColor = False
        ' 
        ' clearButton
        ' 
        clearButton.BackColor = Color.CornflowerBlue
        clearButton.Location = New Point(360, 613)
        clearButton.Name = "clearButton"
        clearButton.Size = New Size(219, 42)
        clearButton.TabIndex = 16
        clearButton.Text = "Clear"
        clearButton.UseVisualStyleBackColor = False
        ' 
        ' backButton
        ' 
        backButton.BackColor = Color.CornflowerBlue
        backButton.Location = New Point(714, 615)
        backButton.Name = "backButton"
        backButton.Size = New Size(214, 38)
        backButton.TabIndex = 17
        backButton.Text = "Back"
        backButton.UseVisualStyleBackColor = False
        ' 
        ' FORM3
        ' 
        AutoScaleDimensions = New SizeF(11F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(1053, 667)
        Controls.Add(backButton)
        Controls.Add(clearButton)
        Controls.Add(billcalculateButton)
        Controls.Add(finalbillTextbox)
        Controls.Add(finalbillLabel)
        Controls.Add(vatLabel)
        Controls.Add(numericupdown)
        Controls.Add(subtotalLabel)
        Controls.Add(treatmentLabel)
        Controls.Add(wardLabel)
        Controls.Add(daysadmittedLabel)
        Controls.Add(Label1)
        Controls.Add(vatTextbox)
        Controls.Add(subtotalTextbox)
        Controls.Add(treatmentTextbox)
        Controls.Add(wardTextbox)
        Controls.Add(patientsnameTextbox)
        Controls.Add(optionalservices)
        Controls.Add(wardtype)
        Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Name = "FORM3"
        StartPosition = FormStartPosition.CenterScreen
        Text = "HOSPITAL BILLING"
        wardtype.ResumeLayout(False)
        wardtype.PerformLayout()
        optionalservices.ResumeLayout(False)
        optionalservices.PerformLayout()
        CType(numericupdown, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents wardtype As GroupBox
    Friend WithEvents optionalservices As GroupBox
    Friend WithEvents GWradioButton As RadioButton
    Friend WithEvents spradioButton As RadioButton
    Friend WithEvents pradioButton As RadioButton
    Friend WithEvents labCheckbox As CheckBox
    Friend WithEvents xraycheckBox As CheckBox
    Friend WithEvents surgerycheckBox As CheckBox
    Friend WithEvents patientsnameTextbox As TextBox
    Friend WithEvents wardTextbox As TextBox
    Friend WithEvents treatmentTextbox As TextBox
    Friend WithEvents subtotalTextbox As TextBox
    Friend WithEvents vatTextbox As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents daysadmittedLabel As Label
    Friend WithEvents wardLabel As Label
    Friend WithEvents treatmentLabel As Label
    Friend WithEvents subtotalLabel As Label
    Friend WithEvents numericupdown As NumericUpDown
    Friend WithEvents vatLabel As Label
    Friend WithEvents finalbillLabel As Label
    Friend WithEvents finalbillTextbox As TextBox
    Friend WithEvents billcalculateButton As Button
    Friend WithEvents clearButton As Button
    Friend WithEvents backButton As Button
End Class
