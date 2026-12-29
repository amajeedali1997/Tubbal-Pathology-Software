Imports Microsoft.VisualBasic.ApplicationServices

Namespace My

    Partial Friend Class MyApplication

        ''' <summary>
        ''' Prepares the database and, on a new installation, asks for the administrator account.
        ''' The installer runs "Tubbal.exe /setup", which does only this and then exits.
        ''' </summary>
        Private Sub MyApplication_Startup(sender As Object, e As StartupEventArgs) Handles Me.Startup
            Try
                EnsureDatabase()
                If Not AdminExists() Then
                    Using setup As New frm_setup()
                        If setup.ShowDialog() <> DialogResult.OK Then e.Cancel = True
                    End Using
                End If
            Catch ex As Exception
                MessageBox.Show("Tubbal could not open its database:" & vbCrLf & DatabaseFile & vbCrLf & vbCrLf & ex.Message,
                                "Tubbal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                e.Cancel = True
            End Try
            If e.CommandLine.Contains("/setup") Then e.Cancel = True
        End Sub

        Private Sub MyApplication_StartupNextInstance(sender As Object, e As StartupNextInstanceEventArgs) Handles Me.StartupNextInstance
            e.BringToForeground = True
        End Sub

    End Class

End Namespace
