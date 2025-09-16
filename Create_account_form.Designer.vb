<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Create_account_form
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Create_account_form))
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtcreate_user = New System.Windows.Forms.TextBox()
        Me.txtcreate_password = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtcreate_comfirmpwd = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.create_checkbox = New System.Windows.Forms.CheckBox()
        Me.btncreate = New System.Windows.Forms.Button()
        Me.btnback = New System.Windows.Forms.Button()
        Me.active = New System.Windows.Forms.CheckBox()
        Me.admin = New System.Windows.Forms.CheckBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox1.Location = New System.Drawing.Point(0, 61)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(634, 484)
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Cambria", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label1.Location = New System.Drawing.Point(383, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(247, 38)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Create Account"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.MidnightBlue
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1022, 69)
        Me.Panel1.TabIndex = 2
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Location = New System.Drawing.Point(770, 75)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(110, 98)
        Me.PictureBox2.TabIndex = 3
        Me.PictureBox2.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(667, 242)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(52, 21)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "User :"
        '
        'txtcreate_user
        '
        Me.txtcreate_user.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txtcreate_user.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtcreate_user.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcreate_user.Location = New System.Drawing.Point(797, 240)
        Me.txtcreate_user.Name = "txtcreate_user"
        Me.txtcreate_user.Size = New System.Drawing.Size(192, 28)
        Me.txtcreate_user.TabIndex = 5
        '
        'txtcreate_password
        '
        Me.txtcreate_password.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txtcreate_password.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtcreate_password.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcreate_password.Location = New System.Drawing.Point(797, 295)
        Me.txtcreate_password.Name = "txtcreate_password"
        Me.txtcreate_password.Size = New System.Drawing.Size(192, 28)
        Me.txtcreate_password.TabIndex = 7
        Me.txtcreate_password.UseSystemPasswordChar = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(667, 295)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(87, 21)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Password :"
        '
        'txtcreate_comfirmpwd
        '
        Me.txtcreate_comfirmpwd.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txtcreate_comfirmpwd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtcreate_comfirmpwd.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcreate_comfirmpwd.Location = New System.Drawing.Point(797, 356)
        Me.txtcreate_comfirmpwd.Name = "txtcreate_comfirmpwd"
        Me.txtcreate_comfirmpwd.Size = New System.Drawing.Size(192, 28)
        Me.txtcreate_comfirmpwd.TabIndex = 9
        Me.txtcreate_comfirmpwd.UseSystemPasswordChar = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(667, 363)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(116, 21)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Comfirm-pwd :"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(766, 176)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(118, 21)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Create Account"
        '
        'create_checkbox
        '
        Me.create_checkbox.AutoSize = True
        Me.create_checkbox.Location = New System.Drawing.Point(863, 329)
        Me.create_checkbox.Name = "create_checkbox"
        Me.create_checkbox.Size = New System.Drawing.Size(126, 21)
        Me.create_checkbox.TabIndex = 11
        Me.create_checkbox.Text = "show password"
        Me.create_checkbox.UseVisualStyleBackColor = True
        '
        'btncreate
        '
        Me.btncreate.BackColor = System.Drawing.Color.MidnightBlue
        Me.btncreate.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncreate.ForeColor = System.Drawing.Color.Transparent
        Me.btncreate.Location = New System.Drawing.Point(851, 456)
        Me.btncreate.Name = "btncreate"
        Me.btncreate.Size = New System.Drawing.Size(129, 40)
        Me.btncreate.TabIndex = 12
        Me.btncreate.Text = "Create"
        Me.btncreate.UseVisualStyleBackColor = False
        '
        'btnback
        '
        Me.btnback.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnback.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnback.ForeColor = System.Drawing.Color.Transparent
        Me.btnback.Location = New System.Drawing.Point(692, 456)
        Me.btnback.Name = "btnback"
        Me.btnback.Size = New System.Drawing.Size(129, 40)
        Me.btnback.TabIndex = 13
        Me.btnback.Text = "log in"
        Me.btnback.UseVisualStyleBackColor = False
        '
        'active
        '
        Me.active.AutoSize = True
        Me.active.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.active.Location = New System.Drawing.Point(920, 205)
        Me.active.Name = "active"
        Me.active.Size = New System.Drawing.Size(68, 21)
        Me.active.TabIndex = 15
        Me.active.Text = "Active"
        Me.active.UseVisualStyleBackColor = True
        '
        'admin
        '
        Me.admin.AutoSize = True
        Me.admin.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.admin.Location = New System.Drawing.Point(920, 178)
        Me.admin.Name = "admin"
        Me.admin.Size = New System.Drawing.Size(69, 21)
        Me.admin.TabIndex = 14
        Me.admin.Text = "Admin"
        Me.admin.UseVisualStyleBackColor = True
        '
        'Create_account_form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1020, 542)
        Me.Controls.Add(Me.active)
        Me.Controls.Add(Me.admin)
        Me.Controls.Add(Me.btnback)
        Me.Controls.Add(Me.btncreate)
        Me.Controls.Add(Me.create_checkbox)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtcreate_comfirmpwd)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtcreate_password)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtcreate_user)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Name = "Create_account_form"
        Me.Text = "Create_account_form"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtcreate_user As TextBox
    Friend WithEvents txtcreate_password As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtcreate_comfirmpwd As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents create_checkbox As CheckBox
    Friend WithEvents btncreate As Button
    Friend WithEvents btnback As Button
    Friend WithEvents active As CheckBox
    Friend WithEvents admin As CheckBox
End Class
