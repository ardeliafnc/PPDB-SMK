Imports MySql.Data.MySqlClient

Public Class Form2
    Dim Conn As MySqlConnection
    Dim Cmd As MySqlCommand
    Dim sudahAdaData As Boolean = False

    ' ==== KONEKSI DATABASE ====
    Sub Koneksi()
        Dim str As String = "server=localhost;user id=root;password=;database=pendaftaran"
        Conn = New MySqlConnection(str)
        Conn.Open()
    End Sub

    ' ==== LOAD FORM ====
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Koneksi()

            ' tampilkan nama akun di label
            Dim queryNama As String = "SELECT nama FROM tbl_akun WHERE id_akun=@id"
            Cmd = New MySqlCommand(queryNama, Conn)
            Cmd.Parameters.AddWithValue("@id", GlobalVar.idAkunLogin)
            Dim result As Object = Cmd.ExecuteScalar()
            If result IsNot Nothing Then
                Label2.Text = "Akun: " & result.ToString()
            Else
                Label2.Text = "Akun: (Tidak ditemukan)"
            End If

            ' cek apakah user sudah memilih peminatan
            Dim checkQuery As String = "SELECT nama_peminatan FROM tbl_peminatan WHERE id_akun=@id"
            Cmd = New MySqlCommand(checkQuery, Conn)
            Cmd.Parameters.AddWithValue("@id", GlobalVar.idAkunLogin)
            Dim peminatan As Object = Cmd.ExecuteScalar()

            If peminatan IsNot Nothing Then
                sudahAdaData = True
                ' tampilkan radio button sesuai data di database
                Select Case peminatan.ToString()
                    Case "Rekayasa Perangkat Lunak"
                        RadioButtonRPL.Checked = True
                    Case "Teknik Komputer dan Jaringan"
                        RadioButtonTKJ.Checked = True
                    Case "Teknik Elektronika"
                        RadioButtonTE.Checked = True
                    Case "Teknik Sepeda Motor"
                        RadioButtonTSM.Checked = True
                    Case "Teknik Kendaraan Ringan"
                        RadioButtonTKR.Checked = True
                    Case "Teknik Permesinan"
                        RadioButtonTPM.Checked = True
                End Select

                ' === NONAKTIFKAN SEMUA RADIO DAN TOMBOL SIMPAN ===
                EnableSemua(False)
                ButtonSimpan.Enabled = False
            Else
                ' === AKTIFKAN RADIO DAN TOMBOL SIMPAN JIKA BELUM ADA DATA ===
                EnableSemua(True)
                ButtonSimpan.Enabled = True
            End If

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data: " & ex.Message)
        Finally
            Conn.Close()
        End Try
    End Sub

    ' ==== TOMBOL SIMPAN ====
    Private Sub ButtonSimpan_Click(sender As Object, e As EventArgs) Handles ButtonSimpan.Click
        If sudahAdaData Then Exit Sub

        Dim namaPeminatan As String = ""
        Dim kategori As String = ""

        If RadioButtonRPL.Checked Then
            namaPeminatan = "Rekayasa Perangkat Lunak"
            kategori = "Teknik dan Teknologi"
        ElseIf RadioButtonTKJ.Checked Then
            namaPeminatan = "Teknik Komputer dan Jaringan"
            kategori = "Teknik dan Teknologi"
        ElseIf RadioButtonTE.Checked Then
            namaPeminatan = "Teknik Elektronika"
            kategori = "Teknik dan Teknologi"
        ElseIf RadioButtonTSM.Checked Then
            namaPeminatan = "Teknik Sepeda Motor"
            kategori = "Teknik Mesin dan Otomotif"
        ElseIf RadioButtonTKR.Checked Then
            namaPeminatan = "Teknik Kendaraan Ringan"
            kategori = "Teknik Mesin dan Otomotif"
        ElseIf RadioButtonTPM.Checked Then
            namaPeminatan = "Teknik Permesinan"
            kategori = "Teknik Mesin dan Otomotif"
        End If

        If namaPeminatan = "" Then
            MessageBox.Show("Silakan pilih salah satu jurusan/peminatan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Koneksi()
            ' Pastikan akun belum pernah memilih sebelumnya
            Dim checkQuery As String = "SELECT COUNT(*) FROM tbl_peminatan WHERE id_akun=@id"
            Cmd = New MySqlCommand(checkQuery, Conn)
            Cmd.Parameters.AddWithValue("@id", GlobalVar.idAkunLogin)
            Dim count As Integer = Convert.ToInt32(Cmd.ExecuteScalar())

            If count > 0 Then
                MessageBox.Show("Anda sudah memilih peminatan sebelumnya!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            ' Simpan data peminatan
            Dim query As String = "INSERT INTO tbl_peminatan (id_akun, kategori, nama_peminatan) VALUES (@id_akun, @kategori, @nama)"
            Cmd = New MySqlCommand(query, Conn)
            Cmd.Parameters.AddWithValue("@id_akun", GlobalVar.idAkunLogin)
            Cmd.Parameters.AddWithValue("@kategori", kategori)
            Cmd.Parameters.AddWithValue("@nama", namaPeminatan)
            Cmd.ExecuteNonQuery()

            MessageBox.Show("Data peminatan berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' lanjut ke form4
            Form4.Show()
            Me.Hide()

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message)
        Finally
            Conn.Close()
        End Try
    End Sub

    ' ==== TOMBOL HAPUS ====
    Private Sub ButtonHapus_Click(sender As Object, e As EventArgs) Handles ButtonHapus.Click
        ' Uncheck semua radio button
        RadioButtonRPL.Checked = False
        RadioButtonTKJ.Checked = False
        RadioButtonTE.Checked = False
        RadioButtonTSM.Checked = False
        RadioButtonTKR.Checked = False
        RadioButtonTPM.Checked = False
        EnableSemua(True)
    End Sub

    ' ==== NAVIGASI ====
    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Form3.Show()
        Me.Hide()
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim result As DialogResult = MessageBox.Show("Apakah Anda yakin ingin logout?",
                                           "Konfirmasi Logout",
                                           MessageBoxButtons.YesNo,
                                           MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Form1.Show()
            Me.Close()
        End If
    End Sub

    ' ==== FUNGSI PENDUKUNG ====
    Private Sub EnableSemua(enable As Boolean)
        RadioButtonRPL.Enabled = enable
        RadioButtonTKJ.Enabled = enable
        RadioButtonTE.Enabled = enable
        RadioButtonTSM.Enabled = enable
        RadioButtonTKR.Enabled = enable
        RadioButtonTPM.Enabled = enable
    End Sub

    ' ==== KELOMPOK TEKNIK ====
    Private Sub RadioButtonRPL_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonRPL.CheckedChanged, RadioButtonTKJ.CheckedChanged, RadioButtonTE.CheckedChanged
        If CType(sender, RadioButton).Checked Then
            EnableTeknikMesin(False)
        ElseIf Not (RadioButtonRPL.Checked Or RadioButtonTKJ.Checked Or RadioButtonTE.Checked) Then
            EnableTeknikMesin(True)
        End If
    End Sub

    Private Sub RadioButtonTSM_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonTSM.CheckedChanged, RadioButtonTKR.CheckedChanged, RadioButtonTPM.CheckedChanged
        If CType(sender, RadioButton).Checked Then
            EnableTeknikDanTeknologi(False)
        ElseIf Not (RadioButtonTSM.Checked Or RadioButtonTKR.Checked Or RadioButtonTPM.Checked) Then
            EnableTeknikDanTeknologi(True)
        End If
    End Sub

    Private Sub EnableTeknikDanTeknologi(enable As Boolean)
        RadioButtonRPL.Enabled = enable
        RadioButtonTKJ.Enabled = enable
        RadioButtonTE.Enabled = enable
    End Sub

    Private Sub EnableTeknikMesin(enable As Boolean)
        RadioButtonTSM.Enabled = enable
        RadioButtonTKR.Enabled = enable
        RadioButtonTPM.Enabled = enable
    End Sub
End Class
