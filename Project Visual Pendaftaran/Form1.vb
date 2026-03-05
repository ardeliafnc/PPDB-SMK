Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class Form1
    Dim Conn As MySqlConnection
    Dim Cmd As MySqlCommand
    Dim Rd As MySqlDataReader

    '=== KONEKSI KE DATABASE ===
    Sub Koneksi()
        Dim str As String = "server=localhost;user id=root;password=;database=pendaftaran"
        Conn = New MySqlConnection(str)
        If Conn.State = ConnectionState.Closed Then
            Conn.Open()
        End If
    End Sub

    '=== FUNGSI HASH PASSWORD (SAMA DENGAN DI FORM7) ===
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

    '=== TOMBOL LOGIN ===
    Private Sub ButtonLogin_Click(sender As Object, e As EventArgs) Handles ButtonLogin.Click
        ' Validasi input kosong
        If TextBoxEmail.Text.Trim() = "" Or TextBoxPassword.Text.Trim() = "" Then
            MessageBox.Show("Silakan isi email dan password terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Koneksi()

            ' === Hash password sebelum dibandingkan ===
            Dim hashedPassword As String = HashPassword(TextBoxPassword.Text)

            Dim query As String = "SELECT * FROM tbl_akun WHERE email=@e AND password=@p"
            Cmd = New MySqlCommand(query, Conn)
            Cmd.Parameters.AddWithValue("@e", TextBoxEmail.Text)
            Cmd.Parameters.AddWithValue("@p", hashedPassword)
            Rd = Cmd.ExecuteReader()

            If Rd.HasRows Then
                Rd.Read()
                Dim idAkun As Integer = Convert.ToInt32(Rd("id_akun"))
                Dim nama As String = Rd("nama").ToString()
                Dim role As String = Rd("role").ToString().ToLower()

                GlobalVar.idAkunLogin = idAkun
                GlobalVar.namaLogin = nama

                MessageBox.Show("Login berhasil! Selamat datang, " & nama & "!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' === TAMBAHAN: KIRIM DATA LOGIN KE FORM3 ===
                Form3.idAkunLogin = idAkun
                Form3.namaLogin = nama
                ' === SELESAI TAMBAHAN ===

                If role = "siswa" Then
                    Form3.Show()
                ElseIf role = "admin" Then
                    Form9.Show()
                Else
                    MessageBox.Show("Role tidak dikenali, hubungi administrator.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                Me.Hide()
            Else
                MessageBox.Show("Email atau password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            Conn.Close()

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Form7.Show()
        Me.Hide()
    End Sub

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        form8.Show()
        Me.Hide()
    End Sub

    ' ==== UNTUK MENERIMA EMAIL DARI FORM LAIN ====
    Public Sub SetEmailValue(ByVal email As String)
        TextBoxEmail.Text = email
        TextBoxPassword.Clear()
        TextBoxPassword.Focus()
    End Sub

End Class
