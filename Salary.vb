Public Class Salary
    Dim obj As sql_controll = New sql_controll
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        Try
            If txtsalaryid.Text = "" And txtsalary.Text = "" Then
                MsgBox("Please input the data into the textfields...", vbExclamation)
            ElseIf txtsalaryid.Text <> "" And IsNumeric(txtsalaryid.Text) = False Then
                MsgBox("Employee id must be numberic...")
            ElseIf txtsalary.Text <> "" And IsNumeric(txtsalary.Text) = False Then
                MsgBox("Salary should be numberic...")
            Else
                obj.mycon.Open()
                If obj.Salary_Insert(txtsalaryid.Text, comboemp_id.SelectedValue, txtsalary.Text, txtstartdate.Value, txtenddate.Value) = True Then
                    MsgBox("Adding successful...")
                    loudsalary()
                    Clear()
                Else
                    MsgBox(" Adding Fail...")
                End If
                obj.mycon.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles Grideviewsalary.CellContentClick
        Try
            Dim index As Integer
            index = e.RowIndex
            Dim selectedrow As DataGridViewRow
            selectedrow = Grideviewsalary.Rows(index)
            txtsalaryid.Text = selectedrow.Cells(0).Value.ToString
            comboemp_id.SelectedValue = selectedrow.Cells(1).Value.ToString
            txtsalary.Text = selectedrow.Cells(2).Value.ToString
            txtstartdate.Value = selectedrow.Cells(3).Value.ToString
            txtenddate.Value = selectedrow.Cells(4).Value.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub loudsalary()
        Try
            Grideviewsalary.Rows.Clear()
            obj.Load_salary()
            While (obj.dr.Read() = True)
                Grideviewsalary.Rows.Add(obj.dr.Item("id").ToString, obj.dr.Item("employeeid").ToString, obj.dr.Item("salary").ToString, obj.dr.Item("startdate").ToString, obj.dr.Item("enddate").ToString)
            End While
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Salary_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            obj.mycon.Open()
            obj.Salary_loademployee()
            comboemp_id.DataSource = obj.dt
            comboemp_id.DisplayMember = "emp_id"
            comboemp_id.ValueMember = "emp_id"
            loudsalary()
            obj.mycon.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Clear()
        txtsalaryid.Clear()
        comboemp_id.SelectedValue = 1
        txtsalary.Clear()
        txtstartdate.ResetText()
        txtenddate.ResetText()
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        Try
            If txtsalaryid.Text = "" And txtsalary.Text = "" Then
                MsgBox("Please press on the specific index in the table to customize and update...", vbExclamation)
            ElseIf txtsalaryid.Text <> "" And IsNumeric(txtsalaryid.Text) = False Then
                MsgBox("Employee id must be numberic...")
            ElseIf txtsalary.Text <> "" And IsNumeric(txtsalary.Text) = False Then
                MsgBox("Salary should be numberic...")
            Else
                obj.mycon.Open()
                If obj.Salary_Update(txtsalaryid.Text, comboemp_id.SelectedValue, txtsalary.Text, txtstartdate.Value, txtenddate.Value) = True Then
                    MsgBox("Updating Successful...")
                    loudsalary()
                    Clear()
                Else
                    MsgBox("Updating Fail...")
                End If
                obj.mycon.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        Try
            If txtsalaryid.Text = "" And txtsalary.Text = "" Then
                MsgBox("Please press on the specific index in the table to delete...", vbExclamation)
            ElseIf txtsalaryid.Text <> "" And IsNumeric(txtsalaryid.Text) = False Then
                MsgBox("Employee id must be numberic...")
            ElseIf txtsalary.Text <> "" And IsNumeric(txtsalary.Text) = False Then
                MsgBox("Salary should be numberic...")
            Else
                obj.mycon.Open()
                If obj.Salary_Delete(txtsalaryid.Text) = True Then
                    MsgBox("Deleting Successful...")
                    loudsalary()
                    Clear()
                Else
                    MsgBox("Deletign Fail...")
                End If
                obj.mycon.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        Dim counter As Integer
        Try
            If txtsearch.Text = "" Then
                MsgBox("Please input salary id into the txtfield search...", vbExclamation)
            ElseIf IsNumeric(txtsearch.Text) = False Then
                MsgBox("Salary id should be numberic...")
            ElseIf txtsearch.Text <> "" And IsNumeric(txtsearch.Text) = True Then
                obj.mycon.Open()
                Grideviewsalary.Rows.Clear()
                If obj.Salary_Search(txtsearch.Text) = True Then
                    While (obj.dr.Read = True)
                        Grideviewsalary.Rows.Add(obj.dr.Item("id").ToString, obj.dr.Item("employeeid").ToString, obj.dr.Item("salary").ToString, obj.dr.Item("startdate").ToString, obj.dr.Item("enddate").ToString)
                        counter = counter + 1
                    End While
                    If counter = 0 Then
                        MsgBox("Search not found...", vbExclamation)
                    End If
                End If
                obj.mycon.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub TextBox1_TextChanged_1(sender As Object, e As EventArgs) Handles txtsearch.TextChanged

    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        obj.mycon.Open()
        loudsalary()
        obj.mycon.Close()
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles btncleartxt.Click
        Clear()
    End Sub

    Private Sub comboemp_id_SelectedIndexChanged(sender As Object, e As EventArgs) Handles comboemp_id.SelectedIndexChanged

    End Sub
End Class