Public Class loaduser
    Dim sql As sql_controll = New sql_controll
    Public Property pdeltxtusername As String
    Public Property pdeltxtpassword As String
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        sql.mycon.Open()
        If sql.Searchuser(txtsearch.Text) = True Then
            viewuser.Rows.Clear()
            While (sql.dr.Read() = True)
                viewuser.Rows.Add(sql.dr.Item("username").ToString, sql.dr.Item("pass_word").ToString, sql.dr.Item("privilige").ToString)
            End While
            sql.mycon.Close()
        Else
            MsgBox("Search not found")
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick_1(sender As Object, e As DataGridViewCellEventArgs) Handles viewuser.CellContentClick
        Dim index As Integer
        index = e.RowIndex
        Dim selectedrow As DataGridViewRow
        selectedrow = viewuser.Rows(index)
        txtusername.Text = selectedrow.Cells(0).Value.ToString
        txtpassword.Text = selectedrow.Cells(1).Value.ToString
        txtprivilige.Text = selectedrow.Cells(2).Value.ToString
    End Sub

    Private Sub loaddata_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sql.mycon.Open()
        sql.Louduser()
        viewuser.Rows.Clear()
        While (sql.dr.Read() = True)
            viewuser.Rows.Add(sql.dr.Item("username").ToString, sql.dr.Item("pass_word").ToString, sql.dr.Item("privilige").ToString)
        End While
        sql.mycon.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If txtusername.Text = pdeltxtusername Then
            MsgBox("This user is in use.")
        Else
            If txtusername.Text = "" And txtpassword.Text <> "" And txtprivilige.Text <> "" Then
                MsgBox("Field user is empty...")
            ElseIf txtusername.Text <> "" And txtpassword.Text = "" And txtprivilige.Text <> "" Then
                MsgBox("Feild password is empty...")
            ElseIf txtusername.Text <> "" And txtpassword.Text <> "" And txtprivilige.Text = "" Then
                MsgBox("Feild privilige is empty...")
            ElseIf txtusername.Text = "" And txtpassword.Text = "" And txtprivilige.Text = "" Then
                MsgBox("All of fields are empty...")
            ElseIf txtusername.Text <> "" And txtpassword.Text = "" And txtprivilige.Text = "" Then
                MsgBox("Feild password and privilige are empty...")
            ElseIf txtusername.Text = "" And txtpassword.Text = "" And txtprivilige.Text <> "" Then
                MsgBox("Feild user and password are empty...")
            ElseIf txtusername.Text = "" And txtpassword.Text = "" And txtprivilige.Text = "" Then
                MsgBox("Feild user and privilige are empty...")
            Else
                If Len(txtpassword.Text) < 8 Then
                    MsgBox("Please choose a strong password")
                Else
                    If txtprivilige.Text = "Admin" Or txtprivilige.Text = "Active" Then
                        sql.mycon.Open()
                        If sql.UpdateUser(txtusername.Text, txtpassword.Text, txtprivilige.Text) = True Then
                            MsgBox("Update Successfully...")
                            sql.Louduser()
                            viewuser.Rows.Clear()
                            While (sql.dr.Read() = True)
                                viewuser.Rows.Add(sql.dr.Item("username").ToString, sql.dr.Item("pass_word").ToString, sql.dr.Item("privilige").ToString)
                            End While
                            Clearbox()
                            sql.mycon.Close()
                        Else
                            MsgBox("Updating Fail...")
                        End If
                    Else
                        MsgBox("Privilige must following these characters ('Admin') or ('Active'). Please try again...")
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles txtpassword.TextChanged

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub
    Public Sub Clearbox()
        txtusername.Clear()
        txtpassword.Clear()
        txtprivilige.Clear()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If txtusername.Text = pdeltxtusername Then
            MsgBox("This user is in use.")
            Exit Sub
        Else
            If txtusername.Text = "" Or txtpassword.Text = "" Or txtprivilige.Text = "" Then
                MsgBox("Please press on user which you want to delete...")
            Else
                sql.mycon.Open()
                If sql.DeleteUser(txtusername.Text) = True Then
                    MsgBox("Delete Successfully...")
                    sql.Louduser()
                    viewuser.Rows.Clear()
                    While (sql.dr.Read() = True)
                        viewuser.Rows.Add(sql.dr.Item("username").ToString, sql.dr.Item("pass_word").ToString, sql.dr.Item("privilige").ToString)
                    End While
                    sql.mycon.Close()
                    Clearbox()
                Else
                    MsgBox("Deleting Fail...")
                End If
            End If
        End If
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        sql.mycon.Open()
        sql.Louduser()
        viewuser.Rows.Clear()
        While (sql.dr.Read() = True)
            viewuser.Rows.Add(sql.dr.Item("username").ToString, sql.dr.Item("pass_word").ToString, sql.dr.Item("privilige").ToString)
        End While
        sql.mycon.Close()
    End Sub
    Private Sub btnadd_Click_1(sender As Object, e As EventArgs) Handles btnadd.Click
        If txtusername.Text = "" Then
            MsgBox("Username cannot Empty...")
        ElseIf txtpassword.Text = "" Then
            MsgBox("Password cannot Empty...")
        ElseIf txtprivilige.Text = "" Then
            MsgBox("Privilige cannot Empty...")
        Else
            If Len(txtpassword.Text) < 8 Then
                MsgBox("Please choose a strong password")
            Else
                If txtprivilige.Text = "Admin" Or txtprivilige.Text = "Active" Then
                    sql.mycon.Open()
                    If sql.Insert(txtusername.Text, txtpassword.Text, txtprivilige.Text) = True Then
                        MsgBox("User is added...")
                        sql.Louduser()
                        viewuser.Rows.Clear()
                        While (sql.dr.Read() = True)
                            viewuser.Rows.Add(sql.dr.Item("username").ToString, sql.dr.Item("pass_word").ToString, sql.dr.Item("privilige").ToString)
                        End While
                        Clearbox()
                    Else
                        MsgBox("Add user is fail...")
                    End If
                    sql.mycon.Close()
                Else
                    MsgBox("Privilige must following these characters ('Admin') or ('Active'). Please try again...")
                End If
            End If
            sql.mycon.Close()
        End If
    End Sub
End Class

