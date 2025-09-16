Public Class authentication_form
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub authentication_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnlog_Click(sender As Object, e As EventArgs) Handles btnlog.Click
        Dim Sql As sql_controll = New sql_controll
        Sql.Retrievedata(txtuser.Text, txtpassword.Text)
        If Sql.dataset.Tables(0).Rows.Count > 0 And Sql.dataset.Tables(0).Columns.Count > 0 Then
            MsgBox("Successfully Log in")
            Dim das As dashboard = New dashboard
            das.ptxtusername = txtuser.Text
            das.ptxtpassword = txtpassword.Text
            das.Show()
            Me.Hide()
            loginClear()
        Else
                MsgBox("Authentication is invalid !")
        End If
    End Sub
    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles checkbox_pwd.CheckedChanged
        If checkbox_pwd.Checked Then
            txtpassword.UseSystemPasswordChar = False
        Else
            txtpassword.UseSystemPasswordChar = True
        End If
    End Sub

    Private Sub txtuser_TextChanged(sender As Object, e As EventArgs) Handles txtuser.TextChanged

    End Sub
    Public Sub loginClear()
        txtuser.Clear()
        txtpassword.Clear()
        If checkbox_pwd.Checked = True Then
            checkbox_pwd.Checked = False
        End If
    End Sub
End Class
