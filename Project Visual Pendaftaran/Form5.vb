Imports MySql.Data.MySqlClient

Public Class Form5
    Dim Conn As MySqlConnection
    Dim Cmd As MySqlCommand

    ' ==== KONEKSI KE DATABASE ====
    Sub Koneksi()
        Dim str As String = "server=localhost;user id=root;password=;database=pendaftaran"
        Conn = New MySqlConnection(str)
        If Conn.State = ConnectionState.Closed Then Conn.Open()
    End Sub

    ' ==== TAMPILKAN DATA ORANG TUA DARI DATABASE ====
    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Koneksi()

            Dim idDaftar As Integer = GlobalVar.idDaftarGlobal

            ' ==== jika globalvar kosong, ambil id terakhir dari database ====
            If idDaftar = 0 Then
                Dim getLastIdCmd As New MySqlCommand("SELECT id_daftar FROM tbl_daftar ORDER BY id_daftar DESC LIMIT 1", Conn)
                Dim lastIdObj As Object = getLastIdCmd.ExecuteScalar()
                If lastIdObj IsNot Nothing Then
                    idDaftar = Convert.ToInt32(lastIdObj)
                End If
            End If

            If idDaftar = 0 Then
                MessageBox.Show("Data pendaftaran tidak ditemukan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            ' Ambil data orang tua dari database berdasarkan id_daftar
            Dim query As String = "SELECT * FROM tbl_orangtua WHERE id_daftar = @id_daftar"
            Cmd = New MySqlCommand(query, Conn)
            Cmd.Parameters.AddWithValue("@id_daftar", idDaftar)

            Dim rd As MySqlDataReader = Cmd.ExecuteReader()
            If rd.Read() Then
                txtNamaAyah.Text = rd("nama_ayah").ToString()
                txtPekerjaanAyah.Text = rd("pekerjaan_ayah").ToString()
                txtNamaIbu.Text = rd("nama_ibu").ToString()
                txtPekerjaanIbu.Text = rd("pekerjaan_ibu").ToString()
                txtAlamatOrtu.Text = rd("alamat_orangtua").ToString()
                txtNoTelpOrtu.Text = rd("no_telp_orangtua").ToString()
                txtNamaWali.Text = rd("nama_wali").ToString()
                txtAlamatWali.Text = rd("alamat_wali").ToString()
                txtNoTelpWali.Text = rd("no_telp_wali").ToString()

                ' Kalau data sudah ada, tombol simpan tetap aktif tapi tidak akan simpan ulang
                Button1.Enabled = True
            Else
                ' Kalau data belum ada, aktifkan tombol simpan
                Button1.Enabled = True
            End If
            rd.Close()

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If Conn IsNot Nothing AndAlso Conn.State = ConnectionState.Open Then Conn.Close()
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Koneksi()

            ' === Gunakan id_daftar dari GlobalVar, bukan query ulang ===
            Dim idDaftar As Integer = GlobalVar.idDaftarGlobal

            ' ==== jika globalvar kosong, ambil id terakhir dari database ====
            If idDaftar = 0 Then
                Dim getLastIdCmd As New MySqlCommand("SELECT id_daftar FROM tbl_daftar ORDER BY id_daftar DESC LIMIT 1", Conn)
                Dim lastIdObj As Object = getLastIdCmd.ExecuteScalar()
                If lastIdObj IsNot Nothing Then
                    idDaftar = Convert.ToInt32(lastIdObj)
                End If
            End If

            If idDaftar = 0 Then
                MessageBox.Show("Data pendaftaran belum ditemukan. Silakan isi Formulir Pendaftaran (Form4) terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' === CEK APAKAH SUDAH ADA DATA ===
            Dim checkQuery As String = "SELECT COUNT(*) FROM tbl_orangtua WHERE id_daftar=@id_daftar"
            Dim checkCmd As New MySqlCommand(checkQuery, Conn)
            checkCmd.Parameters.AddWithValue("@id_daftar", idDaftar)
            Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

            If count > 0 Then
                MessageBox.Show("Anda sudah mengisi data sebelumnya.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Conn.Close()
                Exit Sub
            End If

            ' === HANYA MUNCUL KONFIRMASI JIKA DATA BELUM ADA ===
            Dim result = MessageBox.Show("Yakin ingin menyimpan data? Data tidak dapat diubah lagi.", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.No Then Exit Sub

            ' === Validasi data wajib ===
            If txtNamaAyah.Text = "" Or txtNamaIbu.Text = "" Then
                MessageBox.Show("Nama Ayah dan Ibu wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' === Simpan data orang tua ===
            Dim query As String =
                "INSERT INTO tbl_orangtua (id_daftar, nama_ayah, pekerjaan_ayah, nama_ibu, pekerjaan_ibu, alamat_orangtua, no_telp_orangtua, nama_wali, alamat_wali, no_telp_wali) " &
                "VALUES (@id_daftar, @nama_ayah, @pekerjaan_ayah, @nama_ibu, @pekerjaan_ibu, @alamat_orangtua, @no_telp_orangtua, @nama_wali, @alamat_wali, @no_telp_wali)"

            Cmd = New MySqlCommand(query, Conn)
            Cmd.Parameters.AddWithValue("@id_daftar", idDaftar)
            Cmd.Parameters.AddWithValue("@nama_ayah", txtNamaAyah.Text)
            Cmd.Parameters.AddWithValue("@pekerjaan_ayah", txtPekerjaanAyah.Text)
            Cmd.Parameters.AddWithValue("@nama_ibu", txtNamaIbu.Text)
            Cmd.Parameters.AddWithValue("@pekerjaan_ibu", txtPekerjaanIbu.Text)
            Cmd.Parameters.AddWithValue("@alamat_orangtua", txtAlamatOrtu.Text)
            Cmd.Parameters.AddWithValue("@no_telp_orangtua", txtNoTelpOrtu.Text)
            Cmd.Parameters.AddWithValue("@nama_wali", txtNamaWali.Text)
            Cmd.Parameters.AddWithValue("@alamat_wali", txtAlamatWali.Text)
            Cmd.Parameters.AddWithValue("@no_telp_wali", txtNoTelpWali.Text)

            Cmd.ExecuteNonQuery()

            MessageBox.Show("Data orang tua berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' === lanjut ke form dokumen ===
            Form6.Show()
            Me.Hide()

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If Conn IsNot Nothing AndAlso Conn.State = ConnectionState.Open Then Conn.Close()
        End Try
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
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
End Class
