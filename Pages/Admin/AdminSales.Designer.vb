<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AdminSales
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AdminSales))
        DataGridView_MonthlySales = New DataGridView()
        DateTimePicker_MonthlySales = New DateTimePicker()
        Label_Monthly = New Label()
        DataGridView_YearlySales = New DataGridView()
        Label_Yearly = New Label()
        DateTimePicker_YearlySales = New DateTimePicker()
        CType(DataGridView_MonthlySales, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView_YearlySales, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView_MonthlySales
        ' 
        DataGridView_MonthlySales.AllowUserToAddRows = False
        DataGridView_MonthlySales.AllowUserToDeleteRows = False
        DataGridView_MonthlySales.AllowUserToResizeColumns = False
        DataGridView_MonthlySales.AllowUserToResizeRows = False
        DataGridView_MonthlySales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView_MonthlySales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView_MonthlySales.Location = New Point(12, 45)
        DataGridView_MonthlySales.MultiSelect = False
        DataGridView_MonthlySales.Name = "DataGridView_MonthlySales"
        DataGridView_MonthlySales.ReadOnly = True
        DataGridView_MonthlySales.RowHeadersVisible = False
        DataGridView_MonthlySales.RowHeadersWidth = 51
        DataGridView_MonthlySales.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView_MonthlySales.Size = New Size(385, 393)
        DataGridView_MonthlySales.TabIndex = 0
        ' 
        ' DateTimePicker_MonthlySales
        ' 
        DateTimePicker_MonthlySales.CustomFormat = "MMM-yyyy"
        DateTimePicker_MonthlySales.Format = DateTimePickerFormat.Custom
        DateTimePicker_MonthlySales.Location = New Point(81, 12)
        DateTimePicker_MonthlySales.Name = "DateTimePicker_MonthlySales"
        DateTimePicker_MonthlySales.Size = New Size(111, 27)
        DateTimePicker_MonthlySales.TabIndex = 1
        ' 
        ' Label_Monthly
        ' 
        Label_Monthly.AutoSize = True
        Label_Monthly.Location = New Point(12, 17)
        Label_Monthly.Name = "Label_Monthly"
        Label_Monthly.Size = New Size(63, 20)
        Label_Monthly.TabIndex = 2
        Label_Monthly.Text = "Monthly"
        ' 
        ' DataGridView_YearlySales
        ' 
        DataGridView_YearlySales.AllowUserToAddRows = False
        DataGridView_YearlySales.AllowUserToDeleteRows = False
        DataGridView_YearlySales.AllowUserToResizeColumns = False
        DataGridView_YearlySales.AllowUserToResizeRows = False
        DataGridView_YearlySales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView_YearlySales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView_YearlySales.Location = New Point(403, 45)
        DataGridView_YearlySales.MultiSelect = False
        DataGridView_YearlySales.Name = "DataGridView_YearlySales"
        DataGridView_YearlySales.ReadOnly = True
        DataGridView_YearlySales.RowHeadersVisible = False
        DataGridView_YearlySales.RowHeadersWidth = 51
        DataGridView_YearlySales.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView_YearlySales.Size = New Size(385, 393)
        DataGridView_YearlySales.TabIndex = 3
        ' 
        ' Label_Yearly
        ' 
        Label_Yearly.AutoSize = True
        Label_Yearly.Location = New Point(403, 17)
        Label_Yearly.Name = "Label_Yearly"
        Label_Yearly.Size = New Size(48, 20)
        Label_Yearly.TabIndex = 4
        Label_Yearly.Text = "Yearly"
        ' 
        ' DateTimePicker_YearlySales
        ' 
        DateTimePicker_YearlySales.CustomFormat = "yyyy"
        DateTimePicker_YearlySales.Format = DateTimePickerFormat.Custom
        DateTimePicker_YearlySales.Location = New Point(457, 12)
        DateTimePicker_YearlySales.Name = "DateTimePicker_YearlySales"
        DateTimePicker_YearlySales.Size = New Size(78, 27)
        DateTimePicker_YearlySales.TabIndex = 5
        ' 
        ' AdminSales
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(DateTimePicker_YearlySales)
        Controls.Add(Label_Yearly)
        Controls.Add(DataGridView_YearlySales)
        Controls.Add(Label_Monthly)
        Controls.Add(DateTimePicker_MonthlySales)
        Controls.Add(DataGridView_MonthlySales)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "AdminSales"
        StartPosition = FormStartPosition.CenterScreen
        Text = "AdminSales"
        CType(DataGridView_MonthlySales, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView_YearlySales, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView_MonthlySales As DataGridView
    Friend WithEvents DateTimePicker_MonthlySales As DateTimePicker
    Friend WithEvents Label_Monthly As Label
    Friend WithEvents DataGridView_YearlySales As DataGridView
    Friend WithEvents Label_Yearly As Label
    Friend WithEvents DateTimePicker_YearlySales As DateTimePicker
End Class
