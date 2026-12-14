Module MessageExceptions
    Public Sub HandleFatalException(message As String, ex As Exception)
        HandleException(
            message &
            Environment.NewLine &
            Environment.NewLine &
            "Exiting...",
            "FATAL",
            ex
        )
        Environment.Exit(1)
    End Sub

    Public Sub HandleNormalException(message As String, ex As Exception)
        HandleException(
            message,
            "ERROR",
            ex
        )
    End Sub

    Public Sub HandleException(message As String, messageTitle As String, ex As Exception)
        MessageBox.Show(
            message & ": " & ex.Message,
            messageTitle,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        )
    End Sub
End Module
