Public Class Create_account_form
    Dim das As dashboard = New dashboard
    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles create_checkbox.CheckedChanged
        If create_checkbox.Checked Then
            txtcreate_password.UseSystemPasswordChar = False
            txtcreate_comfirmpwd.UseSystemPasswordChar = False
        Else
            txtcreate_password.UseSystemPasswordChar = True
            txtcreate_comfirmpwd.UseSystemPasswordChar = True
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnback.Click
        authentication_form.Show()
        Me.Hide()

    End Sub

    Private Sub btncreate_Click(sender As Object, e As EventArgs) Handles btncreate.Click
        Dim Sql = New sql_controll
        Dim b As Boolean
        Dim adm As String = "Admin"
        Dim act As String = "Active"
        If Len(txtcreate_password.Text) < 8 Then
            MsgBox("Please choose a strong password")
        Else
            If txtcreate_password.Text = txtcreate_comfirmpwd.Text Then
                If admin.Checked = False And active.Checked = False Then
                    MsgBox("This privilige is require ...")
                    btncreate.Enabled = False
                ElseIf admin.Checked = True And active.Checked = False Then
                    Sql.Retrievedata(txtcreate_user.Text, txtcreate_password.Text)
                    If Sql.dataset.Tables(0).Rows.Count > 0 Then
                        MsgBox("This user is exist already.")
                    Else
                        Sql.mycon.Open()
                        If Sql.Insert(txtcreate_user.Text, txtcreate_password.Text, adm) = True Then
                            MsgBox("Create Account Success...")
                            das.ptxtusername = txtcreate_user.Text
                            das.ptxtpassword = txtcreate_password.Text
                            das.Show()
                            Me.Hide()
                            Sql.mycon.Close()
                        Else
                            MsgBox("Creating Acount Fail...")
                        End If
                    End If
                ElseIf admin.Checked = False And active.Checked = True Then
                    Sql.Retrievedata(txtcreate_user.Text, txtcreate_password.Text)
                    If Sql.dataset.Tables(0).Rows.Count > 0 Then
                        MsgBox("This user is exist already.")
                    Else
                        b = Sql.Insert(txtcreate_user.Text, txtcreate_password.Text, act)
                        If b = True Then
                            MsgBox("Create Account Success...")
                            das.ptxtusername = txtcreate_user.Text
                            das.ptxtpassword = txtcreate_password.Text
                            das.Show()
                            Me.Hide()
                        Else
                            MsgBox("Creating Acount Fail...")
                        End If
                    End If
                End If
            Else
                MsgBox("Your confirm password is incorrect !")
            End If
        End If
    End Sub

    Private Sub admin_CheckedChanged(sender As Object, e As EventArgs) Handles admin.CheckedChanged
        If admin.Checked = True Then
            admin.Enabled = True
            active.Enabled = False
            btncreate.Enabled = True
        Else
            admin.Enabled = False
            admin.Enabled = True
            active.Enabled = True
            btncreate.Enabled = False
        End If
    End Sub

    Private Sub active_CheckedChanged(sender As Object, e As EventArgs) Handles active.CheckedChanged
        If active.Checked = True Then
            active.Enabled = True
            admin.Enabled = False
            btncreate.Enabled = True
        Else
            active.Enabled = False
            active.Enabled = True
            admin.Enabled = True
            btncreate.Enabled = False
        End If
    End Sub
End Class
