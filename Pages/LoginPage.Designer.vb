<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoginPage
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Panel_Login = New Panel()
        Button_Login = New Button()
        Label_TitleLogin = New Label()
        TextBox_Password = New TextBox()
        Label_Password = New Label()
        TextBox_Username = New TextBox()
        Label_Username = New Label()
        Label_Title = New Label()
        Panel_Login.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel_Login
        ' 
        Panel_Login.BackColor = SystemColors.ControlDark
        Panel_Login.Controls.Add(Button_Login)
        Panel_Login.Controls.Add(Label_TitleLogin)
        Panel_Login.Controls.Add(TextBox_Password)
        Panel_Login.Controls.Add(Label_Password)
        Panel_Login.Controls.Add(TextBox_Username)
        Panel_Login.Controls.Add(Label_Username)
        Panel_Login.Location = New Point(360, 259)
        Panel_Login.Name = "Panel_Login"
        Panel_Login.Size = New Size(360, 202)
        Panel_Login.TabIndex = 1
        ' 
        ' Button_Login
        ' 
        Button_Login.Location = New Point(133, 164)
        Button_Login.Name = "Button_Login"
        Button_Login.Size = New Size(94, 29)
        Button_Login.TabIndex = 5
        Button_Login.Text = "Login"
        Button_Login.UseVisualStyleBackColor = True
        ' 
        ' Label_TitleLogin
        ' 
        Label_TitleLogin.AutoSize = True
        Label_TitleLogin.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Label_TitleLogin.Location = New Point(116, 13)
        Label_TitleLogin.Name = "Label_TitleLogin"
        Label_TitleLogin.Size = New Size(129, 28)
        Label_TitleLogin.TabIndex = 4
        Label_TitleLogin.Text = "LOGIN PAGE"
        ' 
        ' TextBox_Password
        ' 
        TextBox_Password.Location = New Point(9, 131)
        TextBox_Password.Name = "TextBox_Password"
        TextBox_Password.Size = New Size(342, 27)
        TextBox_Password.TabIndex = 3
        TextBox_Password.UseSystemPasswordChar = True
        ' 
        ' Label_Password
        ' 
        Label_Password.AutoSize = True
        Label_Password.Location = New Point(9, 108)
        Label_Password.Name = "Label_Password"
        Label_Password.Size = New Size(70, 20)
        Label_Password.TabIndex = 2
        Label_Password.Text = "Password"
        ' 
        ' TextBox_Username
        ' 
        TextBox_Username.Location = New Point(9, 61)
        TextBox_Username.Name = "TextBox_Username"
        TextBox_Username.Size = New Size(342, 27)
        TextBox_Username.TabIndex = 1
        ' 
        ' Label_Username
        ' 
        Label_Username.AutoSize = True
        Label_Username.Location = New Point(9, 38)
        Label_Username.Name = "Label_Username"
        Label_Username.Size = New Size(75, 20)
        Label_Username.TabIndex = 0
        Label_Username.Text = "Username"
        ' 
        ' Label_Title
        ' 
        Label_Title.AutoSize = True
        Label_Title.Font = New Font("Segoe UI", 39F, FontStyle.Bold)
        Label_Title.Location = New Point(223, 108)
        Label_Title.Name = "Label_Title"
        Label_Title.Size = New Size(635, 87)
        Label_Title.TabIndex = 2
        Label_Title.Text = "Nelia's Eatery P.O.S."
        ' 
        ' LoginPage
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(Label_Title)
        Controls.Add(Panel_Login)
        Name = "LoginPage"
        Size = New Size(1080, 720)
        Panel_Login.ResumeLayout(False)
        Panel_Login.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel_Login As Panel
    Friend WithEvents Button_Login As Button
    Friend WithEvents Label_TitleLogin As Label
    Friend WithEvents TextBox_Password As TextBox
    Friend WithEvents Label_Password As Label
    Friend WithEvents TextBox_Username As TextBox
    Friend WithEvents Label_Username As Label
    Friend WithEvents Label_Title As Label

End Class
