Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class form8
    Dim Conn As MySqlConnection
    Dim Cmd As MySqlCommand

    ' ==== KONEKSI KE DATABASE ====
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

    ' ==== TOMBOL UBAH PASSWORD ====
    Private Sub ButtonUbah_Click(sender As Object, e As EventArgs) Handles ButtonUbah.Click
        Dim email As String = TextBoxEmail.Text.Trim()
        Dim passBaru As String = TextBoxPassword.Text.Trim()
        Dim konfirmasi As String = TextBoxKonfirmasi.Text.Trim()

        ' Validasi dasar
        If email = "" Or passBaru = "" Or konfirmasi = "" Then
            MessageBox.Show("Semua kolom harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If passBaru.Length < 6 Then
            MessageBox.Show("Password baru minimal 6 karakter!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If passBaru <> konfirmasi Then
            MessageBox.Show("Password baru dan konfirmasi tidak cocok!", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            Koneksi()

            ' cek email
            Dim queryCek As String = "SELECT * FROM tbl_akun WHERE email=@e"
            Cmd = New MySqlCommand(queryCek, Conn)
            Cmd.Parameters.AddWithValue("@e", email)
            Dim reader As MySqlDataReader = Cmd.ExecuteReader()

            If reader.HasRows Then
                reader.Close()

                ' hash password baru
                Dim hashedPass As String = HashPassword(passBaru)

                ' update password
                Dim queryUpdate As String = "UPDATE tbl_akun SET password=@p WHERE email=@e"
                Cmd = New MySqlCommand(queryUpdate, Conn)
                Cmd.Parameters.AddWithValue("@p", hashedPass)
                Cmd.Parameters.AddWithValue("@e", email)
                Cmd.ExecuteNonQuery()

                MessageBox.Show("Password berhasil diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' kembali ke form login
                Form1.SetEmailValue(email)
                Form1.Show()
                Me.Hide()
            Else
                MessageBox.Show("Email tidak ditemukan!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            Conn.Close()

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message)
        End Try
    End Sub

    Private Sub FormUbahPassword_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Form1.Show()
    End Sub
End Class
