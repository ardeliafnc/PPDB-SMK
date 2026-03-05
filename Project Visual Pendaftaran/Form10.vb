Imports MySql.Data.MySqlClient

Public Class Form10
    Dim conn As MySqlConnection
    Dim cmd As MySqlCommand
    Dim dr As MySqlDataReader
    Dim query As String

    ' 1. KONEKSI
    Sub Koneksi()
        Dim str As String = "server=localhost;user id=root;password=;database=pendaftaran"
        conn = New MySqlConnection(str)
        If conn.State = ConnectionState.Closed Then conn.Open()
    End Sub

    ' 2. PROSES AMBIL DATA DARI DATABASE KE TEXTBOX
    Sub TampilData()
        Try
            Call Koneksi()
            ' Ambil data berdasarkan ID yang dikirim dari Form 9
            query = "SELECT * FROM tbl_daftar WHERE id_akun = @id"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", GlobalVar.idAkunEdit)
            dr = cmd.ExecuteReader()

            If dr.Read() Then
                ' === BAGIAN INI YANG BIKIN DATA MUNCUL ===
                ' Pastikan Nama TextBox di Desain SAMA dengan kode di sini
                ' Kalau di desain namanya TextBox1, ganti TextBoxNama jadi TextBox1

                TextBoxNama.Text = dr("nama_lengkap").ToString()
                TextBoxNISN.Text = dr("nisn").ToString()
                TextBoxNIK.Text = dr("nik").ToString()
                TextBoxTempat.Text = dr("tempat_lahir").ToString()

                ' Tanggal Lahir (Cek apakah null)
                If Not IsDBNull(dr("tgl_lahir")) Then
                    DateTimePicker1.Value = Convert.ToDateTime(dr("tgl_lahir"))
                End If

                ' Jenis Kelamin
                If dr("jenis_kelamin").ToString() = "L" Then
                    RadioButtonL.Checked = True
                Else
                    RadioButtonP.Checked = True
                End If

                ' Agama
                ComboBoxAgama.Text = dr("agama").ToString()

                ' Alamat & Kontak
                TextBoxAlamat.Text = dr("alamat").ToString()
                TextBoxTelp.Text = dr("no_telp").ToString()
                TextBoxEmail.Text = dr("email").ToString()

            Else
                MessageBox.Show("Data kosong! User ini belum mengisi formulir pendaftaran.", "Info")
            End If
            dr.Close()

        Catch ex As Exception
            MessageBox.Show("Gagal Load Data: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' 3. EVENT SAAT FORM PERTAMA KALI DIBUKA (PENTING!!)
    Private Sub Form10_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Cek apakah ada ID yang dikirim?
        If GlobalVar.idAkunEdit = 0 Then
            MessageBox.Show("Error: Tidak ada akun yang dipilih.")
            Me.Close()
        Else
            ' JALANKAN FUNGSI TAMPIL DATA DISINI AGAR LANGSUNG MUNCUL
            TampilData()
        End If
    End Sub

    ' 4. TOMBOL UBAH (SIMPAN PERUBAHAN)
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Try
            Call Koneksi()
            Dim jk As String = If(RadioButtonL.Checked, "L", "P")

            query = "UPDATE tbl_daftar SET 
                        nama_lengkap=@nama, 
                        nisn=@nisn, 
                        nik=@nik, 
                        tempat_lahir=@tempat, 
                        tgl_lahir=@tgl, 
                        jenis_kelamin=@jk, 
                        agama=@agama, 
                        alamat=@alamat, 
                        no_telp=@telp, 
                        email=@email 
                     WHERE id_akun=@id"

            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", GlobalVar.idAkunEdit)
            ' Ambil nilai BARU dari TextBox yang mungkin sudah diedit admin
            cmd.Parameters.AddWithValue("@nama", TextBoxNama.Text)
            cmd.Parameters.AddWithValue("@nisn", TextBoxNISN.Text)
            cmd.Parameters.AddWithValue("@nik", TextBoxNIK.Text)
            cmd.Parameters.AddWithValue("@tempat", TextBoxTempat.Text)
            cmd.Parameters.AddWithValue("@tgl", DateTimePicker1.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@jk", jk)
            cmd.Parameters.AddWithValue("@agama", ComboBoxAgama.Text)
            cmd.Parameters.AddWithValue("@alamat", TextBoxAlamat.Text)
            cmd.Parameters.AddWithValue("@telp", TextBoxTelp.Text)
            cmd.Parameters.AddWithValue("@email", TextBoxEmail.Text)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Data Berhasil Diupdate!", "Sukses")

            ' Kembali ke Form 9 setelah update
            Form9.Show()
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Gagal Update: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' 5. TOMBOL CANCEL (Balik ke Form 9 atau Reset)
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ' Pilihan A: Reset data ke semula (Load ulang)
        TampilData()

        ' Pilihan B: Kalau mau tutup form dan balik ke tabel, pakai ini:
        ' Form9.Show()
        ' Me.Close()
    End Sub

    ' Navigasi Lain
    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim result As DialogResult = MessageBox.Show("Yakin ingin logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Form1.Show()
            Me.Close()
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form9.Show()
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form11.Show()
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form12.Show()
        Me.Close()
    End Sub
End Class