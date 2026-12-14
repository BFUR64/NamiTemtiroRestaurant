<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CashierEditItem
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CashierEditItem))
        Label_Quantity = New Label()
        TextBox_Quantity = New TextBox()
        Button_Save = New Button()
        SuspendLayout()
        ' 
        ' Label_Quantity
        ' 
        Label_Quantity.AutoSize = True
        Label_Quantity.Location = New Point(14, 15)
        Label_Quantity.Name = "Label_Quantity"
        Label_Quantity.Size = New Size(65, 20)
        Label_Quantity.TabIndex = 0
        Label_Quantity.Text = "Quantity"
        ' 
        ' TextBox_Quantity
        ' 
        TextBox_Quantity.Location = New Point(85, 12)
        TextBox_Quantity.Name = "TextBox_Quantity"
        TextBox_Quantity.Size = New Size(125, 27)
        TextBox_Quantity.TabIndex = 1
        ' 
        ' Button_Save
        ' 
        Button_Save.Location = New Point(155, 140)
        Button_Save.Name = "Button_Save"
        Button_Save.Size = New Size(94, 29)
        Button_Save.TabIndex = 2
        Button_Save.Text = "Save"
        Button_Save.UseMnemonic = False
        Button_Save.UseVisualStyleBackColor = True
        ' 
        ' CashierEditItem
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(261, 181)
        Controls.Add(Button_Save)
        Controls.Add(TextBox_Quantity)
        Controls.Add(Label_Quantity)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MdiChildrenMinimizedAnchorBottom = False
        Name = "CashierEditItem"
        StartPosition = FormStartPosition.CenterScreen
        Text = "CashierEditItem"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label_Quantity As Label
    Friend WithEvents TextBox_Quantity As TextBox
    Friend WithEvents Button_Save As Button
End Class
