Imports System.Data.SqlClient
Public Class sql_controll
    Public mycon As New SqlConnection With {.ConnectionString = "Data Source=MSI;Initial Catalog=student;Integrated Security=True"}
    Public mycmd As SqlCommand
    Public dataad As SqlDataAdapter
    Public dataset As DataSet
    Public dt As DataTable
    Public dr As IDataReader
    Public Function Has_connection() As Boolean
        Try
            mycon.Open()
            mycon.Close()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Sub Retrievedata(user As String, password As String)
        Dim search As String = "SELECT *FROM tb_user WHERE username = '" & user & "' and pass_word = '" & password & "' "
        Try
            mycon.Open()
            mycmd = New SqlCommand(search, mycon)
            dataad = New SqlDataAdapter(mycmd)
            dataset = New DataSet
            dataad.Fill(dataset)
            mycon.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Function Insert(username As String, password As String, privilige As String) As Boolean
        Try
            Dim sql As String = "INSERT INTO tb_user Values('" & username & "', '" & password & "', '" & privilige & "')"
            mycmd = New SqlCommand(sql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Sub loadprivilige(username As String, password As String)
        Try
            Dim str As String = "Admin"
            Dim mysql As String = "SELECT *FROM tb_user WHERE username = '" & username & "' and pass_word = '" & password & "' and privilige = '" & str & "' "
            mycon.Open()
            mycmd = New SqlCommand(mysql, mycon)
            dataad = New SqlDataAdapter(mycmd)
            dataset = New DataSet
            dataad.Fill(dataset)
            mycon.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub Louduser()
        Dim mysql As String = "SELECT *FROM tb_user"
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dr = mycmd.ExecuteReader
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Function Searchuser(username As String) As Boolean
        Dim mysql As String = "select *from tb_user where username = '" & username & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dr = mycmd.ExecuteReader
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Function UpdateUser(username As String, password As String, privilige As String) As Boolean
        Dim mysql As String = "update tb_user set pass_word = '" & password & "',privilige = '" & privilige & "' where username = '" & username & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Function DeleteUser(username As String) As Boolean
        Dim mysql As String = "delete from tb_user where username = '" & username & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Sub Init_state_screen()
        Dim mysql As String = "SELECT *FROM tb_user"
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dataad = New SqlDataAdapter(mycmd)
            dataset = New DataSet
            dataad.Fill(dataset)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Function Salary_Insert(salaryid As Integer, employeeid As Integer, salary As Double, start_date As Date, end_date As Date) As Boolean
        Dim mysql As String = "insert into tb_salary values ('" & salaryid & "', '" & employeeid & "', '" & salary & "', '" & start_date & "','" & end_date & "')"
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Sub Load_salary()
        Dim mysql As String = "select *from tb_salary"
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dr = mycmd.ExecuteReader
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Function Salary_Update(salaryid As Integer, employeeid As Integer, salary As Double, start_date As Date, end_date As Date) As Boolean
        Dim mysql As String = "update tb_salary set employeeid = '" & employeeid & "', salary = '" & salary & "', startdate = '" & start_date & "', enddate = '" & end_date & "' where id = '" & salaryid & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Function Salary_Delete(salaryid As Integer) As Boolean
        Dim mysql As String = "delete from tb_salary where id = '" & salaryid & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Function Salary_Search(salaryid As Integer) As Boolean
        Dim mysql As String = "select *from tb_salary where id = '" & salaryid & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dr = mycmd.ExecuteReader
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Sub Salary_loademployee()
        Dim mysql As String = "select emp_id from tb_employee"
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dataad = New SqlDataAdapter(mycmd)
            dt = New DataTable
            dataad.Fill(dt)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Function Department_Insert(departmentid As Integer, departmentname As String, departmentmanager As Integer) As Boolean
        Dim mysql As String = "insert into tb_department values('" & departmentid & "', '" & departmentname & "', '" & departmentmanager & "') "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Sub load_dep()
        Dim mysql As String = "select *from tb_department"
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dr = mycmd.ExecuteReader
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Function Department_Update(dep_id As Integer, dep_name As String, dep_manager As Integer) As Boolean
        Dim mysql As String = "update tb_department set dep_name = '" & dep_name & "',dep_manager = '" & dep_manager & "' where dep_id = '" & dep_id & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Function Department_Delete(dep_id As Integer) As Boolean
        Dim mysql As String = " delete from tb_department where dep_id = '" & dep_id & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Sub Department_Search(dep_id As Integer)
        Dim mysql As String = "select *from tb_department where dep_id = '" & dep_id & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dr = mycmd.ExecuteReader
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub Department_manager()
        Dim mysql As String = "select emp_id from tb_employee"
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dataad = New SqlDataAdapter(mycmd)
            dt = New DataTable
            dataad.Fill(dt)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Function Job_History(jobhistoryid As Integer, employeeid As Integer, startdate As Date, enddate As Date, alljobhistoryid As Integer) As Boolean
        Dim mysql As String = "insert into tb_jobhistory values('" & jobhistoryid & "', '" & employeeid & "', '" & startdate & "', '" & enddate & "', '" & alljobhistoryid & "' )"
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Sub Load_Jobhistory()
        Dim mysql As String = "select *from tb_jobhistory"
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dr = mycmd.ExecuteReader
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Function Jobhistory_Update(jobhistoryid As Integer, employeeid As Integer, startdate As Date, enddate As Date, all_job_history_id As Integer) As Boolean
        Dim mysql As String = "update tb_jobhistory set employee_id = '" & employeeid & "',startdate = '" & startdate & "',enddate = '" & enddate & "',all_job_history_id = '" & all_job_history_id & "' where job_history_id = '" & jobhistoryid & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Function Jobhistory_Delete(jobhistoryid As Integer) As Boolean
        Dim mysql As String = "delete from tb_jobhistory where job_history_id = '" & jobhistoryid & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Function Jobhistory_Search(jobhistoryid As Integer) As Boolean
        Dim mysql As String = "select *from tb_jobhistory where job_history_id = '" & jobhistoryid & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dr = mycmd.ExecuteReader
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Sub Jobhistory_load_empid()
        Dim mysql As String = "select emp_id from tb_employee"
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dataad = New SqlDataAdapter(mycmd)
            dt = New DataTable
            dataad.Fill(dt)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub Load_Jobhistory_id()
        Dim mysql As String = "select job_id from tb_position"
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dataad = New SqlDataAdapter(mycmd)
            dt = New DataTable
            dataad.Fill(dt)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub Load_departmentid()
        Dim mysql As String = "select dep_id from tb_department"
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dataad = New SqlDataAdapter(mycmd)
            dt = New DataTable
            dataad.Fill(dt)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Function Employee_insert(emp_id As Integer, first_name As String, last_name As String, gender As String, email As String, phone As Decimal, hire_date As Date, dep_id As Integer) As Boolean
        Dim mysql As String = "insert into tb_employee values('" & emp_id & "', '" & first_name & "', '" & last_name & "', '" & gender & "', '" & email & "', '" & phone & "', '" & hire_date & "', '" & dep_id & "') "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Sub Load_Employee(mysql As String)
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dr = mycmd.ExecuteReader
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Function Employee_Update(emp_id As Integer, first_name As String, last_name As String, gender As String, email As String, phone As Decimal, hire_date As Date, dep_id As Integer) As Boolean
        Dim mysql As String = "update tb_employee set first_name = '" & first_name & "', last_name = '" & last_name & "', gender = '" & gender & "', email = '" & email & "', phone = '" & phone & "', hire_date = '" & hire_date & "',dep_id = '" & dep_id & "' where emp_id = '" & emp_id & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Function Employee_Delete(emp_id As Integer) As Boolean
        Dim mysql As String = "delete from tb_employee where emp_id = '" & emp_id & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Function Position_insert(job_id As Integer, job_title As String, min_salary As Integer, mix_salary As Integer) As Boolean
        Dim mysql As String = "insert into tb_position values('" & job_id & "', '" & job_title & "', '" & min_salary & "', '" & mix_salary & "') "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Sub Load_position(mysql As String)
        Try
            mycmd = New SqlCommand(mysql, mycon)
            dr = mycmd.ExecuteReader()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Function Position_update(job_id As Integer, job_title As String, min_salary As Integer, mix_salary As Integer) As Boolean
        Dim mysql As String = "update tb_position set job_title = '" & job_title & "', min_salary = '" & min_salary & "', mix_salary = '" & mix_salary & "' where job_id = '" & job_id & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
    Public Function Position_delete(job_id As String) As Boolean
        Dim mysql As String = "delete from tb_position where job_id = '" & job_id & "' "
        Try
            mycmd = New SqlCommand(mysql, mycon)
            mycmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
End Class
