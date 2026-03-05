Imports MySql.Data.MySqlClient

Public Class Form4
    Dim Conn As MySqlConnection
    Dim Cmd As MySqlCommand
    Dim sudahAdaData As Boolean = False

    ' ==== KONEKSI DATABASE ====
    Sub Koneksi()
        Dim str As String = "server=localhost;user id=root;password=;database=pendaftaran"
        Conn = New MySqlConnection(str)
        If Conn.State = ConnectionState.Closed Then Conn.Open()
    End Sub

    ' ==== LOAD FORM ====
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Koneksi()

            ' === TAMPILKAN NAMA PEMINATAN ===
            Dim queryPeminatan As String = "SELECT nama_peminatan FROM tbl_peminatan WHERE id_akun=@id"
            Using cmdPeminatan As New MySqlCommand(queryPeminatan, Conn)
                cmdPeminatan.Parameters.AddWithValue("@id", GlobalVar.idAkunLogin)
                Dim result As Object = cmdPeminatan.ExecuteScalar()
                If result IsNot Nothing Then
                    GlobalVar.namaPeminatan = result.ToString()
                    LabelPeminatan.Text = "Peminatan Anda: " & GlobalVar.namaPeminatan
                Else
                    LabelPeminatan.Text = "Belum memilih peminatan"
                End If
            End Using

            ' === CEK APAKAH DATA SUDAH ADA ===
            Dim checkQuery As String = "SELECT * FROM tbl_daftar WHERE id_akun=@id"
            Using checkCmd As New MySqlCommand(checkQuery, Conn)
                checkCmd.Parameters.AddWithValue("@id", GlobalVar.idAkunLogin)
                Dim reader As MySqlDataReader = checkCmd.ExecuteReader()

                If reader.HasRows Then
                    sudahAdaData = True
                    If reader.Read() Then
                        ' === ISI FORM DARI DATABASE ===
                        TextBoxNama.Text = reader("nama_lengkap").ToString()
                        TextBoxNISN.Text = reader("nisn").ToString()
                        TextBoxNIK.Text = reader("nik").ToString()
                        TextBoxTempatLahir.Text = reader("tempat_lahir").ToString()
                        DateTimePickerTglLahir.Value = Convert.ToDateTime(reader("tgl_lahir"))

                        If reader("jenis_kelamin").ToString() = "P" Then
                            RadioButtonP.Checked = True
                        Else
                            RadioButtonL.Checked = True
                        End If

                        ComboBoxAgama.Text = reader("agama").ToString()
                        TextBoxAlamat.Text = reader("alamat").ToString()
                        TextBoxTelp.Text = reader("no_telp").ToString()
                        TextBoxEmail.Text = reader("email").ToString()
                    End If

                    reader.Close()
                Else
                    reader.Close()
                    TextBoxNama.Text = GlobalVar.namaLogin
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Conn.Close()
        End Try
    End Sub

    ' ==== TOMBOL SIMPAN ====
    Private Sub ButtonSimpan_Click(sender As Object, e As EventArgs) Handles ButtonSimpan.Click
        Try
            Koneksi()

            ' === CEK APAKAH DATA SUDAH ADA ===
            Dim checkQuery As String = "SELECT COUNT(*) FROM tbl_daftar WHERE id_akun=@id"
            Dim checkCmd As New MySqlCommand(checkQuery, Conn)
            checkCmd.Parameters.AddWithValue("@id", GlobalVar.idAkunLogin)
            Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

            ' === Jika sudah ada data, tampilkan pesan & keluar ===
            If count > 0 Then
                MessageBox.Show("Anda sudah mengisi data sebelumnya.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Conn.Close()
                Exit Sub
            End If

            ' === KONFIRMASI SIMPAN ===
            Dim result = MessageBox.Show("Yakin ingin menyimpan data? Data tidak dapat diubah lagi.", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.No Then
                Conn.Close()
                Exit Sub
            End If

            ' === VALIDASI WAJIB ISI ===
            If TextBoxNama.Text = "" Or TextBoxNISN.Text = "" Or TextBoxNIK.Text = "" Or
               TextBoxTempatLahir.Text = "" Or ComboBoxAgama.Text = "" Or TextBoxAlamat.Text = "" Then
                MessageBox.Show("Semua kolom wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Conn.Close()
                Exit Sub
            End If

            ' === SIMPAN KE DATABASE ===
            Dim query As String = "INSERT INTO tbl_daftar (id_akun, nama_peminatan, nisn, nik, nama_lengkap, tempat_lahir, tgl_lahir, jenis_kelamin, agama, alamat, no_telp, email, tgl_daftar) " &
                                  "VALUES (@id_akun, @peminatan, @nisn, @nik, @nama, @tempat, @tgl, @jk, @agama, @alamat, @telp, @email, @tgl_daftar)"
            Cmd = New MySqlCommand(query, Conn)
            Cmd.Parameters.AddWithValue("@id_akun", GlobalVar.idAkunLogin)
            Cmd.Parameters.AddWithValue("@peminatan", GlobalVar.namaPeminatan)
            Cmd.Parameters.AddWithValue("@nisn", TextBoxNISN.Text)
            Cmd.Parameters.AddWithValue("@nik", TextBoxNIK.Text)
            Cmd.Parameters.AddWithValue("@nama", TextBoxNama.Text)
            Cmd.Parameters.AddWithValue("@tempat", TextBoxTempatLahir.Text)
            Cmd.Parameters.AddWithValue("@tgl", DateTimePickerTglLahir.Value.ToString("yyyy-MM-dd"))
            Cmd.Parameters.AddWithValue("@jk", If(RadioButtonP.Checked, "P", "L"))
            Cmd.Parameters.AddWithValue("@agama", ComboBoxAgama.Text)
            Cmd.Parameters.AddWithValue("@alamat", TextBoxAlamat.Text)
            Cmd.Parameters.AddWithValue("@telp", TextBoxTelp.Text)
            Cmd.Parameters.AddWithValue("@email", TextBoxEmail.Text)
            Cmd.Parameters.AddWithValue("@tgl_daftar", DateTime.Now.ToString("yyyy-MM-dd"))
            Cmd.ExecuteNonQuery()

            ' === AMBIL ID TERAKHIR ===
            Dim getIdQuery As String = "SELECT id_daftar FROM tbl_daftar WHERE id_akun=@id ORDER BY id_daftar DESC LIMIT 1"
            Dim getCmd As New MySqlCommand(getIdQuery, Conn)
            getCmd.Parameters.AddWithValue("@id", GlobalVar.idAkunLogin)
            Dim idDaftar As Object = getCmd.ExecuteScalar()
            If idDaftar IsNot Nothing Then
                GlobalVar.idDaftarGlobal = idDaftar.ToString()
                GlobalVar.idDaftarAktif = Convert.ToInt32(idDaftar)
            End If

            Try
                If GlobalVar.idDaftarAktif = 0 Then
                    Dim lastIdCmd As New MySqlCommand("SELECT LAST_INSERT_ID()", Conn)
                    GlobalVar.idDaftarAktif = Convert.ToInt32(lastIdCmd.ExecuteScalar())
                    GlobalVar.idDaftarGlobal = GlobalVar.idDaftarAktif
                End If
            Catch
            End Try

            MessageBox.Show("Formulir pendaftaran berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Form5.Show()
            Me.Hide()

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Conn.Close()
        End Try
    End Sub

    ' ==== NAVIGASI KE FORM LAIN ====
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
