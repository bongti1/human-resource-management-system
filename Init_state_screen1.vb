Public Class Init_state_screen1
    Dim sql As sql_controll = New sql_controll
    Private Sub Init_state_screen1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnnext_Click(sender As Object, e As EventArgs) Handles btnnext.Click
        sql.mycon.Open()
        sql.Init_state_screen()
        If sql.dataset.Tables(0).Rows.Count > 0 Then
            authentication_form.Show()
            Me.Hide()
        Else
            Create_account_form.Show()
            Me.Hide()
        End If
        sql.mycon.Close()
    End Sub

    Private Sub btnexit_Click(sender As Object, e As EventArgs) Handles btnexit.Click
        Me.Dispose()
    End Sub
End Class