Imports System.IO
Public Class Form1

    ' PROCEDURE untuk menyimpan absensi ke file
    Sub SimpanAbsensi()
        Dim filePath As String = "DB_Absensi.txt"

        If txtNIM.Text = "" Or txtNama.Text = "" Or cmbStatus.SelectedIndex = -1 Then
            MessageBox.Show("Data belum lengkap!")
            Exit Sub
        End If

        If cmbStatus.SelectedItem.ToString() = "Izin" And txtDokumen.Text = "" Then
            MessageBox.Show("Dokumen wajib diupload untuk status Izin!")
            Exit Sub
        End If

        Dim tanggal As String = dtTanggal.Value.ToString("yyyy-MM-dd")
        Dim nim As String = txtNIM.Text
        Dim nama As String = txtNama.Text
        Dim status As String = cmbStatus.SelectedItem.ToString()
        Dim dokumen As String = txtDokumen.Text

        Dim data As String = tanggal & "," & nim & "," & nama & "," & status & "," & dokumen

        ' simpan file
        Dim writer As StreamWriter = New StreamWriter(filePath, True)
        writer.WriteLine(data)
        writer.Close()

        ' untuk fetch ke tabel
        dgvAbsensi.Rows.Add(tanggal, nim, nama, status, dokumen)

        MessageBox.Show("Absensi berhasil disimpan")

        ' reset input
        txtNIM.Clear()
        txtNama.Clear()
        cmbStatus.SelectedIndex = -1
        txtDokumen.Clear()
    End Sub

    ' PROCEDURE untuk membaca data absensi
    Sub BacaAbsensi()
        Dim filePath As String = "DB_Absensi.txt"

        If File.Exists(filePath) = False Then
            MessageBox.Show("File absensi belum ditemukan")
            Exit Sub
        End If

        dgvAbsensi.Rows.Clear()

        Dim reader As StreamReader = New StreamReader(filePath)

        While reader.Peek() <> -1
            Dim baris As String = reader.ReadLine()

            If baris.Trim() = "" Then Continue While

            Dim data() As String = baris.Split(",")

            If data.Length = 5 Then
                dgvAbsensi.Rows.Add(data(0), data(1), data(2), data(3), data(4))
            End If
        End While

        reader.Close()
    End Sub

    Sub LoadAbsensiKeTabel()
        Dim filePath As String = "DB_Absensi.txt"

        If File.Exists(filePath) = False Then Exit Sub

        dgvAbsensi.Rows.Clear()

        Dim reader As StreamReader = New StreamReader(filePath)

        While reader.Peek() <> -1
            Dim baris As String = reader.ReadLine()
            If baris.Trim() = "" Then Continue While

            Dim data() As String = baris.Split(",")

            If data.Length = 5 Then
                dgvAbsensi.Rows.Add(
                data(0), data(1), data(2), data(3), data(4)
            )
            End If
        End While

        reader.Close()
    End Sub

    ' button simpan
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtNIM.Text = "" Or txtNama.Text = "" Then
            MessageBox.Show("Data belum lengkap!")
        Else
            SimpanAbsensi()
            txtNIM.Clear()
            txtNama.Clear()
            cmbStatus.SelectedIndex = -1
        End If
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbStatus.SelectedIndexChanged
        If cmbStatus.SelectedIndex = -1 Or cmbStatus.SelectedItem Is Nothing Then
            btnUpload.Visible = False
            txtDokumen.Visible = False
            Exit Sub
        End If

        If cmbStatus.SelectedItem.ToString() = "Izin" Then
            btnUpload.Visible = True
            txtDokumen.Visible = True
        Else
            btnUpload.Visible = False
            txtDokumen.Visible = False
            txtDokumen.Clear()
        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbStatus.Items.Clear()
        cmbStatus.Items.Add("Hadir")
        cmbStatus.Items.Add("Izin")
        cmbStatus.Items.Add("Alpha")
        cmbStatus.SelectedIndex = -1

        dgvAbsensi.ColumnCount = 5
        dgvAbsensi.Columns(0).Name = "Tanggal"
        dgvAbsensi.Columns(1).Name = "NIM / NIP"
        dgvAbsensi.Columns(2).Name = "Nama"
        dgvAbsensi.Columns(3).Name = "Status"
        dgvAbsensi.Columns(4).Name = "Keterangan"

        btnUpload.Visible = False
        txtDokumen.Visible = False

        LoadAbsensiKeTabel()
    End Sub

    Private Sub lstAbsensi_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub dtTanggal_ValueChanged(sender As Object, e As EventArgs) Handles dtTanggal.ValueChanged

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Dim ofd As New OpenFileDialog()

        ofd.Filter = "Dokumen (*.pdf;*.jpg;*.png)|*.pdf;*.jpg;*.png"
        ofd.Title = "Pilih Dokumen Pendukung"

        If ofd.ShowDialog() = DialogResult.OK Then

            ' untuk simpan di folder Documents
            Dim folderTujuan As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "AbsensiDokumen"
        )

            ' init folder jika belum ada
            If Directory.Exists(folderTujuan) = False Then
                Directory.CreateDirectory(folderTujuan)
            End If

            ' otomatis ganti nama file
            Dim namaFile As String =
            DateTime.Now.ToString("yyyyMMddHHmmss") & "_" &
            Path.GetFileName(ofd.FileName)

            Dim tujuan As String = Path.Combine(folderTujuan, namaFile)

            Try
                File.Copy(ofd.FileName, tujuan, True)
                txtDokumen.Text = namaFile
                MessageBox.Show("Dokumen berhasil diupload")

            Catch ex As IOException
                MessageBox.Show(
                "Upload gagal. File diblokir oleh sistem keamanan Windows.",
                "Upload Gagal",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Catch ex As Exception
                MessageBox.Show(
                "Terjadi kesalahan saat upload dokumen.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
            End Try

        End If

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub dgvAbsensi_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvAbsensi.CellFormatting

        If e.ColumnIndex = 4 AndAlso e.Value IsNot Nothing Then

            If e.Value.ToString() <> "" Then
                e.CellStyle.ForeColor = Color.Blue
                e.CellStyle.Font = New Font(dgvAbsensi.Font, FontStyle.Underline)
            Else
                e.CellStyle.ForeColor = Color.Black
                e.CellStyle.Font = dgvAbsensi.Font
            End If

        End If
    End Sub

    Private Sub dgvAbsensi_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAbsensi.CellDoubleClick

        If e.RowIndex < 0 Or e.ColumnIndex <> 4 Then Exit Sub

        Dim nilaiKeterangan = dgvAbsensi.Rows(e.RowIndex).Cells(4).Value

        If nilaiKeterangan Is Nothing Or nilaiKeterangan.ToString() = "" Then
            Exit Sub
        End If

        Dim namaFile As String = nilaiKeterangan.ToString()

        Dim folderDokumen As String = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "AbsensiDokumen"
    )

        Dim pathFile As String = Path.Combine(folderDokumen, namaFile)

        If File.Exists(pathFile) Then
            'Process.Start(pathFile)
            'agar bisa langsung di buka
            Dim psi As New ProcessStartInfo()
            psi.FileName = pathFile
            psi.UseShellExecute = True

            Process.Start(psi)
        Else
            MessageBox.Show("File dokumen tidak ditemukan.")
        End If
    End Sub


    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub
End Class
