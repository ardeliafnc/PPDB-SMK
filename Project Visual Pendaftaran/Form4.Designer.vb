<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form4))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Button9 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.LabelPeminatan = New System.Windows.Forms.Label()
        Me.DateTimePickerTglLahir = New System.Windows.Forms.DateTimePicker()
        Me.ButtonSimpan = New System.Windows.Forms.Button()
        Me.TextBoxEmail = New System.Windows.Forms.TextBox()
        Me.TextBoxTelp = New System.Windows.Forms.TextBox()
        Me.TextBoxAlamat = New System.Windows.Forms.RichTextBox()
        Me.ComboBoxAgama = New System.Windows.Forms.ComboBox()
        Me.RadioButtonL = New System.Windows.Forms.RadioButton()
        Me.RadioButtonP = New System.Windows.Forms.RadioButton()
        Me.TextBoxTempatLahir = New System.Windows.Forms.TextBox()
        Me.TextBoxNIK = New System.Windows.Forms.TextBox()
        Me.TextBoxNISN = New System.Windows.Forms.TextBox()
        Me.TextBoxNama = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.SteelBlue
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.PictureBox1)
        Me.GroupBox1.Location = New System.Drawing.Point(-2, -1)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox1.Size = New System.Drawing.Size(812, 64)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Nirmala UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Location = New System.Drawing.Point(189, 8)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(109, 46)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "PPDB"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(40, 7)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(59, 49)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 4
        Me.PictureBox1.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.Info
        Me.Panel1.Controls.Add(Me.Button9)
        Me.Panel1.Controls.Add(Me.Button5)
        Me.Panel1.Location = New System.Drawing.Point(-2, 60)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(163, 532)
        Me.Panel1.TabIndex = 11
        '
        'Button9
        '
        Me.Button9.BackColor = System.Drawing.Color.Red
        Me.Button9.ForeColor = System.Drawing.SystemColors.Control
        Me.Button9.Location = New System.Drawing.Point(23, 470)
        Me.Button9.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Button9.Name = "Button9"
        Me.Button9.Size = New System.Drawing.Size(114, 33)
        Me.Button9.TabIndex = 9
        Me.Button9.Text = "Log Out"
        Me.Button9.UseVisualStyleBackColor = False
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.SystemColors.Info
        Me.Button5.Font = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.ForeColor = System.Drawing.Color.SteelBlue
        Me.Button5.Location = New System.Drawing.Point(-10, 28)
        Me.Button5.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(182, 44)
        Me.Button5.TabIndex = 5
        Me.Button5.Text = "Dashboard"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Panel2.Controls.Add(Me.LabelPeminatan)
        Me.Panel2.Controls.Add(Me.DateTimePickerTglLahir)
        Me.Panel2.Controls.Add(Me.ButtonSimpan)
        Me.Panel2.Controls.Add(Me.TextBoxEmail)
        Me.Panel2.Controls.Add(Me.TextBoxTelp)
        Me.Panel2.Controls.Add(Me.TextBoxAlamat)
        Me.Panel2.Controls.Add(Me.ComboBoxAgama)
        Me.Panel2.Controls.Add(Me.RadioButtonL)
        Me.Panel2.Controls.Add(Me.RadioButtonP)
        Me.Panel2.Controls.Add(Me.TextBoxTempatLahir)
        Me.Panel2.Controls.Add(Me.TextBoxNIK)
        Me.Panel2.Controls.Add(Me.TextBoxNISN)
        Me.Panel2.Controls.Add(Me.TextBoxNama)
        Me.Panel2.Controls.Add(Me.Label11)
        Me.Panel2.Controls.Add(Me.Label10)
        Me.Panel2.Controls.Add(Me.Label9)
        Me.Panel2.Controls.Add(Me.Label8)
        Me.Panel2.Controls.Add(Me.Label7)
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Location = New System.Drawing.Point(161, 62)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(608, 532)
        Me.Panel2.TabIndex = 12
        '
        'LabelPeminatan
        '
        Me.LabelPeminatan.AutoSize = True
        Me.LabelPeminatan.Location = New System.Drawing.Point(7, 26)
        Me.LabelPeminatan.Name = "LabelPeminatan"
        Me.LabelPeminatan.Size = New System.Drawing.Size(55, 16)
        Me.LabelPeminatan.TabIndex = 5
        Me.LabelPeminatan.Text = "Label12"
        '
        'DateTimePickerTglLahir
        '
        Me.DateTimePickerTglLahir.Location = New System.Drawing.Point(385, 175)
        Me.DateTimePickerTglLahir.Name = "DateTimePickerTglLahir"
        Me.DateTimePickerTglLahir.Size = New System.Drawing.Size(200, 22)
        Me.DateTimePickerTglLahir.TabIndex = 21
        '
        'ButtonSimpan
        '
        Me.ButtonSimpan.BackColor = System.Drawing.Color.Lime
        Me.ButtonSimpan.Location = New System.Drawing.Point(487, 482)
        Me.ButtonSimpan.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.ButtonSimpan.Name = "ButtonSimpan"
        Me.ButtonSimpan.Size = New System.Drawing.Size(97, 28)
        Me.ButtonSimpan.TabIndex = 20
        Me.ButtonSimpan.Text = "SIMPAN"
        Me.ButtonSimpan.UseVisualStyleBackColor = False
        '
        'TextBoxEmail
        '
        Me.TextBoxEmail.Location = New System.Drawing.Point(193, 433)
        Me.TextBoxEmail.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TextBoxEmail.Multiline = True
        Me.TextBoxEmail.Name = "TextBoxEmail"
        Me.TextBoxEmail.Size = New System.Drawing.Size(392, 28)
        Me.TextBoxEmail.TabIndex = 19
        '
        'TextBoxTelp
        '
        Me.TextBoxTelp.Location = New System.Drawing.Point(193, 384)
        Me.TextBoxTelp.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TextBoxTelp.Multiline = True
        Me.TextBoxTelp.Name = "TextBoxTelp"
        Me.TextBoxTelp.Size = New System.Drawing.Size(392, 28)
        Me.TextBoxTelp.TabIndex = 18
        '
        'TextBoxAlamat
        '
        Me.TextBoxAlamat.Location = New System.Drawing.Point(193, 295)
        Me.TextBoxAlamat.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TextBoxAlamat.Name = "TextBoxAlamat"
        Me.TextBoxAlamat.Size = New System.Drawing.Size(392, 76)
        Me.TextBoxAlamat.TabIndex = 17
        Me.TextBoxAlamat.Text = ""
        '
        'ComboBoxAgama
        '
        Me.ComboBoxAgama.FormattingEnabled = True
        Me.ComboBoxAgama.Items.AddRange(New Object() {"Islam", "Kristen Protestan", "Kristen Katolik", "Hindu", "Buddha", "Konghucu"})
        Me.ComboBoxAgama.Location = New System.Drawing.Point(193, 257)
        Me.ComboBoxAgama.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.ComboBoxAgama.Name = "ComboBoxAgama"
        Me.ComboBoxAgama.Size = New System.Drawing.Size(122, 24)
        Me.ComboBoxAgama.TabIndex = 16
        '
        'RadioButtonL
        '
        Me.RadioButtonL.AutoSize = True
        Me.RadioButtonL.Location = New System.Drawing.Point(276, 224)
        Me.RadioButtonL.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.RadioButtonL.Name = "RadioButtonL"
        Me.RadioButtonL.Size = New System.Drawing.Size(35, 20)
        Me.RadioButtonL.TabIndex = 15
        Me.RadioButtonL.TabStop = True
        Me.RadioButtonL.Text = "L"
        Me.RadioButtonL.UseVisualStyleBackColor = True
        '
        'RadioButtonP
        '
        Me.RadioButtonP.AutoSize = True
        Me.RadioButtonP.Location = New System.Drawing.Point(193, 222)
        Me.RadioButtonP.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.RadioButtonP.Name = "RadioButtonP"
        Me.RadioButtonP.Size = New System.Drawing.Size(37, 20)
        Me.RadioButtonP.TabIndex = 14
        Me.RadioButtonP.TabStop = True
        Me.RadioButtonP.Text = "P"
        Me.RadioButtonP.UseVisualStyleBackColor = True
        '
        'TextBoxTempatLahir
        '
        Me.TextBoxTempatLahir.Location = New System.Drawing.Point(193, 174)
        Me.TextBoxTempatLahir.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TextBoxTempatLahir.Multiline = True
        Me.TextBoxTempatLahir.Name = "TextBoxTempatLahir"
        Me.TextBoxTempatLahir.Size = New System.Drawing.Size(186, 28)
        Me.TextBoxTempatLahir.TabIndex = 13
        '
        'TextBoxNIK
        '
        Me.TextBoxNIK.Location = New System.Drawing.Point(193, 127)
        Me.TextBoxNIK.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TextBoxNIK.Multiline = True
        Me.TextBoxNIK.Name = "TextBoxNIK"
        Me.TextBoxNIK.Size = New System.Drawing.Size(392, 28)
        Me.TextBoxNIK.TabIndex = 12
        '
        'TextBoxNISN
        '
        Me.TextBoxNISN.Location = New System.Drawing.Point(193, 84)
        Me.TextBoxNISN.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TextBoxNISN.Multiline = True
        Me.TextBoxNISN.Name = "TextBoxNISN"
        Me.TextBoxNISN.Size = New System.Drawing.Size(392, 28)
        Me.TextBoxNISN.TabIndex = 11
        '
        'TextBoxNama
        '
        Me.TextBoxNama.Location = New System.Drawing.Point(193, 46)
        Me.TextBoxNama.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TextBoxNama.Multiline = True
        Me.TextBoxNama.Name = "TextBoxNama"
        Me.TextBoxNama.Size = New System.Drawing.Size(392, 28)
        Me.TextBoxNama.TabIndex = 10
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(135, 435)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(39, 17)
        Me.Label11.TabIndex = 9
        Me.Label11.Text = "Email"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(92, 386)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(81, 17)
        Me.Label10.TabIndex = 8
        Me.Label10.Text = "No. Telepon"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(129, 298)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(49, 17)
        Me.Label9.TabIndex = 7
        Me.Label9.Text = "Alamat"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(125, 259)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(50, 17)
        Me.Label8.TabIndex = 6
        Me.Label8.Text = "Agama"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(89, 224)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(87, 17)
        Me.Label7.TabIndex = 5
        Me.Label7.Text = "Jenis Kelamin"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(31, 180)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(144, 17)
        Me.Label6.TabIndex = 4
        Me.Label6.Text = "Tempat, Tanggal Lahir"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(139, 131)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(29, 17)
        Me.Label5.TabIndex = 3
        Me.Label5.Text = "NIK"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(129, 86)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(38, 17)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "NISN"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(125, 54)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(43, 17)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Nama"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label2.Location = New System.Drawing.Point(6, 3)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(241, 21)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "FORMULIR  PENDAFTARAN"
        '
        'Form4
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(770, 590)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "Form4"
        Me.Text = "Form4"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button9 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents RadioButtonL As RadioButton
    Friend WithEvents RadioButtonP As RadioButton
    Friend WithEvents TextBoxTempatLahir As TextBox
    Friend WithEvents TextBoxNIK As TextBox
    Friend WithEvents TextBoxNISN As TextBox
    Friend WithEvents TextBoxNama As TextBox
    Friend WithEvents TextBoxEmail As TextBox
    Friend WithEvents TextBoxTelp As TextBox
    Friend WithEvents TextBoxAlamat As RichTextBox
    Friend WithEvents ComboBoxAgama As ComboBox
    Friend WithEvents ButtonSimpan As Button
    Friend WithEvents DateTimePickerTglLahir As DateTimePicker
    Friend WithEvents LabelPeminatan As Label
End Class
