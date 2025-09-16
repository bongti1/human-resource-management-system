<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Salary
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.comboemp_id = New System.Windows.Forms.ComboBox()
        Me.txtenddate = New System.Windows.Forms.DateTimePicker()
        Me.txtstartdate = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtsalary = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtsalaryid = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Grideviewsalary = New System.Windows.Forms.DataGridView()
        Me.salaryid = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.employeeid = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.net_salary = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.start_date = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.end_date = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnadd = New System.Windows.Forms.Button()
        Me.btnupdate = New System.Windows.Forms.Button()
        Me.btndelete = New System.Windows.Forms.Button()
        Me.btnsearch = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtsearch = New System.Windows.Forms.TextBox()
        Me.btnrefresh = New System.Windows.Forms.Button()
        Me.btncleartxt = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.Grideviewsalary, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(655, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(101, 40)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Salary"
        '
        'Panel1
        '
        Me.Panel1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel1.BackColor = System.Drawing.SystemColors.Window
        Me.Panel1.Controls.Add(Me.comboemp_id)
        Me.Panel1.Controls.Add(Me.txtenddate)
        Me.Panel1.Controls.Add(Me.txtstartdate)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.txtsalary)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.txtsalaryid)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Location = New System.Drawing.Point(41, 97)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(371, 365)
        Me.Panel1.TabIndex = 2
        '
        'comboemp_id
        '
        Me.comboemp_id.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboemp_id.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.comboemp_id.FormattingEnabled = True
        Me.comboemp_id.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.comboemp_id.Location = New System.Drawing.Point(133, 117)
        Me.comboemp_id.Name = "comboemp_id"
        Me.comboemp_id.Size = New System.Drawing.Size(201, 29)
        Me.comboemp_id.TabIndex = 11
        '
        'txtenddate
        '
        Me.txtenddate.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtenddate.Location = New System.Drawing.Point(134, 297)
        Me.txtenddate.Name = "txtenddate"
        Me.txtenddate.Size = New System.Drawing.Size(200, 28)
        Me.txtenddate.TabIndex = 10
        '
        'txtstartdate
        '
        Me.txtstartdate.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtstartdate.Location = New System.Drawing.Point(133, 236)
        Me.txtstartdate.Name = "txtstartdate"
        Me.txtstartdate.Size = New System.Drawing.Size(201, 28)
        Me.txtstartdate.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(14, 303)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(87, 21)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "End Date : "
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(14, 242)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(95, 21)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Start Date : "
        '
        'txtsalary
        '
        Me.txtsalary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtsalary.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsalary.Location = New System.Drawing.Point(133, 174)
        Me.txtsalary.Name = "txtsalary"
        Me.txtsalary.Size = New System.Drawing.Size(199, 28)
        Me.txtsalary.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(14, 181)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(65, 21)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Salary : "
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(14, 120)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(113, 21)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Employee ID : "
        '
        'txtsalaryid
        '
        Me.txtsalaryid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtsalaryid.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsalaryid.Location = New System.Drawing.Point(133, 49)
        Me.txtsalaryid.Name = "txtsalaryid"
        Me.txtsalaryid.Size = New System.Drawing.Size(199, 28)
        Me.txtsalaryid.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(14, 56)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(85, 21)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Salary ID : "
        '
        'Grideviewsalary
        '
        Me.Grideviewsalary.Anchor = System.Windows.Forms.AnchorStyles.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Grideviewsalary.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.Grideviewsalary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Grideviewsalary.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.salaryid, Me.employeeid, Me.net_salary, Me.start_date, Me.end_date})
        Me.Grideviewsalary.Location = New System.Drawing.Point(438, 146)
        Me.Grideviewsalary.Name = "Grideviewsalary"
        Me.Grideviewsalary.RowHeadersWidth = 51
        Me.Grideviewsalary.RowTemplate.Height = 24
        Me.Grideviewsalary.Size = New System.Drawing.Size(871, 316)
        Me.Grideviewsalary.TabIndex = 2
        '
        'salaryid
        '
        Me.salaryid.HeaderText = "ID"
        Me.salaryid.MinimumWidth = 6
        Me.salaryid.Name = "salaryid"
        Me.salaryid.Width = 125
        '
        'employeeid
        '
        Me.employeeid.HeaderText = "Employee ID"
        Me.employeeid.MinimumWidth = 6
        Me.employeeid.Name = "employeeid"
        Me.employeeid.Width = 125
        '
        'net_salary
        '
        Me.net_salary.HeaderText = "Salary"
        Me.net_salary.MinimumWidth = 6
        Me.net_salary.Name = "net_salary"
        Me.net_salary.Width = 125
        '
        'start_date
        '
        Me.start_date.HeaderText = "Start Date"
        Me.start_date.MinimumWidth = 6
        Me.start_date.Name = "start_date"
        Me.start_date.Width = 125
        '
        'end_date
        '
        Me.end_date.HeaderText = "End Date"
        Me.end_date.MinimumWidth = 6
        Me.end_date.Name = "end_date"
        Me.end_date.Width = 125
        '
        'btnadd
        '
        Me.btnadd.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnadd.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnadd.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnadd.ForeColor = System.Drawing.SystemColors.Window
        Me.btnadd.Location = New System.Drawing.Point(496, 486)
        Me.btnadd.Name = "btnadd"
        Me.btnadd.Size = New System.Drawing.Size(107, 39)
        Me.btnadd.TabIndex = 3
        Me.btnadd.Text = "Add"
        Me.btnadd.UseVisualStyleBackColor = False
        '
        'btnupdate
        '
        Me.btnupdate.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnupdate.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnupdate.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnupdate.ForeColor = System.Drawing.SystemColors.Window
        Me.btnupdate.Location = New System.Drawing.Point(702, 486)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(107, 39)
        Me.btnupdate.TabIndex = 4
        Me.btnupdate.Text = "Update"
        Me.btnupdate.UseVisualStyleBackColor = False
        '
        'btndelete
        '
        Me.btndelete.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btndelete.BackColor = System.Drawing.Color.MidnightBlue
        Me.btndelete.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndelete.ForeColor = System.Drawing.SystemColors.Window
        Me.btndelete.Location = New System.Drawing.Point(915, 486)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(107, 39)
        Me.btndelete.TabIndex = 5
        Me.btndelete.Text = "Delete"
        Me.btndelete.UseVisualStyleBackColor = False
        '
        'btnsearch
        '
        Me.btnsearch.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnsearch.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnsearch.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsearch.ForeColor = System.Drawing.SystemColors.Window
        Me.btnsearch.Location = New System.Drawing.Point(1134, 486)
        Me.btnsearch.Name = "btnsearch"
        Me.btnsearch.Size = New System.Drawing.Size(107, 39)
        Me.btnsearch.TabIndex = 6
        Me.btnsearch.Text = "Search"
        Me.btnsearch.UseVisualStyleBackColor = False
        '
        'Label7
        '
        Me.Label7.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(434, 99)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(85, 21)
        Me.Label7.TabIndex = 7
        Me.Label7.Text = "Salary ID : "
        '
        'txtsearch
        '
        Me.txtsearch.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtsearch.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txtsearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtsearch.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsearch.Location = New System.Drawing.Point(525, 97)
        Me.txtsearch.Name = "txtsearch"
        Me.txtsearch.Size = New System.Drawing.Size(684, 28)
        Me.txtsearch.TabIndex = 1
        Me.txtsearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnrefresh
        '
        Me.btnrefresh.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnrefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnrefresh.Location = New System.Drawing.Point(1215, 96)
        Me.btnrefresh.Name = "btnrefresh"
        Me.btnrefresh.Size = New System.Drawing.Size(94, 28)
        Me.btnrefresh.TabIndex = 8
        Me.btnrefresh.Text = "Refresh"
        Me.btnrefresh.UseVisualStyleBackColor = True
        '
        'btncleartxt
        '
        Me.btncleartxt.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btncleartxt.BackColor = System.Drawing.Color.MidnightBlue
        Me.btncleartxt.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncleartxt.ForeColor = System.Drawing.SystemColors.Window
        Me.btncleartxt.Location = New System.Drawing.Point(305, 486)
        Me.btncleartxt.Name = "btncleartxt"
        Me.btncleartxt.Size = New System.Drawing.Size(107, 39)
        Me.btncleartxt.TabIndex = 9
        Me.btncleartxt.Text = "Clear"
        Me.btncleartxt.UseVisualStyleBackColor = False
        '
        'Salary
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1347, 546)
        Me.Controls.Add(Me.btncleartxt)
        Me.Controls.Add(Me.btnrefresh)
        Me.Controls.Add(Me.txtsearch)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.btnsearch)
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.btnupdate)
        Me.Controls.Add(Me.btnadd)
        Me.Controls.Add(Me.Grideviewsalary)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Salary"
        Me.Text = "Salary"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.Grideviewsalary, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents txtsalaryid As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtsalary As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtenddate As DateTimePicker
    Friend WithEvents txtstartdate As DateTimePicker
    Friend WithEvents Grideviewsalary As DataGridView
    Friend WithEvents salaryid As DataGridViewTextBoxColumn
    Friend WithEvents employeeid As DataGridViewTextBoxColumn
    Friend WithEvents net_salary As DataGridViewTextBoxColumn
    Friend WithEvents start_date As DataGridViewTextBoxColumn
    Friend WithEvents end_date As DataGridViewTextBoxColumn
    Friend WithEvents btnadd As Button
    Friend WithEvents btnupdate As Button
    Friend WithEvents btndelete As Button
    Friend WithEvents btnsearch As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents txtsearch As TextBox
    Friend WithEvents btnrefresh As Button
    Friend WithEvents btncleartxt As Button
    Friend WithEvents comboemp_id As ComboBox
End Class
