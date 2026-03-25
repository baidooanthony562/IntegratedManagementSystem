<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FORM1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        usernameLabel = New Label()
        passwordLabel = New Label()
        loginButton = New Button()
        closeButton = New Button()
        usernameTextbox = New TextBox()
        passwordTextbox = New TextBox()
        SuspendLayout()
        ' 
        ' usernameLabel
        ' 
        usernameLabel.AutoSize = True
        usernameLabel.Location = New Point(103, 39)
        usernameLabel.Name = "usernameLabel"
        usernameLabel.Size = New Size(102, 25)
        usernameLabel.TabIndex = 0
        usernameLabel.Text = "Username:"
        ' 
        ' passwordLabel
        ' 
        passwordLabel.AutoSize = True
        passwordLabel.Location = New Point(103, 152)
        passwordLabel.Name = "passwordLabel"
        passwordLabel.Size = New Size(97, 25)
        passwordLabel.TabIndex = 1
        passwordLabel.Text = "Password:"
        ' 
        ' loginButton
        ' 
        loginButton.BackColor = Color.CornflowerBlue
        loginButton.Location = New Point(131, 258)
        loginButton.Name = "loginButton"
        loginButton.Size = New Size(240, 66)
        loginButton.TabIndex = 2
        loginButton.Text = "Login"
        loginButton.UseVisualStyleBackColor = False
        ' 
        ' closeButton
        ' 
        closeButton.BackColor = Color.Red
        closeButton.Location = New Point(433, 271)
        closeButton.Name = "closeButton"
        closeButton.Size = New Size(221, 53)
        closeButton.TabIndex = 3
        closeButton.Text = "Close"
        closeButton.UseVisualStyleBackColor = False
        ' 
        ' usernameTextbox
        ' 
        usernameTextbox.Location = New Point(276, 33)
        usernameTextbox.Name = "usernameTextbox"
        usernameTextbox.Size = New Size(272, 31)
        usernameTextbox.TabIndex = 4
        ' 
        ' passwordTextbox
        ' 
        passwordTextbox.Location = New Point(276, 146)
        passwordTextbox.Name = "passwordTextbox"
        passwordTextbox.PasswordChar = "*"c
        passwordTextbox.Size = New Size(272, 31)
        passwordTextbox.TabIndex = 5
        ' 
        ' FORM1
        ' 
        AutoScaleDimensions = New SizeF(11F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(880, 450)
        Controls.Add(passwordTextbox)
        Controls.Add(usernameTextbox)
        Controls.Add(closeButton)
        Controls.Add(loginButton)
        Controls.Add(passwordLabel)
        Controls.Add(usernameLabel)
        Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Name = "FORM1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "LOGIN"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents usernameLabel As Label
    Friend WithEvents passwordLabel As Label
    Friend WithEvents loginButton As Button
    Friend WithEvents closeButton As Button
    Friend WithEvents usernameTextbox As TextBox
    Friend WithEvents passwordTextbox As TextBox

End Class
