Imports MySql.Data.MySqlClient

Public Class Form9
    Dim conn As MySqlConnection
    Dim cmd As MySqlCommand
    Dim da As MySqlDataAdapter
    Dim dr As MySqlDataReader

    ' ==== 1. KONEKSI DATABASE ====
    Sub Koneksi()
        Dim str As String = "server=localhost;user id=root;password=;database=pendaftaran"
        conn = New MySqlConnection(str)
        If conn.State = ConnectionState.Closed Then conn.Open()
    End Sub

    ' ==== 2. TAMPILKAN DATA ====
    Sub TampilData(Optional keyword As String = "")
        Try
            Call Koneksi()
            DataGridView1.Rows.Clear()
            DataGridView1.Columns.Clear()

            ' HILANGKAN BARIS KOSONG
            DataGridView1.AllowUserToAddRows = False

            ' --- A. SETTING KOLOM ---
            DataGridView1.Columns.Add("id_akun", "ID")
            DataGridView1.Columns("id_akun").Visible = False

            DataGridView1.Columns.Add("nama", "Nama Akun")

            Dim btnUbah As New DataGridViewButtonColumn()
            btnUbah.HeaderText = "Edit"
            btnUbah.Text = "Ubah"
            btnUbah.Name = "btnUbah"
            btnUbah.UseColumnTextForButtonValue = True
            DataGridView1.Columns.Add(btnUbah)

            Dim btnHapus As New DataGridViewButtonColumn()
            btnHapus.HeaderText = "Delete"
            btnHapus.Text = "Hapus"
            btnHapus.Name = "btnHapus"
            btnHapus.UseColumnTextForButtonValue = True
            DataGridView1.Columns.Add(btnHapus)

            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            ' --- B. QUERY DATA ---
            Dim query As String = ""

            If keyword = "" Then
                query = "SELECT id_akun, nama FROM tbl_akun WHERE role='siswa' ORDER BY id_akun DESC"
                cmd = New MySqlCommand(query, conn)
            Else
                query = "SELECT id_akun, nama FROM tbl_akun WHERE role='siswa' AND nama LIKE @keyword ORDER BY id_akun DESC"
                cmd = New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
            End If

            dr = cmd.ExecuteReader()

            While dr.Read()
                DataGridView1.Rows.Add(dr("id_akun"), dr("nama"))
            End While
            dr.Close()

            ' ==========================================================
            ' [BARU] HITUNG JUMLAH DATA DAN TAMPILKAN DI LABEL
            ' ==========================================================
            LabelTotal.Text = "Total Siswa Terdaftar: " & DataGridView1.Rows.Count

        Catch ex As Exception
            MessageBox.Show("Gagal tampil data: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' Saat Form Dibuka
    Private Sub Form9_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()
    End Sub

    ' Fitur Search
    Private Sub TextBoxSearch_TextChanged(sender As Object, e As EventArgs) Handles TextBoxSearch.TextChanged
        TampilData(TextBoxSearch.Text)
    End Sub

    ' Logika Tombol Tabel
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex < 0 Then Exit Sub

        Dim idYangDipilih As String = DataGridView1.Rows(e.RowIndex).Cells("id_akun").Value.ToString()
        Dim namaYangDipilih As String = DataGridView1.Rows(e.RowIndex).Cells("nama").Value.ToString()

        If DataGridView1.Columns(e.ColumnIndex).Name = "btnUbah" Then
            GlobalVar.idAkunEdit = idYangDipilih
            MessageBox.Show("Mengedit data: " & namaYangDipilih)
            Form10.Show()
            Me.Hide()

        ElseIf DataGridView1.Columns(e.ColumnIndex).Name = "btnHapus" Then
            Dim konfirmasi As DialogResult = MessageBox.Show("Yakin hapus '" & namaYangDipilih & "'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If konfirmasi = DialogResult.Yes Then
                HapusAkun(idYangDipilih)
            End If
        End If
    End Sub

    ' Proses Hapus
    Sub HapusAkun(id As String)
        Try
            Call Koneksi()
            Dim query As String = "DELETE FROM tbl_akun WHERE id_akun = @id"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", id)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Data berhasil dihapus!", "Sukses")
            TampilData(TextBoxSearch.Text) ' Label Total akan otomatis ter-update disini

        Catch ex As Exception
            MessageBox.Show("Gagal hapus: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' Navigasi
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form11.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form12.Show()
        Me.Hide()
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim result As DialogResult = MessageBox.Show("Yakin ingin logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Form1.Show()
            Me.Close()
        End If
    End Sub
End Class