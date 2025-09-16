<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class dashboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(dashboard))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtemp_id = New System.Windows.Forms.TextBox()
        Me.txtf_name = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtl_name = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtemail = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtphone = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.hire_date = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.active = New System.Windows.Forms.CheckBox()
        Me.admin = New System.Windows.Forms.CheckBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.checkprivilige = New System.Windows.Forms.CheckBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.btndep = New System.Windows.Forms.Button()
        Me.btnsalary = New System.Windows.Forms.Button()
        Me.btnhistory = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.radbtnmale = New System.Windows.Forms.RadioButton()
        Me.radbtnfemale = New System.Windows.Forms.RadioButton()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnmanager = New System.Windows.Forms.Button()
        Me.btnswitchuser = New System.Windows.Forms.Button()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.btnadd = New System.Windows.Forms.Button()
        Me.combodep = New System.Windows.Forms.ComboBox()
        Me.Gridviewemployee = New System.Windows.Forms.DataGridView()
        Me.emp_id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.first_name = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.last_name = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.gender_ = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.email = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.phone = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.hire_date_ = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dep_id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnupdate = New System.Windows.Forms.Button()
        Me.btndelete = New System.Windows.Forms.Button()
        Me.btnsearch = New System.Windows.Forms.Button()
        Me.btnrefresh = New System.Windows.Forms.Button()
        Me.txtsearch = New System.Windows.Forms.TextBox()
        Me.btnaboutform = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.Gridviewemployee, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(37, 132)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(35, 21)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ID :"
        '
        'txtemp_id
        '
        Me.txtemp_id.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtemp_id.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtemp_id.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtemp_id.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtemp_id.Location = New System.Drawing.Point(139, 125)
        Me.txtemp_id.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtemp_id.Name = "txtemp_id"
        Me.txtemp_id.Size = New System.Drawing.Size(172, 28)
        Me.txtemp_id.TabIndex = 1
        Me.txtemp_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtf_name
        '
        Me.txtf_name.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtf_name.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtf_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtf_name.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtf_name.Location = New System.Drawing.Point(139, 189)
        Me.txtf_name.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtf_name.Name = "txtf_name"
        Me.txtf_name.Size = New System.Drawing.Size(172, 28)
        Me.txtf_name.TabIndex = 3
        Me.txtf_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(34, 196)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(96, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "First Name :"
        '
        'txtl_name
        '
        Me.txtl_name.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtl_name.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtl_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtl_name.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtl_name.Location = New System.Drawing.Point(487, 189)
        Me.txtl_name.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtl_name.Name = "txtl_name"
        Me.txtl_name.Size = New System.Drawing.Size(177, 28)
        Me.txtl_name.TabIndex = 5
        Me.txtl_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(376, 196)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(93, 21)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Last Name :"
        '
        'txtemail
        '
        Me.txtemail.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtemail.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtemail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtemail.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtemail.Location = New System.Drawing.Point(139, 248)
        Me.txtemail.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtemail.Name = "txtemail"
        Me.txtemail.Size = New System.Drawing.Size(172, 28)
        Me.txtemail.TabIndex = 7
        Me.txtemail.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(34, 255)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(57, 21)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Email :"
        '
        'txtphone
        '
        Me.txtphone.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtphone.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtphone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtphone.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtphone.Location = New System.Drawing.Point(487, 248)
        Me.txtphone.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtphone.Name = "txtphone"
        Me.txtphone.Size = New System.Drawing.Size(175, 28)
        Me.txtphone.TabIndex = 9
        Me.txtphone.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label5
        '
        Me.Label5.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(376, 255)
        Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(64, 21)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Phone :"
        '
        'hire_date
        '
        Me.hire_date.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.hire_date.CalendarFont = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.hire_date.CalendarMonthBackground = System.Drawing.SystemColors.ActiveCaption
        Me.hire_date.Font = New System.Drawing.Font("Calibri", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.hire_date.Location = New System.Drawing.Point(139, 313)
        Me.hire_date.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.hire_date.Name = "hire_date"
        Me.hire_date.Size = New System.Drawing.Size(172, 23)
        Me.hire_date.TabIndex = 10
        '
        'Label6
        '
        Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(34, 315)
        Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(87, 21)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "Hire Date :"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.MidnightBlue
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.checkprivilige)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1275, 72)
        Me.Panel1.TabIndex = 12
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.MidnightBlue
        Me.Panel3.Controls.Add(Me.active)
        Me.Panel3.Controls.Add(Me.admin)
        Me.Panel3.Controls.Add(Me.Label9)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1275, 72)
        Me.Panel3.TabIndex = 13
        '
        'active
        '
        Me.active.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.active.AutoSize = True
        Me.active.Enabled = False
        Me.active.ForeColor = System.Drawing.SystemColors.Window
        Me.active.Location = New System.Drawing.Point(1197, 39)
        Me.active.Name = "active"
        Me.active.Size = New System.Drawing.Size(65, 21)
        Me.active.TabIndex = 2
        Me.active.Text = "Active"
        Me.active.UseVisualStyleBackColor = True
        '
        'admin
        '
        Me.admin.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.admin.AutoSize = True
        Me.admin.Enabled = False
        Me.admin.ForeColor = System.Drawing.SystemColors.Window
        Me.admin.Location = New System.Drawing.Point(1197, 12)
        Me.admin.Name = "admin"
        Me.admin.Size = New System.Drawing.Size(66, 21)
        Me.admin.TabIndex = 1
        Me.admin.Text = "Admin"
        Me.admin.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Calibri", 22.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.SystemColors.Control
        Me.Label9.Location = New System.Drawing.Point(346, 9)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(627, 46)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "Human Resourse Management System"
        '
        'checkprivilige
        '
        Me.checkprivilige.AutoSize = True
        Me.checkprivilige.ForeColor = System.Drawing.SystemColors.Window
        Me.checkprivilige.Location = New System.Drawing.Point(1162, 15)
        Me.checkprivilige.Name = "checkprivilige"
        Me.checkprivilige.Size = New System.Drawing.Size(66, 21)
        Me.checkprivilige.TabIndex = 1
        Me.checkprivilige.Text = "Admin"
        Me.checkprivilige.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Calibri", 22.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.SystemColors.Control
        Me.Label7.Location = New System.Drawing.Point(321, 15)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(627, 46)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "Human Resourse Management System"
        '
        'btndep
        '
        Me.btndep.BackColor = System.Drawing.Color.MidnightBlue
        Me.btndep.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndep.ForeColor = System.Drawing.SystemColors.Window
        Me.btndep.Location = New System.Drawing.Point(370, 79)
        Me.btndep.Name = "btndep"
        Me.btndep.Size = New System.Drawing.Size(128, 34)
        Me.btndep.TabIndex = 13
        Me.btndep.Text = "Department"
        Me.btndep.UseVisualStyleBackColor = False
        '
        'btnsalary
        '
        Me.btnsalary.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnsalary.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnsalary.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsalary.ForeColor = System.Drawing.SystemColors.Window
        Me.btnsalary.Location = New System.Drawing.Point(34, 79)
        Me.btnsalary.Name = "btnsalary"
        Me.btnsalary.Size = New System.Drawing.Size(128, 34)
        Me.btnsalary.TabIndex = 14
        Me.btnsalary.Text = "Salary"
        Me.btnsalary.UseVisualStyleBackColor = False
        '
        'btnhistory
        '
        Me.btnhistory.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnhistory.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnhistory.ForeColor = System.Drawing.SystemColors.Window
        Me.btnhistory.Location = New System.Drawing.Point(205, 79)
        Me.btnhistory.Name = "btnhistory"
        Me.btnhistory.Size = New System.Drawing.Size(128, 34)
        Me.btnhistory.TabIndex = 15
        Me.btnhistory.Text = "Job History"
        Me.btnhistory.UseVisualStyleBackColor = False
        '
        'Label8
        '
        Me.Label8.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(376, 127)
        Me.Label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(72, 21)
        Me.Label8.TabIndex = 16
        Me.Label8.Text = "Gender :"
        '
        'radbtnmale
        '
        Me.radbtnmale.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.radbtnmale.AutoSize = True
        Me.radbtnmale.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radbtnmale.Location = New System.Drawing.Point(487, 123)
        Me.radbtnmale.Name = "radbtnmale"
        Me.radbtnmale.Size = New System.Drawing.Size(67, 25)
        Me.radbtnmale.TabIndex = 17
        Me.radbtnmale.TabStop = True
        Me.radbtnmale.Text = "Male"
        Me.radbtnmale.UseVisualStyleBackColor = True
        '
        'radbtnfemale
        '
        Me.radbtnfemale.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.radbtnfemale.AutoSize = True
        Me.radbtnfemale.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radbtnfemale.Location = New System.Drawing.Point(581, 123)
        Me.radbtnfemale.Name = "radbtnfemale"
        Me.radbtnfemale.Size = New System.Drawing.Size(83, 25)
        Me.radbtnfemale.TabIndex = 18
        Me.radbtnfemale.TabStop = True
        Me.radbtnfemale.Text = "Female"
        Me.radbtnfemale.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(376, 315)
        Me.Label10.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(106, 21)
        Me.Label10.TabIndex = 20
        Me.Label10.Text = "Department :"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(3, 134)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(535, 271)
        Me.PictureBox1.TabIndex = 22
        Me.PictureBox1.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel2.BackColor = System.Drawing.SystemColors.Window
        Me.Panel2.Controls.Add(Me.btnaboutform)
        Me.Panel2.Controls.Add(Me.btnmanager)
        Me.Panel2.Controls.Add(Me.btnswitchuser)
        Me.Panel2.Controls.Add(Me.Label12)
        Me.Panel2.Controls.Add(Me.btnhistory)
        Me.Panel2.Controls.Add(Me.PictureBox1)
        Me.Panel2.Controls.Add(Me.btnsalary)
        Me.Panel2.Controls.Add(Me.btndep)
        Me.Panel2.Location = New System.Drawing.Point(690, 117)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(537, 408)
        Me.Panel2.TabIndex = 23
        '
        'btnmanager
        '
        Me.btnmanager.Location = New System.Drawing.Point(426, 0)
        Me.btnmanager.Name = "btnmanager"
        Me.btnmanager.Size = New System.Drawing.Size(108, 39)
        Me.btnmanager.TabIndex = 32
        Me.btnmanager.Text = "Manager"
        Me.btnmanager.UseVisualStyleBackColor = True
        Me.btnmanager.Visible = False
        '
        'btnswitchuser
        '
        Me.btnswitchuser.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnswitchuser.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnswitchuser.ForeColor = System.Drawing.SystemColors.Window
        Me.btnswitchuser.Location = New System.Drawing.Point(417, 360)
        Me.btnswitchuser.Name = "btnswitchuser"
        Me.btnswitchuser.Size = New System.Drawing.Size(117, 43)
        Me.btnswitchuser.TabIndex = 31
        Me.btnswitchuser.Text = "switch user"
        Me.btnswitchuser.UseVisualStyleBackColor = False
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Calibri", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label12.Location = New System.Drawing.Point(167, 15)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(195, 37)
        Me.Label12.TabIndex = 23
        Me.Label12.Text = "Customization"
        '
        'btnadd
        '
        Me.btnadd.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnadd.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnadd.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnadd.ForeColor = System.Drawing.SystemColors.Window
        Me.btnadd.Location = New System.Drawing.Point(41, 383)
        Me.btnadd.Name = "btnadd"
        Me.btnadd.Size = New System.Drawing.Size(140, 47)
        Me.btnadd.TabIndex = 27
        Me.btnadd.Text = "Add"
        Me.btnadd.UseVisualStyleBackColor = False
        '
        'combodep
        '
        Me.combodep.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.combodep.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.combodep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.combodep.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.combodep.FormattingEnabled = True
        Me.combodep.Location = New System.Drawing.Point(485, 312)
        Me.combodep.Name = "combodep"
        Me.combodep.Size = New System.Drawing.Size(177, 29)
        Me.combodep.TabIndex = 25
        '
        'Gridviewemployee
        '
        Me.Gridviewemployee.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Gridviewemployee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Gridviewemployee.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.emp_id, Me.first_name, Me.last_name, Me.gender_, Me.email, Me.phone, Me.hire_date_, Me.dep_id})
        Me.Gridviewemployee.Location = New System.Drawing.Point(112, 549)
        Me.Gridviewemployee.Name = "Gridviewemployee"
        Me.Gridviewemployee.RowHeadersWidth = 51
        Me.Gridviewemployee.RowTemplate.Height = 24
        Me.Gridviewemployee.Size = New System.Drawing.Size(1053, 199)
        Me.Gridviewemployee.TabIndex = 30
        '
        'emp_id
        '
        Me.emp_id.HeaderText = "Employee ID"
        Me.emp_id.MinimumWidth = 6
        Me.emp_id.Name = "emp_id"
        Me.emp_id.Width = 125
        '
        'first_name
        '
        Me.first_name.HeaderText = "First Name"
        Me.first_name.MinimumWidth = 6
        Me.first_name.Name = "first_name"
        Me.first_name.Width = 125
        '
        'last_name
        '
        Me.last_name.HeaderText = "Last Name"
        Me.last_name.MinimumWidth = 6
        Me.last_name.Name = "last_name"
        Me.last_name.Width = 125
        '
        'gender_
        '
        Me.gender_.HeaderText = "Gender"
        Me.gender_.MinimumWidth = 6
        Me.gender_.Name = "gender_"
        Me.gender_.Width = 125
        '
        'email
        '
        Me.email.HeaderText = "Email"
        Me.email.MinimumWidth = 6
        Me.email.Name = "email"
        Me.email.Width = 125
        '
        'phone
        '
        Me.phone.HeaderText = "Phone"
        Me.phone.MinimumWidth = 6
        Me.phone.Name = "phone"
        Me.phone.Width = 125
        '
        'hire_date_
        '
        Me.hire_date_.HeaderText = "Hire Date"
        Me.hire_date_.MinimumWidth = 6
        Me.hire_date_.Name = "hire_date_"
        Me.hire_date_.Width = 125
        '
        'dep_id
        '
        Me.dep_id.HeaderText = "Department ID"
        Me.dep_id.MinimumWidth = 6
        Me.dep_id.Name = "dep_id"
        Me.dep_id.Width = 125
        '
        'btnupdate
        '
        Me.btnupdate.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnupdate.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnupdate.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnupdate.ForeColor = System.Drawing.SystemColors.Window
        Me.btnupdate.Location = New System.Drawing.Point(282, 383)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(140, 47)
        Me.btnupdate.TabIndex = 31
        Me.btnupdate.Text = "Update"
        Me.btnupdate.UseVisualStyleBackColor = False
        '
        'btndelete
        '
        Me.btndelete.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btndelete.BackColor = System.Drawing.Color.MidnightBlue
        Me.btndelete.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndelete.ForeColor = System.Drawing.SystemColors.Window
        Me.btndelete.Location = New System.Drawing.Point(524, 383)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(140, 47)
        Me.btndelete.TabIndex = 32
        Me.btndelete.Text = "Delete"
        Me.btndelete.UseVisualStyleBackColor = False
        '
        'btnsearch
        '
        Me.btnsearch.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnsearch.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnsearch.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsearch.ForeColor = System.Drawing.SystemColors.Window
        Me.btnsearch.Location = New System.Drawing.Point(112, 505)
        Me.btnsearch.Name = "btnsearch"
        Me.btnsearch.Size = New System.Drawing.Size(112, 33)
        Me.btnsearch.TabIndex = 33
        Me.btnsearch.Text = "Search"
        Me.btnsearch.UseVisualStyleBackColor = False
        '
        'btnrefresh
        '
        Me.btnrefresh.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnrefresh.BackColor = System.Drawing.SystemColors.Window
        Me.btnrefresh.Font = New System.Drawing.Font("Calibri", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnrefresh.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btnrefresh.Location = New System.Drawing.Point(583, 508)
        Me.btnrefresh.Name = "btnrefresh"
        Me.btnrefresh.Size = New System.Drawing.Size(81, 29)
        Me.btnrefresh.TabIndex = 34
        Me.btnrefresh.Text = "refresh"
        Me.btnrefresh.UseVisualStyleBackColor = False
        '
        'txtsearch
        '
        Me.txtsearch.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtsearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtsearch.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsearch.Location = New System.Drawing.Point(230, 509)
        Me.txtsearch.Name = "txtsearch"
        Me.txtsearch.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtsearch.Size = New System.Drawing.Size(345, 28)
        Me.txtsearch.TabIndex = 35
        Me.txtsearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnaboutform
        '
        Me.btnaboutform.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnaboutform.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnaboutform.ForeColor = System.Drawing.SystemColors.Window
        Me.btnaboutform.Location = New System.Drawing.Point(6, 360)
        Me.btnaboutform.Name = "btnaboutform"
        Me.btnaboutform.Size = New System.Drawing.Size(117, 43)
        Me.btnaboutform.TabIndex = 33
        Me.btnaboutform.Text = "About Us"
        Me.btnaboutform.UseVisualStyleBackColor = False
        '
        'dashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1275, 774)
        Me.Controls.Add(Me.txtsearch)
        Me.Controls.Add(Me.btnrefresh)
        Me.Controls.Add(Me.btnsearch)
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.btnupdate)
        Me.Controls.Add(Me.Gridviewemployee)
        Me.Controls.Add(Me.btnadd)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.combodep)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.radbtnfemale)
        Me.Controls.Add(Me.radbtnmale)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.hire_date)
        Me.Controls.Add(Me.txtphone)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtemail)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtl_name)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtf_name)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtemp_id)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Calibri", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.Name = "dashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Human Resourse Managerment System"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.Gridviewemployee, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtemp_id As TextBox
    Friend WithEvents txtf_name As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtl_name As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtemail As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtphone As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents hire_date As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents btndep As Button
    Friend WithEvents btnsalary As Button
    Friend WithEvents btnhistory As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents radbtnmale As RadioButton
    Friend WithEvents radbtnfemale As RadioButton
    Friend WithEvents Label10 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label12 As Label
    Friend WithEvents btnadd As Button
    Friend WithEvents combodep As ComboBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents active As CheckBox
    Friend WithEvents admin As CheckBox
    Friend WithEvents Label9 As Label
    Friend WithEvents checkprivilige As CheckBox
    Friend WithEvents btnswitchuser As Button
    Friend WithEvents btnmanager As Button
    Friend WithEvents Gridviewemployee As DataGridView
    Friend WithEvents emp_id As DataGridViewTextBoxColumn
    Friend WithEvents first_name As DataGridViewTextBoxColumn
    Friend WithEvents last_name As DataGridViewTextBoxColumn
    Friend WithEvents gender_ As DataGridViewTextBoxColumn
    Friend WithEvents email As DataGridViewTextBoxColumn
    Friend WithEvents phone As DataGridViewTextBoxColumn
    Friend WithEvents hire_date_ As DataGridViewTextBoxColumn
    Friend WithEvents dep_id As DataGridViewTextBoxColumn
    Friend WithEvents btnupdate As Button
    Friend WithEvents btndelete As Button
    Friend WithEvents btnsearch As Button
    Friend WithEvents btnrefresh As Button
    Friend WithEvents txtsearch As TextBox
    Friend WithEvents btnaboutform As Button
End Class
