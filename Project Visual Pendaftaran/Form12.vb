Imports MySql.Data.MySqlClient

Public Class Form12
    Dim conn As MySqlConnection
    Dim cmd As MySqlCommand
    Dim dr As MySqlDataReader

    ' Variabel untuk menyimpan kategori apa yang sedang dibuka sekarang
    Dim kategoriAktif As String = ""

    ' ==== 1. KONEKSI DATABASE ====
    Sub Koneksi()
        Dim str As String = "server=localhost;user id=root;password=;database=pendaftaran"
        conn = New MySqlConnection(str)
        If conn.State = ConnectionState.Closed Then conn.Open()
    End Sub

    ' ==== 2. FUNGSI BARU: HITUNG TOTAL PER RUMPUN ====
    Sub HitungTotalRumpun()
        Try
            Call Koneksi()

            ' --- HITUNG LABEL 3 (Teknik dan Teknologi) ---
            Dim sqlTeknik As String = "SELECT COUNT(*) FROM tbl_peminatan WHERE kategori = 'Teknik dan Teknologi'"
            cmd = New MySqlCommand(sqlTeknik, conn)
            Dim totalTeknik As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            Label3.Text = "Total Teknik && Teknologi: " & totalTeknik & " Siswa"

            ' --- HITUNG LABEL 5 (Teknik Mesin dan Otomotif) ---
            Dim sqlMesin As String = "SELECT COUNT(*) FROM tbl_peminatan WHERE kategori = 'Teknik Mesin dan Otomotif'"
            cmd = New MySqlCommand(sqlMesin, conn)
            Dim totalMesin As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            Label5.Text = "Total Mesin && Otomotif: " & totalMesin & " Siswa"

        Catch ex As Exception
            MessageBox.Show("Gagal menghitung total: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' ==== 3. SAAT FORM DIBUKA ====
    Private Sub Form12_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Langsung hitung total saat form muncul
        HitungTotalRumpun()
    End Sub

    ' ==== 4. LOGIKA TAMPIL DATA KE TABEL ====
    Sub TampilData(kategori As String, Optional keyword As String = "")
        Try
            Call Koneksi()
            DataGridView1.Rows.Clear()
            DataGridView1.Columns.Clear()

            ' --- Setting Kolom ---
            DataGridView1.Columns.Add("nama", "Nama Siswa")
            DataGridView1.Columns.Add("jurusan", "Jurusan Peminatan")
            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            ' --- Query Data ---
            Dim query As String = ""
            If keyword = "" Then
                query = "SELECT a.nama, p.nama_peminatan FROM tbl_peminatan p " &
                        "JOIN tbl_akun a ON p.id_akun = a.id_akun " &
                        "WHERE p.kategori = @kategori"
                cmd = New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@kategori", kategori)
            Else
                query = "SELECT a.nama, p.nama_peminatan FROM tbl_peminatan p " &
                        "JOIN tbl_akun a ON p.id_akun = a.id_akun " &
                        "WHERE p.kategori = @kategori AND (a.nama LIKE @keyword OR p.nama_peminatan LIKE @keyword)"
                cmd = New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@kategori", kategori)
                cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
            End If

            dr = cmd.ExecuteReader()
            If dr.HasRows Then
                While dr.Read()
                    DataGridView1.Rows.Add(dr("nama"), dr("nama_peminatan"))
                End While
            Else
                If keyword = "" Then
                    MessageBox.Show("Belum ada data di kategori ini.", "Info")
                End If
            End If
            dr.Close()

        Catch ex As Exception
            MessageBox.Show("Gagal tampil data: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' ==== 5. TOMBOL KATEGORI ====
    Private Sub ButtonTeknik_Click(sender As Object, e As EventArgs) Handles ButtonTeknik.Click
        kategoriAktif = "Teknik dan Teknologi"
        TextBoxSearch.Text = ""
        TampilData(kategoriAktif)
    End Sub

    Private Sub ButtonMesin_Click(sender As Object, e As EventArgs) Handles ButtonMesin.Click
        kategoriAktif = "Teknik Mesin dan Otomotif"
        TextBoxSearch.Text = ""
        TampilData(kategoriAktif)
    End Sub

    ' ==== 6. FITUR SEARCH ====
    Private Sub TextBoxSearch_TextChanged(sender As Object, e As EventArgs) Handles TextBoxSearch.TextChanged
        If kategoriAktif <> "" Then
            TampilData(kategoriAktif, TextBoxSearch.Text)
        End If
    End Sub

    ' ==== 7. NAVIGASI ====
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

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form11.Show()
        Me.Hide()
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub
End Class