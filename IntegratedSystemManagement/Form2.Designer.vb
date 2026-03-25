<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FORM2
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
        studentPicturebox = New PictureBox()
        hospitalPicturebox = New PictureBox()
        hospitalbillButton = New Button()
        studentloanButton = New Button()
        logoutButton = New Button()
        CType(studentPicturebox, ComponentModel.ISupportInitialize).BeginInit()
        CType(hospitalPicturebox, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' studentPicturebox
        ' 
        studentPicturebox.Image = My.Resources.Resources.WhatsApp_Image_2026_03_24_at_10_05_34_AM
        studentPicturebox.Location = New Point(394, 12)
        studentPicturebox.Name = "studentPicturebox"
        studentPicturebox.Size = New Size(238, 199)
        studentPicturebox.SizeMode = PictureBoxSizeMode.CenterImage
        studentPicturebox.TabIndex = 0
        studentPicturebox.TabStop = False
        ' 
        ' hospitalPicturebox
        ' 
        hospitalPicturebox.Image = My.Resources.Resources.WhatsApp_Image_2026_03_24_at_10_05_35_AM
        hospitalPicturebox.Location = New Point(26, 12)
        hospitalPicturebox.Name = "hospitalPicturebox"
        hospitalPicturebox.Size = New Size(235, 199)
        hospitalPicturebox.SizeMode = PictureBoxSizeMode.CenterImage
        hospitalPicturebox.TabIndex = 1
        hospitalPicturebox.TabStop = False
        ' 
        ' hospitalbillButton
        ' 
        hospitalbillButton.BackColor = Color.CornflowerBlue
        hospitalbillButton.Location = New Point(70, 258)
        hospitalbillButton.Name = "hospitalbillButton"
        hospitalbillButton.Size = New Size(144, 41)
        hospitalbillButton.TabIndex = 2
        hospitalbillButton.Text = "Hospital Bill"
        hospitalbillButton.UseVisualStyleBackColor = False
        ' 
        ' studentloanButton
        ' 
        studentloanButton.BackColor = Color.CornflowerBlue
        studentloanButton.Location = New Point(459, 258)
        studentloanButton.Name = "studentloanButton"
        studentloanButton.Size = New Size(147, 41)
        studentloanButton.TabIndex = 3
        studentloanButton.Text = "Student Loan"
        studentloanButton.UseVisualStyleBackColor = False
        ' 
        ' logoutButton
        ' 
        logoutButton.BackColor = Color.Red
        logoutButton.Location = New Point(673, 376)
        logoutButton.Name = "logoutButton"
        logoutButton.Size = New Size(163, 47)
        logoutButton.TabIndex = 4
        logoutButton.Text = "Logout"
        logoutButton.UseVisualStyleBackColor = False
        ' 
        ' FORM2
        ' 
        AutoScaleDimensions = New SizeF(11F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(880, 450)
        Controls.Add(logoutButton)
        Controls.Add(studentloanButton)
        Controls.Add(hospitalbillButton)
        Controls.Add(hospitalPicturebox)
        Controls.Add(studentPicturebox)
        Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Name = "FORM2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "DASHBOARD"
        CType(studentPicturebox, ComponentModel.ISupportInitialize).EndInit()
        CType(hospitalPicturebox, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents studentPicturebox As PictureBox
    Friend WithEvents hospitalPicturebox As PictureBox
    Friend WithEvents hospitalbillButton As Button
    Friend WithEvents studentloanButton As Button
    Friend WithEvents logoutButton As Button
End Class
