<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CashierHistory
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CashierHistory))
        DataGridView_History = New DataGridView()
        DateTimePicker_History = New DateTimePicker()
        CType(DataGridView_History, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView_History
        ' 
        DataGridView_History.AllowUserToAddRows = False
        DataGridView_History.AllowUserToDeleteRows = False
        DataGridView_History.AllowUserToResizeRows = False
        DataGridView_History.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView_History.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView_History.Location = New Point(12, 45)
        DataGridView_History.MultiSelect = False
        DataGridView_History.Name = "DataGridView_History"
        DataGridView_History.ReadOnly = True
        DataGridView_History.RowHeadersVisible = False
        DataGridView_History.RowHeadersWidth = 51
        DataGridView_History.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView_History.Size = New Size(776, 393)
        DataGridView_History.TabIndex = 0
        ' 
        ' DateTimePicker_History
        ' 
        DateTimePicker_History.Location = New Point(12, 12)
        DateTimePicker_History.Name = "DateTimePicker_History"
        DateTimePicker_History.Size = New Size(250, 27)
        DateTimePicker_History.TabIndex = 1
        ' 
        ' CashierHistory
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(DateTimePicker_History)
        Controls.Add(DataGridView_History)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "CashierHistory"
        StartPosition = FormStartPosition.CenterScreen
        Text = "CashierHistory"
        CType(DataGridView_History, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents DataGridView_History As DataGridView
    Friend WithEvents DateTimePicker_History As DateTimePicker
End Class
