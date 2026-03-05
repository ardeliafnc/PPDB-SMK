Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class Form7
    Dim Conn As MySqlConnection
    Dim Cmd As MySqlCommand

    ' ==== KONEKSI DATABASE ====
    Sub Koneksi()
        Dim str As String = "server=localhost;user id=root;password=;database=pendaftaran"
        Conn = New MySqlConnection(str)
        Conn.Open()
    End Sub

    ' ==== FUNGSI HASH PASSWORD ====
    Private Function HashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
            Dim builder As New StringBuilder()
            For Each b As Byte In bytes
                builder.Append(b.ToString("x2"))
            Next
            Return builder.ToString()
        End Using
    End Function

    ' ==== TOMBOL DAFTAR ====
    Private Sub ButtonDaftar_Click(sender As Object, e As EventArgs) Handles ButtonDaftar.Click
        Dim nama As String = TextBoxNama.Text.Trim()
        Dim email As String = TextBoxEmail.Text.Trim()
        Dim password As String = TextBoxPassword.Text.Trim()

        ' Validasi input
        If nama = "" Or email = "" Or password = "" Then
            MessageBox.Show("Silakan isi semua data!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If password.Length < 6 Then
            MessageBox.Show("Password minimal 6 karakter!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Koneksi()

            ' === CEK EMAIL SUDAH TERDAFTAR ===
            Dim queryCek As String = "SELECT COUNT(*) FROM tbl_akun WHERE email=@e"
            Cmd = New MySqlCommand(queryCek, Conn)
            Cmd.Parameters.AddWithValue("@e", email)
            Dim count As Integer = Convert.ToInt32(Cmd.ExecuteScalar())

            If count > 0 Then
                MessageBox.Show("Email sudah terdaftar!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' === HASH PASSWORD ===
            Dim hashedPassword As String = HashPassword(password)

            ' === SIMPAN KE DATABASE ===
            Dim role As String = "siswa"
            Dim queryInsert As String = "INSERT INTO tbl_akun (nama, email, password, role, tgl_daftar) " &
                                        "VALUES (@nama, @email, @password, @role, NOW())"

            Cmd = New MySqlCommand(queryInsert, Conn)
            Cmd.Parameters.AddWithValue("@nama", nama)
            Cmd.Parameters.AddWithValue("@email", email)
            Cmd.Parameters.AddWithValue("@password", hashedPassword)
            Cmd.Parameters.AddWithValue("@role", role)
            Cmd.ExecuteNonQuery()

            MessageBox.Show("Pendaftaran berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Bersihkan form
            TextBoxNama.Clear()
            TextBoxEmail.Clear()
            TextBoxPassword.Clear()

            ' Kembali ke login dengan email otomatis terisi
            Form1.SetEmailValue(email)
            Form1.Show()
            Me.Hide()


        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message)
        Finally
            If Conn IsNot Nothing Then Conn.Close()
        End Try
    End Sub
End Class
