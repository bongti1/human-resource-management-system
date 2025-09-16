<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Job_history
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtjobhistoryid = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.combo_job_history_id = New System.Windows.Forms.ComboBox()
        Me.comboemp_id = New System.Windows.Forms.ComboBox()
        Me.txtenddate = New System.Windows.Forms.DateTimePicker()
        Me.txtstartdate = New System.Windows.Forms.DateTimePicker()
        Me.Gridviewjobhistory = New System.Windows.Forms.DataGridView()
        Me.jobhistoryid = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.employeeid = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.startdate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.enddate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.alljobhistoryid = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnadd = New System.Windows.Forms.Button()
        Me.btnupdate = New System.Windows.Forms.Button()
        Me.btndelete = New System.Windows.Forms.Button()
        Me.btnsearch = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.txtsearch = New System.Windows.Forms.TextBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.btnposition = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.Gridviewjobhistory, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(642, 46)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(194, 40)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "JOB HISTORY"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(19, 28)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(118, 21)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Job History ID :"
        '
        'txtjobhistoryid
        '
        Me.txtjobhistoryid.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txtjobhistoryid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtjobhistoryid.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtjobhistoryid.Location = New System.Drawing.Point(208, 21)
        Me.txtjobhistoryid.Name = "txtjobhistoryid"
        Me.txtjobhistoryid.Size = New System.Drawing.Size(202, 28)
        Me.txtjobhistoryid.TabIndex = 2
        Me.txtjobhistoryid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(19, 100)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(109, 21)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Employee ID :"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(19, 166)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(91, 21)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Start Date :"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(19, 229)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(83, 21)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "End Date :"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(19, 286)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(140, 21)
        Me.Label6.TabIndex = 9
        Me.Label6.Text = "All Job History ID :"
        '
        'Panel1
        '
        Me.Panel1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel1.BackColor = System.Drawing.SystemColors.Window
        Me.Panel1.Controls.Add(Me.combo_job_history_id)
        Me.Panel1.Controls.Add(Me.comboemp_id)
        Me.Panel1.Controls.Add(Me.txtenddate)
        Me.Panel1.Controls.Add(Me.txtstartdate)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.txtjobhistoryid)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Location = New System.Drawing.Point(29, 123)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(481, 332)
        Me.Panel1.TabIndex = 11
        '
        'combo_job_history_id
        '
        Me.combo_job_history_id.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.combo_job_history_id.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.combo_job_history_id.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.combo_job_history_id.FormattingEnabled = True
        Me.combo_job_history_id.Location = New System.Drawing.Point(206, 278)
        Me.combo_job_history_id.Name = "combo_job_history_id"
        Me.combo_job_history_id.Size = New System.Drawing.Size(202, 29)
        Me.combo_job_history_id.TabIndex = 14
        '
        'comboemp_id
        '
        Me.comboemp_id.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.comboemp_id.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboemp_id.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.comboemp_id.FormattingEnabled = True
        Me.comboemp_id.Location = New System.Drawing.Point(208, 92)
        Me.comboemp_id.Name = "comboemp_id"
        Me.comboemp_id.Size = New System.Drawing.Size(202, 29)
        Me.comboemp_id.TabIndex = 13
        '
        'txtenddate
        '
        Me.txtenddate.CalendarFont = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtenddate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txtenddate.Location = New System.Drawing.Point(208, 227)
        Me.txtenddate.Name = "txtenddate"
        Me.txtenddate.Size = New System.Drawing.Size(200, 22)
        Me.txtenddate.TabIndex = 12
        '
        'txtstartdate
        '
        Me.txtstartdate.CalendarFont = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtstartdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txtstartdate.Location = New System.Drawing.Point(208, 164)
        Me.txtstartdate.Name = "txtstartdate"
        Me.txtstartdate.Size = New System.Drawing.Size(200, 22)
        Me.txtstartdate.TabIndex = 11
        '
        'Gridviewjobhistory
        '
        Me.Gridviewjobhistory.Anchor = System.Windows.Forms.AnchorStyles.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.Format = "d"
        DataGridViewCellStyle1.NullValue = Nothing
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Gridviewjobhistory.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.Gridviewjobhistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Gridviewjobhistory.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.jobhistoryid, Me.employeeid, Me.startdate, Me.enddate, Me.alljobhistoryid})
        Me.Gridviewjobhistory.Location = New System.Drawing.Point(536, 171)
        Me.Gridviewjobhistory.Name = "Gridviewjobhistory"
        Me.Gridviewjobhistory.RowHeadersWidth = 51
        Me.Gridviewjobhistory.RowTemplate.Height = 24
        Me.Gridviewjobhistory.Size = New System.Drawing.Size(897, 284)
        Me.Gridviewjobhistory.TabIndex = 12
        '
        'jobhistoryid
        '
        Me.jobhistoryid.HeaderText = "Job History ID"
        Me.jobhistoryid.MinimumWidth = 6
        Me.jobhistoryid.Name = "jobhistoryid"
        Me.jobhistoryid.Width = 125
        '
        'employeeid
        '
        Me.employeeid.HeaderText = "Employee ID"
        Me.employeeid.MinimumWidth = 6
        Me.employeeid.Name = "employeeid"
        Me.employeeid.Width = 125
        '
        'startdate
        '
        Me.startdate.HeaderText = "Start Date"
        Me.startdate.MinimumWidth = 6
        Me.startdate.Name = "startdate"
        Me.startdate.Width = 125
        '
        'enddate
        '
        Me.enddate.HeaderText = "End Date"
        Me.enddate.MinimumWidth = 6
        Me.enddate.Name = "enddate"
        Me.enddate.Width = 125
        '
        'alljobhistoryid
        '
        Me.alljobhistoryid.HeaderText = "All Job History ID"
        Me.alljobhistoryid.MinimumWidth = 6
        Me.alljobhistoryid.Name = "alljobhistoryid"
        Me.alljobhistoryid.Width = 125
        '
        'btnadd
        '
        Me.btnadd.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnadd.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnadd.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnadd.ForeColor = System.Drawing.SystemColors.Window
        Me.btnadd.Location = New System.Drawing.Point(561, 480)
        Me.btnadd.Name = "btnadd"
        Me.btnadd.Size = New System.Drawing.Size(143, 46)
        Me.btnadd.TabIndex = 13
        Me.btnadd.Text = "Add"
        Me.btnadd.UseVisualStyleBackColor = False
        '
        'btnupdate
        '
        Me.btnupdate.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnupdate.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnupdate.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnupdate.ForeColor = System.Drawing.SystemColors.Window
        Me.btnupdate.Location = New System.Drawing.Point(778, 480)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(143, 46)
        Me.btnupdate.TabIndex = 14
        Me.btnupdate.Text = "Update"
        Me.btnupdate.UseVisualStyleBackColor = False
        '
        'btndelete
        '
        Me.btndelete.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btndelete.BackColor = System.Drawing.Color.MidnightBlue
        Me.btndelete.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndelete.ForeColor = System.Drawing.SystemColors.Window
        Me.btndelete.Location = New System.Drawing.Point(1013, 480)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(143, 46)
        Me.btndelete.TabIndex = 15
        Me.btndelete.Text = "Delete"
        Me.btndelete.UseVisualStyleBackColor = False
        '
        'btnsearch
        '
        Me.btnsearch.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnsearch.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnsearch.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsearch.ForeColor = System.Drawing.SystemColors.Window
        Me.btnsearch.Location = New System.Drawing.Point(1257, 482)
        Me.btnsearch.Name = "btnsearch"
        Me.btnsearch.Size = New System.Drawing.Size(143, 44)
        Me.btnsearch.TabIndex = 16
        Me.btnsearch.Text = "Search"
        Me.btnsearch.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Button1.BackColor = System.Drawing.SystemColors.Window
        Me.Button1.Font = New System.Drawing.Font("Calibri", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Button1.Location = New System.Drawing.Point(1317, 123)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(116, 34)
        Me.Button1.TabIndex = 17
        Me.Button1.Text = "Refresh"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'txtsearch
        '
        Me.txtsearch.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtsearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtsearch.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsearch.Location = New System.Drawing.Point(670, 126)
        Me.txtsearch.Name = "txtsearch"
        Me.txtsearch.Size = New System.Drawing.Size(621, 28)
        Me.txtsearch.TabIndex = 18
        Me.txtsearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Button2
        '
        Me.Button2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Button2.BackColor = System.Drawing.Color.MidnightBlue
        Me.Button2.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.SystemColors.Window
        Me.Button2.Location = New System.Drawing.Point(378, 480)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(132, 46)
        Me.Button2.TabIndex = 19
        Me.Button2.Text = "Clear"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Label7
        '
        Me.Label7.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(532, 129)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(118, 21)
        Me.Label7.TabIndex = 20
        Me.Label7.Text = "Job History ID :"
        '
        'btnposition
        '
        Me.btnposition.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnposition.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnposition.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnposition.ForeColor = System.Drawing.SystemColors.Window
        Me.btnposition.Location = New System.Drawing.Point(1308, 599)
        Me.btnposition.Name = "btnposition"
        Me.btnposition.Size = New System.Drawing.Size(132, 46)
        Me.btnposition.TabIndex = 21
        Me.btnposition.Text = "Position"
        Me.btnposition.UseVisualStyleBackColor = False
        '
        'Job_history
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1452, 657)
        Me.Controls.Add(Me.btnposition)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.txtsearch)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnsearch)
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.btnupdate)
        Me.Controls.Add(Me.btnadd)
        Me.Controls.Add(Me.Gridviewjobhistory)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Job_history"
        Me.Text = "Job_history"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.Gridviewjobhistory, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtjobhistoryid As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Gridviewjobhistory As DataGridView
    Friend WithEvents jobhistoryid As DataGridViewTextBoxColumn
    Friend WithEvents employeeid As DataGridViewTextBoxColumn
    Friend WithEvents startdate As DataGridViewTextBoxColumn
    Friend WithEvents enddate As DataGridViewTextBoxColumn
    Friend WithEvents alljobhistoryid As DataGridViewTextBoxColumn
    Friend WithEvents btnadd As Button
    Friend WithEvents btnupdate As Button
    Friend WithEvents btndelete As Button
    Friend WithEvents btnsearch As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents txtsearch As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents txtenddate As DateTimePicker
    Friend WithEvents txtstartdate As DateTimePicker
    Friend WithEvents Label7 As Label
    Friend WithEvents btnposition As Button
    Friend WithEvents comboemp_id As ComboBox
    Friend WithEvents combo_job_history_id As ComboBox
End Class
