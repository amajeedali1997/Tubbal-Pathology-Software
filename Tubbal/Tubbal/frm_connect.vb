''' <summary>Asks once whether Tubbal may use the internet. Nothing is sent before the answer.</summary>
Public Class frm_connect

    Private Sub frm_connect_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = AppIcon()
    End Sub

    Private Sub btn_allow_Click(sender As Object, e As EventArgs) Handles btn_allow.Click
        DialogResult = DialogResult.OK
    End Sub

    ''' <summary>Closing the window counts as "No thanks", so that the question is asked only once.</summary>
    Public Shared Sub Ask(owner As Form)
        Try
            Dim allowed As Boolean
            Using f As New frm_connect()
                allowed = f.ShowDialog(owner) = DialogResult.OK
            End Using
            ChangeConnectSettings(Sub(s)
                                      s.Asked = True
                                      s.Usage = allowed
                                      s.Notices = allowed
                                  End Sub)
            If Not allowed Then Return
            Using f As New frm_register()
                f.ShowDialog(owner)
            End Using
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

End Class
