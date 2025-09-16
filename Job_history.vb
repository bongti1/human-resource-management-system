Public Class Job_history
    Dim obj As sql_controll = New sql_controll
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles Gridviewjobhistory.CellContentClick
        Try
            Dim index As Integer
            index = e.RowIndex
            Dim selectedrow As DataGridViewRow
            selectedrow = Gridviewjobhistory.Rows(index)
            txtjobhistoryid.Text = selectedrow.Cells(0).Value.ToString
            comboemp_id.SelectedValue = selectedrow.Cells(1).Value.ToString
            txtstartdate.Value = selectedrow.Cells(2).Value.ToString
            txtenddate.Value = selectedrow.Cells(3).Value.ToString
            combo_job_history_id.SelectedValue = selectedrow.Cells(4).Value.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        Try
            If txtjobhistoryid.Text = "" Then
                MsgBox("Job History ID Cannot be Blank...", vbInformation)
            Else
                Try
                    obj.mycon.Open()
                    If obj.Job_History(txtjobhistoryid.Text, comboemp_id.SelectedValue, txtstartdate.Value, txtenddate.Value, combo_job_history_id.SelectedValue) = True Then
                        MsgBox("Adding Successful...")
                        Gridviewjobhistory.Rows.Clear()
                        load_jobhistory()
                        Clear()
                    Else
                        MsgBox("Adding Fail...")
                    End If
                    obj.mycon.Close()
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub load_jobhistory()
        Try
            obj.Load_Jobhistory()
            While (obj.dr.Read = True)
                Gridviewjobhistory.Rows.Add(obj.dr.Item("job_history_id").ToString, obj.dr.Item("employee_id").ToString, obj.dr.Item("startdate").ToString, obj.dr.Item("enddate").ToString, obj.dr.Item("all_job_history_id").ToString)
            End While
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Clear()
        txtjobhistoryid.Clear()
        comboemp_id.SelectedValue = 1
        txtstartdate.ResetText()
        txtenddate.ResetText()
        combo_job_history_id.SelectedValue = 1
    End Sub

    Private Sub Job_history_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        obj.mycon.Open()
        obj.Jobhistory_load_empid()
        comboemp_id.DataSource = obj.dt
        comboemp_id.DisplayMember = "emp_id"
        comboemp_id.ValueMember = "emp_id"
        obj.Load_Jobhistory_id()
        combo_job_history_id.DataSource = obj.dt
        combo_job_history_id.DisplayMember = "job_id"
        combo_job_history_id.ValueMember = "job_id"
        load_jobhistory()
        obj.mycon.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Clear()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            obj.mycon.Open()
            Gridviewjobhistory.Rows.Clear()
            load_jobhistory()
            obj.mycon.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        Try
            If txtjobhistoryid.Text = "" Then
                MsgBox("Please press on the specific index in the table to customize and update...", vbInformation)
            Else
                Try
                    obj.mycon.Open()
                    If obj.Jobhistory_Update(txtjobhistoryid.Text, comboemp_id.SelectedValue, txtstartdate.Value, txtenddate.Value, combo_job_history_id.SelectedValue) = True Then
                        MsgBox("Updating Successful...")
                        Clear()
                        Gridviewjobhistory.Rows.Clear()
                        load_jobhistory()
                    Else
                        MsgBox("Updateing Fail...")
                    End If
                    obj.mycon.Close()
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        Try
            If txtjobhistoryid.Text = "" Then
                MsgBox("Please press on the specific index in the table to delete...", vbInformation)
            Else
                Try
                    obj.mycon.Open()
                    If obj.Jobhistory_Delete(txtjobhistoryid.Text) = True Then
                        MsgBox("deleting Successful...")
                        Clear()
                        Gridviewjobhistory.Rows.Clear()
                        load_jobhistory()
                        obj.mycon.Close()
                    Else
                        MsgBox("Deleting Fail...")
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        Dim counter As Integer = 0
        Try
            If txtsearch.Text <> "" And IsNumeric(txtsearch.Text) = True Then
                obj.mycon.Open()
                If obj.Jobhistory_Search(txtsearch.Text) = True Then
                    Gridviewjobhistory.Rows.Clear()
                    While (obj.dr.Read = True)
                        Gridviewjobhistory.Rows.Add(obj.dr.Item("job_history_id").ToString, obj.dr.Item("employee_id").ToString, obj.dr.Item("startdate").ToString, obj.dr.Item("enddate").ToString, obj.dr.Item("all_job_history_id").ToString)
                        counter = +1
                    End While
                    obj.mycon.Close()
                    If counter = 0 Then
                        MsgBox("Search not Found...")
                    End If
                End If
            ElseIf txtsearch.Text = "" Then
                MsgBox("Please Enter the Job History ID in textfield search...")
            ElseIf IsNumeric(txtsearch.Text) = False Then
                MsgBox("Job History ID should be the type of numberic...")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnposition_Click(sender As Object, e As EventArgs) Handles btnposition.Click
        Position.Show()
        Me.Hide()
    End Sub
End Class