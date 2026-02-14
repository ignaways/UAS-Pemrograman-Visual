<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        cmbStatus = New ComboBox()
        btnSimpan = New Button()
        dtTanggal = New DateTimePicker()
        dgvAbsensi = New DataGridView()
        btnUpload = New Button()
        txtDokumen = New TextBox()
        GroupBox1 = New GroupBox()
        Label6 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        txtNama = New TextBox()
        Label2 = New Label()
        txtNIM = New TextBox()
        Label1 = New Label()
        Label5 = New Label()
        CType(dgvAbsensi, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' cmbStatus
        ' 
        cmbStatus.FormattingEnabled = True
        cmbStatus.Location = New Point(108, 170)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(200, 23)
        cmbStatus.TabIndex = 4
        cmbStatus.Text = "Hadir / Izin / Alpha"
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(108, 243)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(200, 36)
        btnSimpan.TabIndex = 5
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' dtTanggal
        ' 
        dtTanggal.Format = DateTimePickerFormat.Short
        dtTanggal.Location = New Point(108, 123)
        dtTanggal.Name = "dtTanggal"
        dtTanggal.Size = New Size(200, 23)
        dtTanggal.TabIndex = 8
        ' 
        ' dgvAbsensi
        ' 
        dgvAbsensi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvAbsensi.Location = New Point(30, 380)
        dgvAbsensi.Name = "dgvAbsensi"
        dgvAbsensi.Size = New Size(610, 222)
        dgvAbsensi.TabIndex = 9
        ' 
        ' btnUpload
        ' 
        btnUpload.Location = New Point(108, 199)
        btnUpload.Name = "btnUpload"
        btnUpload.Size = New Size(75, 23)
        btnUpload.TabIndex = 10
        btnUpload.Text = "Upload Dokumen"
        btnUpload.UseVisualStyleBackColor = True
        ' 
        ' txtDokumen
        ' 
        txtDokumen.Location = New Point(191, 199)
        txtDokumen.Name = "txtDokumen"
        txtDokumen.ReadOnly = True
        txtDokumen.Size = New Size(117, 23)
        txtDokumen.TabIndex = 11
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(txtNama)
        GroupBox1.Controls.Add(btnSimpan)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(txtDokumen)
        GroupBox1.Controls.Add(txtNIM)
        GroupBox1.Controls.Add(btnUpload)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(dtTanggal)
        GroupBox1.Controls.Add(cmbStatus)
        GroupBox1.Location = New Point(30, 24)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(341, 295)
        GroupBox1.TabIndex = 12
        GroupBox1.TabStop = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F)
        Label6.Location = New Point(17, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(105, 21)
        Label6.TabIndex = 14
        Label6.Text = "Form Absensi"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(47, 173)
        Label4.Name = "Label4"
        Label4.Size = New Size(39, 15)
        Label4.TabIndex = 13
        Label4.Text = "Status"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(39, 129)
        Label3.Name = "Label3"
        Label3.Size = New Size(49, 15)
        Label3.TabIndex = 12
        Label3.Text = "Tanggal"
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(108, 78)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(200, 23)
        txtNama.TabIndex = 7
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(49, 81)
        Label2.Name = "Label2"
        Label2.Size = New Size(39, 15)
        Label2.TabIndex = 6
        Label2.Text = "Nama"
        ' 
        ' txtNIM
        ' 
        txtNIM.Location = New Point(108, 33)
        txtNIM.Name = "txtNIM"
        txtNIM.Size = New Size(200, 23)
        txtNIM.TabIndex = 5
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(28, 36)
        Label1.Name = "Label1"
        Label1.Size = New Size(60, 15)
        Label1.TabIndex = 4
        Label1.Text = "NIM / NIP"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F)
        Label5.Location = New Point(30, 346)
        Label5.Name = "Label5"
        Label5.Size = New Size(103, 21)
        Label5.TabIndex = 13
        Label5.Text = "Tabel Absensi"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 625)
        Controls.Add(Label5)
        Controls.Add(GroupBox1)
        Controls.Add(dgvAbsensi)
        Name = "Form1"
        Text = "Form1"
        CType(dgvAbsensi, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents btnSimpan As Button
    Friend WithEvents dtTanggal As DateTimePicker
    Friend WithEvents dgvAbsensi As DataGridView
    Friend WithEvents btnUpload As Button
    Friend WithEvents txtDokumen As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtNama As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtNIM As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label

End Class
