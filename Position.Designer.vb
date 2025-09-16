<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Position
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Gridviewposition = New System.Windows.Forms.DataGridView()
        Me.job_id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.job_title = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.min_salary = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.max_salary = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txtjobid = New System.Windows.Forms.TextBox()
        Me.txtjobtitle = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtminsalary = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtmixsalary = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnadd = New System.Windows.Forms.Button()
        Me.btnupdate = New System.Windows.Forms.Button()
        Me.btndelete = New System.Windows.Forms.Button()
        Me.btnsearch = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtsearch = New System.Windows.Forms.TextBox()
        Me.btnrefresh = New System.Windows.Forms.Button()
        Me.btnclear = New System.Windows.Forms.Button()
        Me.btnexit = New System.Windows.Forms.Button()
        CType(Me.Gridviewposition, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 22.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(513, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(174, 46)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "POSITION"
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(26, 112)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 21)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Job ID :"
        '
        'Gridviewposition
        '
        Me.Gridviewposition.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Gridviewposition.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Gridviewposition.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.job_id, Me.job_title, Me.min_salary, Me.max_salary})
        Me.Gridviewposition.Location = New System.Drawing.Point(400, 156)
        Me.Gridviewposition.Name = "Gridviewposition"
        Me.Gridviewposition.RowHeadersWidth = 51
        Me.Gridviewposition.RowTemplate.Height = 24
        Me.Gridviewposition.Size = New System.Drawing.Size(737, 236)
        Me.Gridviewposition.TabIndex = 2
        '
        'job_id
        '
        Me.job_id.HeaderText = "Job ID"
        Me.job_id.MinimumWidth = 6
        Me.job_id.Name = "job_id"
        Me.job_id.Width = 125
        '
        'job_title
        '
        Me.job_title.HeaderText = "Job Title"
        Me.job_title.MinimumWidth = 6
        Me.job_title.Name = "job_title"
        Me.job_title.Width = 125
        '
        'min_salary
        '
        Me.min_salary.HeaderText = "Minimum Salary"
        Me.min_salary.MinimumWidth = 6
        Me.min_salary.Name = "min_salary"
        Me.min_salary.Width = 125
        '
        'max_salary
        '
        Me.max_salary.HeaderText = "Maximum Salary"
        Me.max_salary.MinimumWidth = 6
        Me.max_salary.Name = "max_salary"
        Me.max_salary.Width = 125
        '
        'txtjobid
        '
        Me.txtjobid.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtjobid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtjobid.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtjobid.Location = New System.Drawing.Point(135, 109)
        Me.txtjobid.Name = "txtjobid"
        Me.txtjobid.Size = New System.Drawing.Size(205, 28)
        Me.txtjobid.TabIndex = 3
        Me.txtjobid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtjobtitle
        '
        Me.txtjobtitle.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtjobtitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtjobtitle.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtjobtitle.Location = New System.Drawing.Point(135, 198)
        Me.txtjobtitle.Name = "txtjobtitle"
        Me.txtjobtitle.Size = New System.Drawing.Size(205, 28)
        Me.txtjobtitle.TabIndex = 5
        Me.txtjobtitle.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(26, 201)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(78, 21)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Job Title :"
        '
        'txtminsalary
        '
        Me.txtminsalary.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtminsalary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtminsalary.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtminsalary.Location = New System.Drawing.Point(135, 280)
        Me.txtminsalary.Name = "txtminsalary"
        Me.txtminsalary.Size = New System.Drawing.Size(205, 28)
        Me.txtminsalary.TabIndex = 7
        Me.txtminsalary.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(26, 283)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(93, 21)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Min Salary :"
        '
        'txtmixsalary
        '
        Me.txtmixsalary.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtmixsalary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtmixsalary.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmixsalary.Location = New System.Drawing.Point(135, 364)
        Me.txtmixsalary.Name = "txtmixsalary"
        Me.txtmixsalary.Size = New System.Drawing.Size(205, 28)
        Me.txtmixsalary.TabIndex = 9
        Me.txtmixsalary.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label5
        '
        Me.Label5.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(26, 367)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(92, 21)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Mix Salary :"
        '
        'btnadd
        '
        Me.btnadd.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnadd.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnadd.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnadd.ForeColor = System.Drawing.SystemColors.Window
        Me.btnadd.Location = New System.Drawing.Point(400, 426)
        Me.btnadd.Name = "btnadd"
        Me.btnadd.Size = New System.Drawing.Size(118, 41)
        Me.btnadd.TabIndex = 10
        Me.btnadd.Text = "Add"
        Me.btnadd.UseVisualStyleBackColor = False
        '
        'btnupdate
        '
        Me.btnupdate.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnupdate.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnupdate.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnupdate.ForeColor = System.Drawing.SystemColors.Window
        Me.btnupdate.Location = New System.Drawing.Point(597, 427)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(119, 40)
        Me.btnupdate.TabIndex = 11
        Me.btnupdate.Text = "Update"
        Me.btnupdate.UseVisualStyleBackColor = False
        '
        'btndelete
        '
        Me.btndelete.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btndelete.BackColor = System.Drawing.Color.MidnightBlue
        Me.btndelete.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndelete.ForeColor = System.Drawing.SystemColors.Window
        Me.btndelete.Location = New System.Drawing.Point(812, 425)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(118, 41)
        Me.btndelete.TabIndex = 12
        Me.btndelete.Text = "Delete"
        Me.btndelete.UseVisualStyleBackColor = False
        '
        'btnsearch
        '
        Me.btnsearch.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnsearch.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnsearch.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsearch.ForeColor = System.Drawing.SystemColors.Window
        Me.btnsearch.Location = New System.Drawing.Point(1019, 426)
        Me.btnsearch.Name = "btnsearch"
        Me.btnsearch.Size = New System.Drawing.Size(118, 40)
        Me.btnsearch.TabIndex = 13
        Me.btnsearch.Text = "Search"
        Me.btnsearch.UseVisualStyleBackColor = False
        '
        'Label6
        '
        Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(405, 111)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(63, 21)
        Me.Label6.TabIndex = 14
        Me.Label6.Text = "Job ID :"
        '
        'txtsearch
        '
        Me.txtsearch.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtsearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtsearch.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsearch.Location = New System.Drawing.Point(494, 109)
        Me.txtsearch.Name = "txtsearch"
        Me.txtsearch.Size = New System.Drawing.Size(530, 28)
        Me.txtsearch.TabIndex = 15
        Me.txtsearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnrefresh
        '
        Me.btnrefresh.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnrefresh.BackColor = System.Drawing.SystemColors.Window
        Me.btnrefresh.Font = New System.Drawing.Font("Calibri", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnrefresh.ForeColor = System.Drawing.SystemColors.InactiveCaptionText
        Me.btnrefresh.Location = New System.Drawing.Point(1045, 108)
        Me.btnrefresh.Name = "btnrefresh"
        Me.btnrefresh.Size = New System.Drawing.Size(92, 29)
        Me.btnrefresh.TabIndex = 16
        Me.btnrefresh.Text = "Refresh"
        Me.btnrefresh.UseVisualStyleBackColor = False
        '
        'btnclear
        '
        Me.btnclear.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnclear.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnclear.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnclear.ForeColor = System.Drawing.SystemColors.Window
        Me.btnclear.Location = New System.Drawing.Point(30, 426)
        Me.btnclear.Name = "btnclear"
        Me.btnclear.Size = New System.Drawing.Size(118, 38)
        Me.btnclear.TabIndex = 17
        Me.btnclear.Text = "Clear"
        Me.btnclear.UseVisualStyleBackColor = False
        '
        'btnexit
        '
        Me.btnexit.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnexit.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnexit.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnexit.ForeColor = System.Drawing.SystemColors.Window
        Me.btnexit.Location = New System.Drawing.Point(30, 561)
        Me.btnexit.Name = "btnexit"
        Me.btnexit.Size = New System.Drawing.Size(118, 38)
        Me.btnexit.TabIndex = 18
        Me.btnexit.Text = "Exit"
        Me.btnexit.UseVisualStyleBackColor = False
        '
        'Position
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1171, 624)
        Me.ControlBox = False
        Me.Controls.Add(Me.btnexit)
        Me.Controls.Add(Me.btnclear)
        Me.Controls.Add(Me.btnrefresh)
        Me.Controls.Add(Me.txtsearch)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.btnsearch)
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.btnupdate)
        Me.Controls.Add(Me.btnadd)
        Me.Controls.Add(Me.txtmixsalary)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtminsalary)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtjobtitle)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtjobid)
        Me.Controls.Add(Me.Gridviewposition)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Position"
        Me.Text = "Posistion"
        CType(Me.Gridviewposition, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Gridviewposition As DataGridView
    Friend WithEvents job_id As DataGridViewTextBoxColumn
    Friend WithEvents job_title As DataGridViewTextBoxColumn
    Friend WithEvents min_salary As DataGridViewTextBoxColumn
    Friend WithEvents max_salary As DataGridViewTextBoxColumn
    Friend WithEvents txtjobid As TextBox
    Friend WithEvents txtjobtitle As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtminsalary As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtmixsalary As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents btnadd As Button
    Friend WithEvents btnupdate As Button
    Friend WithEvents btndelete As Button
    Friend WithEvents btnsearch As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents txtsearch As TextBox
    Friend WithEvents btnrefresh As Button
    Friend WithEvents btnclear As Button
    Friend WithEvents btnexit As Button
End Class
