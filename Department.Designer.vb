<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Department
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
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Gridviewdepartment = New System.Windows.Forms.DataGridView()
        Me.departmentid = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.departmentname = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.departmentmanager = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnadd = New System.Windows.Forms.Button()
        Me.btnupdate = New System.Windows.Forms.Button()
        Me.btndelete = New System.Windows.Forms.Button()
        Me.btnclear = New System.Windows.Forms.Button()
        Me.btnsearch = New System.Windows.Forms.Button()
        Me.btnrefresh = New System.Windows.Forms.Button()
        Me.txtsearch = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtname = New System.Windows.Forms.TextBox()
        Me.txtid = New System.Windows.Forms.TextBox()
        Me.combo_dep_manager = New System.Windows.Forms.ComboBox()
        CType(Me.Gridviewdepartment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(56, 162)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(130, 21)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Department ID : "
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(56, 248)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(156, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Department Name : "
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(56, 330)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(177, 21)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Department Manager : "
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 22.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(468, 52)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(239, 46)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "DEPARTMENT"
        '
        'Gridviewdepartment
        '
        Me.Gridviewdepartment.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Gridviewdepartment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Gridviewdepartment.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.departmentid, Me.departmentname, Me.departmentmanager})
        Me.Gridviewdepartment.Location = New System.Drawing.Point(520, 194)
        Me.Gridviewdepartment.Name = "Gridviewdepartment"
        Me.Gridviewdepartment.RowHeadersWidth = 51
        Me.Gridviewdepartment.RowTemplate.Height = 24
        Me.Gridviewdepartment.Size = New System.Drawing.Size(565, 254)
        Me.Gridviewdepartment.TabIndex = 7
        '
        'departmentid
        '
        Me.departmentid.HeaderText = "Department ID"
        Me.departmentid.MinimumWidth = 6
        Me.departmentid.Name = "departmentid"
        Me.departmentid.Width = 125
        '
        'departmentname
        '
        Me.departmentname.HeaderText = "Department Name"
        Me.departmentname.MinimumWidth = 6
        Me.departmentname.Name = "departmentname"
        Me.departmentname.Width = 125
        '
        'departmentmanager
        '
        Me.departmentmanager.HeaderText = "Department Manager"
        Me.departmentmanager.MinimumWidth = 6
        Me.departmentmanager.Name = "departmentmanager"
        Me.departmentmanager.Width = 125
        '
        'btnadd
        '
        Me.btnadd.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnadd.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnadd.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnadd.ForeColor = System.Drawing.SystemColors.Window
        Me.btnadd.Location = New System.Drawing.Point(542, 473)
        Me.btnadd.Name = "btnadd"
        Me.btnadd.Size = New System.Drawing.Size(104, 36)
        Me.btnadd.TabIndex = 8
        Me.btnadd.Text = "Add"
        Me.btnadd.UseVisualStyleBackColor = False
        '
        'btnupdate
        '
        Me.btnupdate.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnupdate.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnupdate.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnupdate.ForeColor = System.Drawing.SystemColors.Window
        Me.btnupdate.Location = New System.Drawing.Point(688, 473)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(104, 36)
        Me.btnupdate.TabIndex = 9
        Me.btnupdate.Text = "Update"
        Me.btnupdate.UseVisualStyleBackColor = False
        '
        'btndelete
        '
        Me.btndelete.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btndelete.BackColor = System.Drawing.Color.MidnightBlue
        Me.btndelete.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndelete.ForeColor = System.Drawing.SystemColors.Window
        Me.btndelete.Location = New System.Drawing.Point(837, 473)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(104, 36)
        Me.btndelete.TabIndex = 10
        Me.btndelete.Text = "Delete"
        Me.btndelete.UseVisualStyleBackColor = False
        '
        'btnclear
        '
        Me.btnclear.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnclear.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnclear.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnclear.ForeColor = System.Drawing.SystemColors.Window
        Me.btnclear.Location = New System.Drawing.Point(354, 412)
        Me.btnclear.Name = "btnclear"
        Me.btnclear.Size = New System.Drawing.Size(104, 36)
        Me.btnclear.TabIndex = 11
        Me.btnclear.Text = "Clear"
        Me.btnclear.UseVisualStyleBackColor = False
        '
        'btnsearch
        '
        Me.btnsearch.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnsearch.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnsearch.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsearch.ForeColor = System.Drawing.SystemColors.Window
        Me.btnsearch.Location = New System.Drawing.Point(982, 473)
        Me.btnsearch.Name = "btnsearch"
        Me.btnsearch.Size = New System.Drawing.Size(104, 36)
        Me.btnsearch.TabIndex = 12
        Me.btnsearch.Text = "Search"
        Me.btnsearch.UseVisualStyleBackColor = False
        '
        'btnrefresh
        '
        Me.btnrefresh.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnrefresh.BackColor = System.Drawing.SystemColors.Window
        Me.btnrefresh.Font = New System.Drawing.Font("Calibri", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnrefresh.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btnrefresh.Location = New System.Drawing.Point(982, 152)
        Me.btnrefresh.Name = "btnrefresh"
        Me.btnrefresh.Size = New System.Drawing.Size(104, 36)
        Me.btnrefresh.TabIndex = 13
        Me.btnrefresh.Text = "Refresh"
        Me.btnrefresh.UseVisualStyleBackColor = False
        '
        'txtsearch
        '
        Me.txtsearch.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtsearch.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txtsearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtsearch.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsearch.Location = New System.Drawing.Point(665, 156)
        Me.txtsearch.Name = "txtsearch"
        Me.txtsearch.Size = New System.Drawing.Size(311, 28)
        Me.txtsearch.TabIndex = 14
        Me.txtsearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label5
        '
        Me.Label5.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(516, 159)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(130, 21)
        Me.Label5.TabIndex = 15
        Me.Label5.Text = "Department ID : "
        '
        'txtname
        '
        Me.txtname.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtname.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txtname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtname.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtname.Location = New System.Drawing.Point(248, 246)
        Me.txtname.Name = "txtname"
        Me.txtname.Size = New System.Drawing.Size(210, 28)
        Me.txtname.TabIndex = 3
        '
        'txtid
        '
        Me.txtid.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtid.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txtid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtid.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtid.Location = New System.Drawing.Point(248, 160)
        Me.txtid.Name = "txtid"
        Me.txtid.Size = New System.Drawing.Size(210, 28)
        Me.txtid.TabIndex = 1
        '
        'combo_dep_manager
        '
        Me.combo_dep_manager.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.combo_dep_manager.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.combo_dep_manager.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.combo_dep_manager.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.combo_dep_manager.FormattingEnabled = True
        Me.combo_dep_manager.Location = New System.Drawing.Point(248, 322)
        Me.combo_dep_manager.Name = "combo_dep_manager"
        Me.combo_dep_manager.Size = New System.Drawing.Size(210, 29)
        Me.combo_dep_manager.TabIndex = 16
        '
        'Department
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1134, 577)
        Me.Controls.Add(Me.combo_dep_manager)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtsearch)
        Me.Controls.Add(Me.btnrefresh)
        Me.Controls.Add(Me.btnsearch)
        Me.Controls.Add(Me.btnclear)
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.btnupdate)
        Me.Controls.Add(Me.btnadd)
        Me.Controls.Add(Me.Gridviewdepartment)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtname)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtid)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Department"
        Me.Text = "Department"
        CType(Me.Gridviewdepartment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Gridviewdepartment As DataGridView
    Friend WithEvents departmentid As DataGridViewTextBoxColumn
    Friend WithEvents departmentname As DataGridViewTextBoxColumn
    Friend WithEvents departmentmanager As DataGridViewTextBoxColumn
    Friend WithEvents btnadd As Button
    Friend WithEvents btnupdate As Button
    Friend WithEvents btndelete As Button
    Friend WithEvents btnclear As Button
    Friend WithEvents btnsearch As Button
    Friend WithEvents btnrefresh As Button
    Friend WithEvents txtsearch As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtname As TextBox
    Friend WithEvents txtid As TextBox
    Friend WithEvents combo_dep_manager As ComboBox
End Class
