Module Navigator
    Public Sub NavigateTo(userControl As UserControl, Optional panel As Panel = Nothing)
        If panel Is Nothing Then
            panel = MainForm.Panel_MainForm
        End If

        While panel.Controls.Count > 0
            panel.Controls(0).Dispose()
        End While

        userControl.Dock = DockStyle.Fill
        panel.Controls.Add(userControl)
    End Sub
End Module
