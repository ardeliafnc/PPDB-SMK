Imports MySql.Data.MySqlClient
Imports System.IO

Public Class Form11
    Dim conn As MySqlConnection
    Dim cmd As MySqlCommand
    Dim dr As MySqlDataReader

    ' Variable status filter
    Dim filterMode As Boolean = False

    ' ==== 1. KONEKSI ====
    Sub Koneksi()
        Dim str As String = "server=localhost;user id=root;password=;database=pendaftaran"
        conn = New MySqlConnection(str)
        If conn.State = ConnectionState.Closed Then conn.Open()
    End Sub

    ' ==========================================
    ' [BARU] FITUR DEADLINE (LOAD & SIMPAN)
    ' ==========================================

    ' 1. Load Tanggal dari Database ke DateTimePicker
    Sub LoadDeadline()
        Try
            Call Koneksi()
            Dim q As String = "SELECT nilai_waktu FROM tbl_pengaturan WHERE nama_pengaturan = 'deadline_upload'"
            cmd = New MySqlCommand(q, conn)
            Dim hasil As Object = cmd.ExecuteScalar()

            If hasil IsNot Nothing Then
                DtpDeadline.Value = Convert.ToDateTime(hasil)
            End If
        Catch ex As Exception
            ' Silent error
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' 2. Simpan Tanggal Baru ke Database
    Private Sub BtnSimpanDeadline_Click(sender As Object, e As EventArgs) Handles BtnSimpanDeadline.Click
        Try
            Call Koneksi()
            ' Format tanggal untuk MySQL
            Dim tglStr As String = DtpDeadline.Value.ToString("yyyy-MM-dd HH:mm:ss")

            Dim q As String = "UPDATE tbl_pengaturan SET nilai_waktu = @tgl WHERE nama_pengaturan = 'deadline_upload'"
            cmd = New MySqlCommand(q, conn)
            cmd.Parameters.AddWithValue("@tgl", tglStr)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Batas waktu pengumpulan berhasil diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal simpan: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' ==== 2. FUNGSI HITUNG TOTAL PENDING ====
    Sub HitungPending()
        Try
            Call Koneksi()
            Dim q As String = "SELECT COUNT(*) FROM tbl_dokumen WHERE status = 'Sedang Diverifikasi'"
            cmd = New MySqlCommand(q, conn)
            Dim total As Integer = Convert.ToInt32(cmd.ExecuteScalar())

            ' Pastikan Label4 ada di desain
            Label4.Text = "Menunggu Verifikasi: " & total & " Dokumen"

            If total > 0 Then
                Label4.ForeColor = Color.Red
            Else
                Label4.ForeColor = Color.Green
            End If
        Catch ex As Exception
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' ==== 3. TAMPILKAN DOKUMEN ====
    Sub TampilDokumen(Optional keyword As String = "")
        Try
            Call Koneksi()

            DataGridView1.Rows.Clear()
            DataGridView1.Columns.Clear()
            DataGridView1.AllowUserToAddRows = False

            ' --- Setting Kolom ---
            DataGridView1.Columns.Add("id_dok", "ID")
            DataGridView1.Columns("id_dok").Visible = False

            DataGridView1.Columns.Add("nama", "Nama Siswa")
            DataGridView1.Columns.Add("dokumen", "Jenis Dokumen")
            DataGridView1.Columns.Add("status", "Status")

            DataGridView1.Columns.Add("path", "Path")
            DataGridView1.Columns("path").Visible = False

            ' Tombol Tabel
            Dim btnOpen As New DataGridViewButtonColumn()
            btnOpen.HeaderText = "File"
            btnOpen.Text = "Buka PDF"
            btnOpen.Name = "btnOpen"
            btnOpen.UseColumnTextForButtonValue = True
            btnOpen.FlatStyle = FlatStyle.Standard
            DataGridView1.Columns.Add(btnOpen)

            Dim btnValid As New DataGridViewButtonColumn()
            btnValid.HeaderText = "Aksi 1"
            btnValid.Text = "Valid"
            btnValid.Name = "btnValid"
            btnValid.UseColumnTextForButtonValue = True
            btnValid.FlatStyle = FlatStyle.Standard
            DataGridView1.Columns.Add(btnValid)

            Dim btnRevisi As New DataGridViewButtonColumn()
            btnRevisi.HeaderText = "Aksi 2"
            btnRevisi.Text = "Revisi"
            btnRevisi.Name = "btnRevisi"
            btnRevisi.UseColumnTextForButtonValue = True
            btnRevisi.FlatStyle = FlatStyle.Standard
            DataGridView1.Columns.Add(btnRevisi)

            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            ' --- Query Builder ---
            Dim query As String = "SELECT d.id_dokumen, a.nama, d.nama_dokumen, d.status, d.file_pdf " &
                                  "FROM tbl_dokumen d " &
                                  "JOIN tbl_daftar p ON d.id_daftar = p.id_daftar " &
                                  "JOIN tbl_akun a ON p.id_akun = a.id_akun"

            Dim syarat As New List(Of String)

            If keyword <> "" Then
                syarat.Add("(a.nama LIKE @keyword OR d.nama_dokumen LIKE @keyword)")
            End If

            If filterMode = True Then
                syarat.Add("d.status = 'Sedang Diverifikasi'")
            End If

            If syarat.Count > 0 Then query &= " WHERE " & String.Join(" AND ", syarat)

            query &= " ORDER BY d.id_dokumen DESC"

            cmd = New MySqlCommand(query, conn)
            If keyword <> "" Then cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")

            dr = cmd.ExecuteReader()

            While dr.Read()
                Dim idDoc As String = dr("id_dokumen").ToString()
                Dim namaSiswa As String = dr("nama").ToString()
                Dim namaDoc As String = dr("nama_dokumen").ToString()
                Dim stat As String = If(IsDBNull(dr("status")), "Belum Dicek", dr("status").ToString())
                Dim pathFile As String = If(IsDBNull(dr("file_pdf")), "", dr("file_pdf").ToString())

                DataGridView1.Rows.Add(idDoc, namaSiswa, namaDoc, stat, pathFile)
            End While
            dr.Close()

            DataGridView1.ClearSelection()
            HitungPending()

        Catch ex As Exception
            MessageBox.Show("Gagal memuat dokumen: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' ==== 4. PEWARNAAN BARIS ====
    Private Sub DataGridView1_RowPrePaint(sender As Object, e As DataGridViewRowPrePaintEventArgs) Handles DataGridView1.RowPrePaint
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            Dim status As String = ""
            If row.Cells("status").Value IsNot Nothing Then
                status = row.Cells("status").Value.ToString().Trim().ToLower()
            End If

            Dim warna As Color = Color.White

            If status.Contains("valid") Then
                warna = Color.LightGreen
            ElseIf status.Contains("salah") Or status.Contains("revisi") Then
                warna = Color.Salmon
            ElseIf status.Contains("sedang") Or status.Contains("verifikasi") Then
                warna = Color.LightYellow
            End If

            row.DefaultCellStyle.BackColor = warna
            row.DefaultCellStyle.SelectionBackColor = warna
            row.DefaultCellStyle.SelectionForeColor = Color.Black
        End If
    End Sub

    ' ==== 5. EVENT FORM LOAD ====
    Private Sub Form11_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ButtonFilter.BackColor = Color.Red
        ButtonFilter.ForeColor = Color.White

        ' Load Data Awal
        TampilDokumen()
        HitungPending()
        LoadDeadline() ' [BARU] Ambil tanggal deadline dari database
    End Sub

    Private Sub ButtonFilter_Click(sender As Object, e As EventArgs) Handles ButtonFilter.Click
        If filterMode = False Then
            filterMode = True
            ButtonFilter.Text = "Tampilkan Semua"
            ButtonFilter.BackColor = Color.Orange
            ButtonFilter.ForeColor = Color.White
        Else
            filterMode = False
            ButtonFilter.Text = "Cek Belum Verifikasi"
            ButtonFilter.BackColor = Color.Red
            ButtonFilter.ForeColor = Color.White
        End If
        TampilDokumen(TextBoxSearch.Text)
    End Sub

    Private Sub TextBoxSearch_TextChanged(sender As Object, e As EventArgs) Handles TextBoxSearch.TextChanged
        TampilDokumen(TextBoxSearch.Text)
    End Sub

    ' ==== 6. LOGIKA KLIK ====
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex < 0 OrElse e.RowIndex >= DataGridView1.Rows.Count Then Exit Sub

        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name
        Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

        Dim idDokumen As String = If(row.Cells("id_dok").Value Is Nothing, "", row.Cells("id_dok").Value.ToString())
        Dim namaSiswa As String = If(row.Cells("nama").Value Is Nothing, "", row.Cells("nama").Value.ToString())
        Dim jenisDok As String = If(row.Cells("dokumen").Value Is Nothing, "", row.Cells("dokumen").Value.ToString())

        ' BUKA PDF
        If colName = "btnOpen" Then
            Dim pathFile As String = If(row.Cells("path").Value Is Nothing, "", row.Cells("path").Value.ToString())
            If File.Exists(pathFile) Then
                Process.Start(New ProcessStartInfo(pathFile) With {.UseShellExecute = True})
            Else
                MessageBox.Show("File tidak ditemukan!", "Error")
            End If

            ' VALID
        ElseIf colName = "btnValid" Then
            If MessageBox.Show("Validasi dokumen milik " & namaSiswa & "?", "Konfirmasi", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                UpdateStatus(idDokumen, "Dokumen Valid")
            End If

            ' REVISI
        ElseIf colName = "btnRevisi" Then
            If MessageBox.Show("Minta Revisi?", "Konfirmasi", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                UpdateStatus(idDokumen, "Dokumen Salah")
            End If
        End If
    End Sub

    ' ==== 7. UPDATE STATUS ====
    Sub UpdateStatus(id As String, statusBaru As String)
        Try
            Call Koneksi()
            Dim q As String = "UPDATE tbl_dokumen SET status = @stat WHERE id_dokumen = @id"
            cmd = New MySqlCommand(q, conn)
            cmd.Parameters.AddWithValue("@stat", statusBaru)
            cmd.Parameters.AddWithValue("@id", id)
            cmd.ExecuteNonQuery()

            TampilDokumen(TextBoxSearch.Text)
            HitungPending()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' Navigasi
    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        If MessageBox.Show("Yakin logout?", "Logout", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Form1.Show()
            Me.Close()
        End If
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form9.Show()
        Me.Hide()
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form12.Show()
        Me.Hide()
    End Sub
End Class