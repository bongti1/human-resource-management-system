Public Class Position
    Dim obj As sql_controll = New sql_controll
    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub

    Private Sub btnclear_Click(sender As Object, e As EventArgs) Handles btnclear.Click
        Clear()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles Gridviewposition.CellContentClick
        Dim index As Integer
        index = e.RowIndex
        Dim seletedrow As DataGridViewRow
        seletedrow = Gridviewposition.Rows(index)
        txtjobid.Text = seletedrow.Cells(0).Value.ToString
        txtjobtitle.Text = seletedrow.Cells(1).Value.ToString
        txtminsalary.Text = seletedrow.Cells(2).Value.ToString
        txtmixsalary.Text = seletedrow.Cells(3).Value.ToString
    End Sub
    Private Sub Clear()
        txtjobid.Clear()
        txtjobtitle.Clear()
        txtminsalary.Clear()
        txtmixsalary.Clear()
    End Sub

    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        Try
            If txtjobid.Text = "" Or txtjobtitle.Text = "" Or txtminsalary.Text = "" Or txtmixsalary.Text = "" Then
                MsgBox("Please check the fields, make sure no one empty...", vbExclamation)
            ElseIf IsNumeric(txtjobid.Text) = False Or IsNumeric(txtjobtitle.Text) = True Or IsNumeric(txtminsalary.Text) = False Or IsNumeric(txtmixsalary.Text) = False Then
                MsgBox("Please check agian, verify your types of input...")
            Else
                obj.mycon.Open()
                If obj.Position_insert(txtjobid.Text, txtjobtitle.Text, txtminsalary.Text, txtmixsalary.Text) = True Then
                    MsgBox("Adding Successful...")
                    Gridviewposition.Rows.Clear()
                    Load_position("select *from tb_position")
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
    Private Sub Load_position(mysql As String)
        obj.Load_position(mysql)
        While obj.dr.Read = True
            Gridviewposition.Rows.Add(obj.dr.Item("job_id").ToString, obj.dr.Item("job_title").ToString, obj.dr.Item("min_salary").ToString, obj.dr.Item("mix_salary").ToString)
        End While
    End Sub

    Private Sub Posistion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Gridviewposition.Rows.Clear()
        obj.mycon.Open()
        Load_position("select *from tb_position")
        obj.mycon.Close()
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        obj.mycon.Open()
        Gridviewposition.Rows.Clear()
        Load_position("select *from tb_position")
        obj.mycon.Close()
    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        Dim counter As String = 0
        Try
            obj.mycon.Open()
            If txtsearch.Text = "" Then
                MsgBox("Please input the job id into the textfield search ...", vbCritical)
            ElseIf IsNumeric(txtsearch.Text) = False Then
                MsgBox("Job id should be numberic ...", vbExclamation)
            Else
                Gridviewposition.Rows.Clear()
                obj.Load_position("select *from tb_position where job_id = '" & txtsearch.Text & "' ")
                While obj.dr.Read = True
                    Gridviewposition.Rows.Add(obj.dr.Item("job_id").ToString, obj.dr.Item("job_title").ToString, obj.dr.Item("min_salary").ToString, obj.dr.Item("mix_salary").ToString)
                    counter = counter + 1
                End While
                If counter = 0 Then
                    MsgBox("Search not found ...", vbExclamation)
                End If
            End If
            obj.mycon.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        Try
            If txtjobid.Text = "" Or txtjobtitle.Text = "" Or txtminsalary.Text = "" Or txtmixsalary.Text = "" Then
                MsgBox("Please press on the specific index in the table to customize and update...", vbExclamation)
            ElseIf IsNumeric(txtjobid.Text) = False Or IsNumeric(txtjobtitle.Text) = True Or IsNumeric(txtminsalary.Text) = False Or IsNumeric(txtmixsalary.Text) = False Then
                MsgBox("Please check agian, verify your types of input...")
            Else
                obj.mycon.Open()
                If obj.Position_update(txtjobid.Text, txtjobtitle.Text, txtminsalary.Text, txtmixsalary.Text) = True Then
                    MsgBox("Updating Successful...")
                    Gridviewposition.Rows.Clear()
                    Load_position("select *from tb_position")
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

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        Try
            If txtjobid.Text = "" Or txtjobtitle.Text = "" Or txtminsalary.Text = "" Or txtmixsalary.Text = "" Then
                MsgBox("Please press on the specific index in the table to delete...", vbExclamation)
            ElseIf IsNumeric(txtjobid.Text) = False Or IsNumeric(txtjobtitle.Text) = True Or IsNumeric(txtminsalary.Text) = False Or IsNumeric(txtmixsalary.Text) = False Then
                MsgBox("Please check agian, verify your types of input...")
            Else
                obj.mycon.Open()
                If obj.Position_delete(txtjobid.Text) = True Then
                    MsgBox("Deleting Successful...")
                    Gridviewposition.Rows.Clear()
                    Load_position("select *from tb_position")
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

    Private Sub btnexit_Click(sender As Object, e As EventArgs) Handles btnexit.Click
        Job_history.Show()
        Me.Hide()
    End Sub
End Class