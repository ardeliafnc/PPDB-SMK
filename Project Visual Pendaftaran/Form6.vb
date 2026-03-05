Imports MySql.Data.MySqlClient
Imports System.IO

Public Class Form6
    Dim conn As MySqlConnection
    Dim cmd As MySqlCommand
    Dim query As String
    Dim jalurAktif As String = ""

    ' Variable Penentu Nasib User (Telat atau Tidak)
    Dim isDeadlinePassed As Boolean = False

    Sub Koneksi()
        Dim str As String = "server=localhost;user id=root;password=;database=pendaftaran"
        conn = New MySqlConnection(str)
        If conn.State = ConnectionState.Closed Then conn.Open()
    End Sub

    ' ==========================================
    ' 1. FUNGSI CEK DEADLINE & TAMPILKAN KE LABEL
    ' ==========================================
    Private Sub CekDeadline()
        Try
            Call Koneksi()
            Dim q As String = "SELECT nilai_waktu FROM tbl_pengaturan WHERE nama_pengaturan = 'deadline_upload'"
            cmd = New MySqlCommand(q, conn)
            Dim hasil As Object = cmd.ExecuteScalar()

            If hasil IsNot Nothing Then
                Dim batasWaktu As DateTime = Convert.ToDateTime(hasil)

                ' [BARU] Tampilkan Tanggal ke Label
                LabelDeadline.Text = "Batas Akhir Upload: " & batasWaktu.ToString("dd MMMM yyyy, Pukul HH:mm")

                ' Bandingkan Waktu
                If DateTime.Now > batasWaktu Then
                    isDeadlinePassed = True
                    LabelDeadline.ForeColor = Color.Red ' Merah tanda bahaya
                    LabelDeadline.Text &= " (BERAKHIR)"

                    MessageBox.Show("Masa pengumpulan berkas telah BERAKHIR.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    isDeadlinePassed = False
                    LabelDeadline.ForeColor = Color.Black ' Hitam normal
                End If
            Else
                LabelDeadline.Text = "Batas Waktu: Belum Ditentukan"
            End If
        Catch ex As Exception
            isDeadlinePassed = False
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' .... (Fungsi GetStatusJalur SAMA SEPERTI SEBELUMNYA) ....
    Private Function GetStatusJalur() As String
        Try
            Call Koneksi()
            If GlobalVar.idAkunLogin = 0 Then Return Nothing
            Dim sqlDocs As String = "SELECT d.jalur_pendaftaran FROM tbl_dokumen d INNER JOIN tbl_daftar p ON d.id_daftar = p.id_daftar WHERE p.id_akun = @idAkun LIMIT 1"
            Dim cmd As New MySqlCommand(sqlDocs, conn)
            cmd.Parameters.AddWithValue("@idAkun", GlobalVar.idAkunLogin)
            Dim resultDocs As Object = cmd.ExecuteScalar()
            If resultDocs IsNot Nothing Then Return resultDocs.ToString()
            Dim sqlDaftar As String = "SELECT id_daftar FROM tbl_daftar WHERE id_akun=@idAkun LIMIT 1"
            cmd = New MySqlCommand(sqlDaftar, conn)
            cmd.Parameters.AddWithValue("@idAkun", GlobalVar.idAkunLogin)
            Dim resultDaftar As Object = cmd.ExecuteScalar()
            If resultDaftar IsNot Nothing Then Return "BEBAS" Else Return Nothing
        Catch ex As Exception
            Return Nothing
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Function

    ' ==========================================
    ' 2. SAAT FORM DIBUKA
    ' ==========================================
    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Cek Waktu Dulu!
        CekDeadline()

        DataGridView1.AllowUserToAddRows = False
        DataGridView1.Columns.Clear()
        DataGridView1.Columns.Add("Dokumen", "Nama Dokumen")
        DataGridView1.Columns.Add("Status", "Status Verifikasi")

        Dim btnUpload As New DataGridViewButtonColumn()
        btnUpload.HeaderText = "Aksi"
        btnUpload.Name = "Upload"
        btnUpload.Text = "Upload"
        btnUpload.UseColumnTextForButtonValue = True
        DataGridView1.Columns.Add(btnUpload)

        Dim btnHapus As New DataGridViewButtonColumn()
        btnHapus.HeaderText = "Aksi"
        btnHapus.Name = "Hapus"
        btnHapus.Text = "Hapus"
        btnHapus.UseColumnTextForButtonValue = True
        DataGridView1.Columns.Add(btnHapus)

        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        Dim statusSaatIni As String = GetStatusJalur()
        If statusSaatIni IsNot Nothing AndAlso statusSaatIni <> "BEBAS" Then
            jalurAktif = statusSaatIni
            LoadDokumen(jalurAktif)
        End If
    End Sub

    ' ... (Tombol Pilih Jalur) ...
    Private Sub ButtonPrestasi_Click(sender As Object, e As EventArgs) Handles ButtonPrestasi.Click
        BukaJalur("Prestasi")
    End Sub
    Private Sub ButtonTes_Click(sender As Object, e As EventArgs) Handles ButtonTes.Click
        BukaJalur("Tes")
    End Sub
    Private Sub ButtonNonTes_Click(sender As Object, e As EventArgs) Handles ButtonNonTes.Click
        BukaJalur("Non Tes")
    End Sub
    Private Sub BukaJalur(jalurYangDiklik As String)
        Dim statusDatabase As String = GetStatusJalur()
        If statusDatabase Is Nothing Then
            MessageBox.Show("Data pendaftaran tidak ditemukan.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If statusDatabase <> "BEBAS" AndAlso statusDatabase <> jalurYangDiklik Then
            MessageBox.Show("Jalur terkunci di: " & statusDatabase, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        jalurAktif = jalurYangDiklik
        LoadDokumen(jalurAktif)
    End Sub

    ' ==========================================
    ' 3. LOAD DOKUMEN (Matikan Tombol jika Deadline Lewat)
    ' ==========================================
    Private Sub LoadDokumen(jalur As String)
        DataGridView1.Rows.Clear()
        DataGridView1.Rows.Add("KK", "Belum Upload")
        DataGridView1.Rows.Add("SKL", "Belum Upload")
        DataGridView1.Rows.Add("AKTE", "Belum Upload")
        If jalur = "Prestasi" Then DataGridView1.Rows.Add("RAPORT", "Belum Upload")
        If jalur = "Non Tes" Then
            DataGridView1.Rows.Add("RAPORT", "Belum Upload")
            DataGridView1.Rows.Add("SERTIFIKAT", "Belum Upload")
        End If

        Try
            Call Koneksi()
            Dim getIdCmd As New MySqlCommand("SELECT id_daftar FROM tbl_daftar WHERE id_akun=@idAkun LIMIT 1", conn)
            getIdCmd.Parameters.AddWithValue("@idAkun", GlobalVar.idAkunLogin)
            Dim idDaftar As Object = getIdCmd.ExecuteScalar()

            If idDaftar IsNot Nothing Then
                Dim sql As String = "SELECT nama_dokumen, status FROM tbl_dokumen WHERE id_daftar=@idDaftar"
                Dim cmdGet As New MySqlCommand(sql, conn)
                cmdGet.Parameters.AddWithValue("@idDaftar", idDaftar)
                Dim rd As MySqlDataReader = cmdGet.ExecuteReader()

                While rd.Read()
                    Dim namaDok As String = rd("nama_dokumen").ToString()
                    Dim statusDok As String = rd("status").ToString()

                    For Each row As DataGridViewRow In DataGridView1.Rows
                        If row.Cells("Dokumen").Value.ToString() = namaDok Then
                            row.Cells("Status").Value = statusDok

                            ' --- LOGIKA DEADLINE & VALIDASI ---
                            If isDeadlinePassed Then
                                ' Jika Telat: MATIKAN SEMUA
                                row.Cells("Upload").Value = "Tutup"
                                row.Cells("Hapus").Value = "-"
                                row.Cells("Status").Style.BackColor = Color.LightGray
                            Else
                                ' Logika Normal
                                If statusDok = "Dokumen Valid" Then
                                    row.Cells("Status").Style.BackColor = Color.LightGreen
                                    row.Cells("Upload").Value = "Selesai"
                                    row.Cells("Hapus").Value = "-"
                                ElseIf statusDok = "Dokumen Salah" Then
                                    row.Cells("Status").Style.BackColor = Color.Salmon
                                ElseIf statusDok = "Sedang Diverifikasi" Then
                                    row.Cells("Status").Style.BackColor = Color.LightYellow
                                End If
                            End If
                        End If
                    Next
                End While
                rd.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal load list: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' ==========================================
    ' 4. KLIK TOMBOL (Blokir Aksi jika Telat)
    ' ==========================================
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex < 0 Then Exit Sub

        ' CEK DEADLINE
        If isDeadlinePassed Then
            MessageBox.Show("Maaf, batas waktu pengumpulan dokumen sudah habis!", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Exit Sub
        End If

        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name
        Dim namaDok As String = DataGridView1.Rows(e.RowIndex).Cells("Dokumen").Value.ToString()
        Dim statusSaatIni As String = DataGridView1.Rows(e.RowIndex).Cells("Status").Value.ToString()

        If statusSaatIni = "Dokumen Valid" Then
            MessageBox.Show("Dokumen sudah valid.", "Info")
            Exit Sub
        End If

        ' --- UPLOAD ---
        If colName = "Upload" Then
            If jalurAktif = "" Then
                MessageBox.Show("Pilih jalur dulu!", "Info")
                Exit Sub
            End If

            If statusSaatIni = "Sedang Diverifikasi" Then
                If MessageBox.Show("Dokumen sedang diverifikasi. Timpa?", "Konfirmasi", MessageBoxButtons.YesNo) = DialogResult.No Then Exit Sub
            End If

            Dim ofd As New OpenFileDialog()
            ofd.Filter = "PDF Files|*.pdf"
            If ofd.ShowDialog() = DialogResult.OK Then
                ProsesUpload(namaDok, ofd.FileName, e.RowIndex)
            End If

            ' --- HAPUS ---
        ElseIf colName = "Hapus" Then
            ProsesHapus(namaDok, e.RowIndex)
        End If
    End Sub

    ' ... (Proses Upload & Hapus TIDAK BERUBAH) ...
    Private Sub ProsesUpload(namaDok As String, filePath As String, rowIndex As Integer)
        Try
            Call Koneksi()
            Dim getIdCmd As New MySqlCommand("SELECT id_daftar FROM tbl_daftar WHERE id_akun=@idAkun LIMIT 1", conn)
            getIdCmd.Parameters.AddWithValue("@idAkun", GlobalVar.idAkunLogin)
            Dim idDaftar As Object = getIdCmd.ExecuteScalar()

            If idDaftar Is Nothing Then
                MessageBox.Show("Formulir belum diisi.")
                Exit Sub
            End If

            Dim cekCmd As New MySqlCommand("SELECT COUNT(*) FROM tbl_dokumen WHERE id_daftar=@idDaftar AND nama_dokumen=@nama", conn)
            cekCmd.Parameters.AddWithValue("@idDaftar", idDaftar)
            cekCmd.Parameters.AddWithValue("@nama", namaDok)
            Dim adaData As Integer = Convert.ToInt32(cekCmd.ExecuteScalar())

            If adaData > 0 Then
                query = "UPDATE tbl_dokumen SET status='Sedang Diverifikasi', file_pdf=@file, jalur_pendaftaran=@jalur WHERE id_daftar=@idDaftar AND nama_dokumen=@nama"
            Else
                query = "INSERT INTO tbl_dokumen (id_daftar, nama_dokumen, status, jalur_pendaftaran, file_pdf) VALUES (@idDaftar, @nama, 'Sedang Diverifikasi', @jalur, @file)"
            End If

            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@idDaftar", idDaftar)
            cmd.Parameters.AddWithValue("@nama", namaDok)
            cmd.Parameters.AddWithValue("@jalur", jalurAktif)
            cmd.Parameters.AddWithValue("@file", filePath)
            cmd.ExecuteNonQuery()

            DataGridView1.Rows(rowIndex).Cells("Status").Value = "Sedang Diverifikasi"
            DataGridView1.Rows(rowIndex).Cells("Status").Style.BackColor = Color.LightYellow
            MessageBox.Show("Upload Berhasil.", "Sukses")

        Catch ex As Exception
            MessageBox.Show("Gagal Upload: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub ProsesHapus(namaDok As String, rowIndex As Integer)
        Try
            Call Koneksi()
            query = "DELETE FROM tbl_dokumen WHERE nama_dokumen=@nama AND id_daftar IN (SELECT id_daftar FROM tbl_daftar WHERE id_akun=@idAkun)"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@nama", namaDok)
            cmd.Parameters.AddWithValue("@idAkun", GlobalVar.idAkunLogin)
            Dim hasil As Integer = cmd.ExecuteNonQuery()

            If hasil > 0 Then
                DataGridView1.Rows(rowIndex).Cells("Status").Value = "Belum Upload"
                DataGridView1.Rows(rowIndex).Cells("Status").Style.BackColor = Color.White
                MessageBox.Show("Dokumen dihapus.", "Info")
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal Hapus: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Form1.Show()
        Me.Close()
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form3.Show()
        Me.Hide()
    End Sub
End Class