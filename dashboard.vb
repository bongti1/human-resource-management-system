Public Class dashboard
    Dim obj As sql_controll = New sql_controll
    Dim gender As String
    Public Property ptxtusername As String
    Public Property ptxtpassword As String

    Private Sub dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim sql As sql_controll = New sql_controll
        Try
            sql.loadprivilige(ptxtusername, ptxtpassword)
            If sql.dataset.Tables(0).Rows.Count > 0 Then
                Me.admin.Checked = True
                Me.active.Checked = False
            Else
                Me.active.Checked = True
                Me.admin.Checked = False
            End If
            obj.mycon.Open()
            obj.Load_departmentid()
            combodep.DataSource = obj.dt
            combodep.DisplayMember = "dep_id"
            combodep.ValueMember = "dep_id"
            radbtnmale.Checked = True
            Load_Employee("select *from tb_employee")
            obj.mycon.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtf_name_TextChanged(sender As Object, e As EventArgs) Handles txtf_name.TextChanged

    End Sub

    Private Sub btndep_Click(sender As Object, e As EventArgs) Handles btndep.Click
        Department.Show()
    End Sub

    Private Sub btnexit_Click(sender As Object, e As EventArgs)
        Me.Dispose()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)
    End Sub

    Private Sub combodep_SelectedIndexChanged(sender As Object, e As EventArgs) Handles combodep.SelectedIndexChanged

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles admin.CheckedChanged
        If admin.Checked = True Then
            active.Enabled = False
            btnmanager.Visible = True
        Else
            active.Enabled = True
            btnmanager.Visible = False
        End If
    End Sub

    Private Sub active_CheckedChanged(sender As Object, e As EventArgs) Handles active.CheckedChanged
        If active.Checked = True Then
            admin.Enabled = False
        Else
            admin.Enabled = True
        End If
    End Sub

    Private Sub txtemail_TextChanged(sender As Object, e As EventArgs) Handles txtemail.TextChanged
    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint

    End Sub

    Private Sub btnwhoami_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnswitchuser_Click(sender As Object, e As EventArgs) Handles btnswitchuser.Click
        authentication_form.Show()
        Me.Hide()
    End Sub

    Private Sub btnmanager_Click(sender As Object, e As EventArgs) Handles btnmanager.Click
        Dim user As loaduser = New loaduser
        user.pdeltxtusername = ptxtusername
        user.Show()
    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub btnsalary_Click(sender As Object, e As EventArgs) Handles btnsalary.Click
        Salary.Show()
    End Sub

    Private Sub hire_date_ValueChanged(sender As Object, e As EventArgs) Handles hire_date.ValueChanged

    End Sub

    Private Sub btnhistory_Click(sender As Object, e As EventArgs) Handles btnhistory.Click
        Job_history.Show()
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles radbtnmale.CheckedChanged
        If radbtnmale.Checked = True Then
            gender = "Male"
        End If
    End Sub

    Private Sub radbtnfemale_CheckedChanged(sender As Object, e As EventArgs) Handles radbtnfemale.CheckedChanged
        If radbtnfemale.Checked = True Then
            gender = "Female"
        End If
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        Try
            If txtemp_id.Text = "" And txtf_name.Text = "" And txtl_name.Text = "" And txtemail.Text = "" And txtphone.Text = "" Then
                MsgBox("Please input the data ...", vbExclamation)
            ElseIf txtemp_id.Text = "" And txtf_name.Text <> "" And txtl_name.Text <> "" And txtemail.Text <> "" And txtphone.Text <> "" Then
                MsgBox("Employee ID cannot Empty...", vbExclamation)
            ElseIf txtemp_id.Text <> "" And txtf_name.Text = "" And txtl_name.Text <> "" And txtemail.Text <> "" And txtphone.Text <> "" Then
                MsgBox("First name cannot empty...", vbExclamation)
            ElseIf txtemp_id.Text <> "" And txtf_name.Text <> "" And txtl_name.Text = "" And txtemail.Text <> "" And txtphone.Text <> "" Then
                MsgBox("Last name cannot empty...", vbExclamation)
            ElseIf txtemp_id.Text <> "" And txtf_name.Text <> "" And txtl_name.Text <> "" And txtemail.Text = "" And txtphone.Text <> "" Then
                MsgBox("Email is require ...", vbExclamation)
            ElseIf txtemp_id.Text <> "" And txtf_name.Text <> "" And txtl_name.Text <> "" And txtemail.Text <> "" And txtphone.Text = "" Then
                MsgBox("Phone is require ...", vbExclamation)
            ElseIf txtemp_id.Text <> "" And txtf_name.Text <> "" And txtl_name.Text <> "" And txtemail.Text <> "" And txtphone.Text <> "" Then
                If IsNumeric(txtemp_id.Text) = True And IsNumeric(txtphone.Text) = True And IsNumeric(combodep.SelectedValue) = True Then
                    obj.mycon.Open()
                    If obj.Employee_insert(txtemp_id.Text, txtf_name.Text, txtl_name.Text, gender, txtemail.Text, txtphone.Text, hire_date.Value, combodep.SelectedValue) = True Then
                        MsgBox("Inserting Successful...")
                        Clear()
                        Gridviewemployee.Rows.Clear()
                        Load_Employee("select *from tb_employee")
                    Else
                        MsgBox("Inserting Fail...", vbExclamation)
                    End If
                    obj.mycon.Close()
                Else
                    MsgBox("Please Check the types of data ...", vbCritical)
                End If
            Else
                MsgBox("Your input is invalid ...", vbCritical)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Grideviewemployee_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub Gridviewemployye_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles Gridviewemployee.CellContentClick
        Try
            Dim index As Integer
            index = e.RowIndex
            Dim selectedrow As DataGridViewRow
            selectedrow = Gridviewemployee.Rows(index)
            txtemp_id.Text = selectedrow.Cells(0).Value.ToString
            txtf_name.Text = selectedrow.Cells(1).Value.ToString
            txtl_name.Text = selectedrow.Cells(2).Value.ToString
            If selectedrow.Cells(3).Value.ToString = "Male" Then
                radbtnmale.Checked = True
            Else
                radbtnfemale.Checked = True
            End If
            txtemail.Text = selectedrow.Cells(4).Value.ToString
            txtphone.Text = selectedrow.Cells(5).Value.ToString
            hire_date.Value = selectedrow.Cells(6).Value.ToString
            combodep.SelectedValue = selectedrow.Cells(7).Value.ToString
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Clear()
        Try
            txtemp_id.Clear()
            txtf_name.Clear()
            txtl_name.Clear()
            radbtnmale.Checked = True
            txtemail.Clear()
            txtphone.Clear()
            hire_date.ResetText()
            combodep.SelectedIndex = 0
        Catch ex As Exception
            MsgBox(ex.Message())
        End Try
    End Sub
    Private Sub Load_Employee(mysql As String)
        Try
            obj.Load_Employee(mysql)
            While obj.dr.Read = True
                Gridviewemployee.Rows.Add(obj.dr.Item("emp_id").ToString, obj.dr.Item("first_name").ToString, obj.dr.Item("last_name").ToString, obj.dr.Item("gender").ToString, obj.dr.Item("email").ToString, obj.dr.Item("phone"), obj.dr.Item("hire_date").ToString, obj.dr.Item("dep_id").ToString)
            End While
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        Try
            If txtemp_id.Text = "" And txtf_name.Text = "" And txtl_name.Text = "" And txtemail.Text = "" And txtphone.Text = "" Then
                MsgBox("Press on the specific index in the table to update...", vbExclamation)
            ElseIf txtemp_id.Text = "" And txtf_name.Text <> "" And txtl_name.Text <> "" And txtemail.Text <> "" And txtphone.Text <> "" Then
                MsgBox("Employee ID cannot Empty...", vbExclamation)
            ElseIf txtemp_id.Text <> "" And txtf_name.Text = "" And txtl_name.Text <> "" And txtemail.Text <> "" And txtphone.Text <> "" Then
                MsgBox("First name cannot empty...", vbExclamation)
            ElseIf txtemp_id.Text <> "" And txtf_name.Text <> "" And txtl_name.Text = "" And txtemail.Text <> "" And txtphone.Text <> "" Then
                MsgBox("Last name cannot empty...", vbExclamation)
            ElseIf txtemp_id.Text <> "" And txtf_name.Text <> "" And txtl_name.Text <> "" And txtemail.Text = "" And txtphone.Text <> "" Then
                MsgBox("Email is require ...", vbExclamation)
            ElseIf txtemp_id.Text <> "" And txtf_name.Text <> "" And txtl_name.Text <> "" And txtemail.Text <> "" And txtphone.Text = "" Then
                MsgBox("Phone is require ...", vbExclamation)
            ElseIf txtemp_id.Text <> "" And txtf_name.Text <> "" And txtl_name.Text <> "" And txtemail.Text <> "" And txtphone.Text <> "" Then
                If IsNumeric(txtemp_id.Text) = True And IsNumeric(txtphone.Text) = True And IsNumeric(combodep.SelectedValue) = True Then
                    obj.mycon.Open()
                    If obj.Employee_Update(txtemp_id.Text, txtf_name.Text, txtl_name.Text, gender, txtemail.Text, txtphone.Text, hire_date.Value, combodep.SelectedValue) = True Then
                        MsgBox("Updating Successful...")
                        Clear()
                        Gridviewemployee.Rows.Clear()
                        Load_Employee("select *from tb_employee")
                    Else
                        MsgBox("Updating Fail...", vbExclamation)
                    End If
                    obj.mycon.Close()
                Else
                    MsgBox("Please Check the types of data ...", vbCritical)
                End If
            Else
                MsgBox("Your input is invalid ...")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If txtemp_id.Text = "" And txtf_name.Text = "" And txtl_name.Text = "" And txtemail.Text = "" And txtphone.Text = "" Then
            MsgBox("Press on the specific index in the table to delete...", vbExclamation)
        ElseIf txtemp_id.Text <> "" And IsNumeric(txtemp_id.Text) = True Then
            obj.mycon.Open()
            If obj.Employee_Delete(txtemp_id.Text) = True Then
                Clear()
                Gridviewemployee.Rows.Clear()
                Load_Employee("select *from tb_employee")
                MsgBox("Deleting Successful...")
            Else
                MsgBox("Deleting Fail...", vbExclamation)
            End If
            obj.mycon.Close()
        Else
            MsgBox("Please Check the types of data ...", vbCritical)
        End If
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        Try
            Gridviewemployee.Rows.Clear()
            obj.mycon.Open()
            Load_Employee("select *from tb_employee")
            obj.mycon.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles btnsearch.Click
        Dim counter As Integer = 0
        Try
            obj.mycon.Open()
            If txtsearch.Text = "" Then
                MsgBox("Please enter th employee id to search...")
            ElseIf IsNumeric(txtsearch.Text) = False Then
                MsgBox("Employee ID should be numberic...")
            Else
                Gridviewemployee.Rows.Clear()
                obj.Load_Employee("select *from tb_employee where emp_id = '" & txtsearch.Text & "' ")
                While obj.dr.Read = True
                    Gridviewemployee.Rows.Add(obj.dr.Item("emp_id").ToString, obj.dr.Item("first_name").ToString, obj.dr.Item("last_name").ToString, obj.dr.Item("gender").ToString, obj.dr.Item("email").ToString, obj.dr.Item("phone"), obj.dr.Item("hire_date").ToString, obj.dr.Item("dep_id").ToString)
                    counter = counter + 1
                End While
                If counter = 0 Then
                    MsgBox("Search not found...")
                End If
            End If
            obj.mycon.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnaboutform_Click(sender As Object, e As EventArgs) Handles btnaboutform.Click
        About_Form.Show()
    End Sub
End Class