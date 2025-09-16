Public Class Department
    Dim obj As sql_controll = New sql_controll
    Private Sub Department_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            obj.mycon.Open()
            Load_dep()
            obj.mycon.Close()
            obj.mycon.Open()
            obj.Department_manager()
            combo_dep_manager.DataSource = obj.dt
            combo_dep_manager.DisplayMember = "emp_id"
            combo_dep_manager.ValueMember = "emp_id"
            obj.mycon.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtid.TextChanged

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles Gridviewdepartment.CellContentClick
        Try
            Dim index As Integer
            index = e.RowIndex
            Dim selectedrow As DataGridViewRow
            selectedrow = Gridviewdepartment.Rows(index)
            txtid.Text = selectedrow.Cells(0).Value.ToString
            txtname.Text = selectedrow.Cells(1).Value.ToString
            combo_dep_manager.SelectedValue = selectedrow.Cells(2).Value.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        Try
            If txtid.Text = "" And txtname.Text = "" Then
                MsgBox("Please input the data into the textfields...", vbExclamation)
            ElseIf txtid.Text <> "" And IsNumeric(txtid.Text) = False Then
                MsgBox("Please check you datatype, department id should be numberic...", vbExclamation)
            ElseIf txtid.Text = "" Then
                MsgBox("Department id is require...", vbExclamation)
            ElseIf txtname.Text = "" Then
                MsgBox("please input the department name...", vbExclamation)
            ElseIf IsNumeric(txtname.Text) = True Then
                MsgBox("Department name must be the text...", vbExclamation)
            Else
                obj.mycon.Open()
                If obj.Department_Insert(txtid.Text, txtname.Text, combo_dep_manager.SelectedValue) = True Then
                    MsgBox("Adding Successful...")
                    Load_dep()
                    Clear()
                Else
                    MsgBox("Adding Fail...", vbExclamation)
                End If
                obj.mycon.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Load_dep()
        Try
            Gridviewdepartment.Rows.Clear()
            obj.load_dep()
            While (obj.dr.Read = True)
                Gridviewdepartment.Rows.Add(obj.dr.Item("dep_id").ToString, obj.dr.Item("dep_name").ToString, obj.dr.Item("dep_manager").ToString)
            End While
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Clear()
        txtid.Clear()
        txtname.Clear()
        combo_dep_manager.SelectedIndex = 1
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        Try
            If txtid.Text = "" And txtname.Text = "" Then
                MsgBox("Please press the specific index in the table to customize and update...", vbExclamation)
            ElseIf txtid.Text <> "" And IsNumeric(txtid.Text) = False Then
                MsgBox("Please check you datatype, department id should be numberic...", vbExclamation)
            ElseIf txtid.Text = "" Then
                MsgBox("Department id is require...", vbExclamation)
            ElseIf txtname.Text = "" Then
                MsgBox("please input the department name...", vbExclamation)
            ElseIf IsNumeric(txtname.Text) = True Then
                MsgBox("Department name must be the text...", vbExclamation)
            Else
                obj.mycon.Open()
                If obj.Department_Update(txtid.Text, txtname.Text, combo_dep_manager.SelectedValue) = True Then
                    MsgBox("Updating Successful...")
                    Load_dep()
                    Clear()
                Else
                    MsgBox("Updating Fail...", vbExclamation)
                End If
                obj.mycon.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        Try
            If txtid.Text = "" And txtname.Text = "" Then
                MsgBox("Please press the specific index in the table to delete...", vbExclamation)
            ElseIf txtid.Text <> "" And IsNumeric(txtid.Text) = False Then
                MsgBox("Please check you datatype, department id should be numberic...", vbExclamation)
            ElseIf txtid.Text = "" Then
                MsgBox("Department id is require...", vbExclamation)
            ElseIf txtname.Text = "" Then
                MsgBox("please input the department name...", vbExclamation)
            ElseIf IsNumeric(txtname.Text) = True Then
                MsgBox("Department name must be the text...", vbExclamation)
            Else
                obj.mycon.Open()
                If obj.Department_Delete(txtid.Text) = True Then
                    MsgBox("Deleting Successful...")
                    Load_dep()
                    Clear()
                Else
                    MsgBox("Deleting Fail...", vbExclamation)
                End If
                obj.mycon.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        obj.mycon.Open()
        Load_dep()
        obj.mycon.Close()
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        Dim counter As Integer = 0
        Try
            If txtsearch.Text = "" Then
                MsgBox("Please input the department id which you look for...", vbExclamation)
            ElseIf IsNumeric(txtsearch.text) = False Then
                MsgBox("Department id should be numberic...", vbExclamation)
            Else
                obj.mycon.Open()
                Gridviewdepartment.Rows.Clear()
                obj.Department_Search(txtsearch.Text)
                While (obj.dr.Read = True)
                    Gridviewdepartment.Rows.Add(obj.dr.Item("dep_id").ToString, obj.dr.Item("dep_name").ToString, obj.dr.Item("dep_manager").ToString)
                    counter = counter + 1
                End While
                obj.mycon.Close()
                If counter = 0 Then
                    MsgBox("Search not found...", vbExclamation)
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnclear_Click(sender As Object, e As EventArgs) Handles btnclear.Click
        Clear()
    End Sub
End Class