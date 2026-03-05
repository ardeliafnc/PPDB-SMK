Imports MySql.Data.MySqlClient
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports System.IO

Public Class Form3
    Public Shared idAkunLogin As Integer
    Public Shared namaLogin As String

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LabelNama.Text = "Halo, " & namaLogin & " 👋"
    End Sub

    Private Sub ButtonPeminatan_Click(sender As Object, e As EventArgs) Handles ButtonPeminatan.Click
        Form2.Show()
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

    Private Sub ButtonFormulir_Click(sender As Object, e As EventArgs) Handles ButtonFormulir.Click
        Form4.Show()
        Me.Hide()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Form5.Show()
        Me.Hide()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Form6.Show()
        Me.Hide()
    End Sub

    ' ==== Fungsi bantu untuk handle data kosong ====
    Private Function SafeValue(value As Object) As String
        If value Is Nothing OrElse String.IsNullOrWhiteSpace(value.ToString()) Then
            Return "-"
        Else
            Return value.ToString()
        End If
    End Function

    ' ==============================
    ' FITUR CETAK PDF OTOMATIS
    ' ==============================
    Private Sub ButtonCetak_Click(sender As Object, e As EventArgs) Handles ButtonCetak.Click
        Try
            Dim Conn As New MySqlConnection("server=localhost;user id=root;password=;database=pendaftaran")
            Conn.Open()

            Dim query As String = "SELECT s.* FROM tbl_siswa s " &
                                  "INNER JOIN tbl_akun a ON s.id_siswa = a.id_siswa " &
                                  "WHERE a.id_akun = @idAkun"
            Dim Cmd As New MySqlCommand(query, Conn)
            Cmd.Parameters.AddWithValue("@idAkun", idAkunLogin)
            Dim Rd As MySqlDataReader = Cmd.ExecuteReader()

            If Not Rd.HasRows Then
                Rd.Close()
                Dim Cmd2 As New MySqlCommand("SELECT nama FROM tbl_akun WHERE id_akun=@id", Conn)
                Cmd2.Parameters.AddWithValue("@id", idAkunLogin)
                Dim newName As Object = Cmd2.ExecuteScalar()

                If newName IsNot Nothing Then
                    Cmd = New MySqlCommand("SELECT * FROM tbl_siswa WHERE nama=@nama2", Conn)
                    Cmd.Parameters.AddWithValue("@nama2", newName.ToString())
                    Rd = Cmd.ExecuteReader()
                End If
            End If

            If Rd IsNot Nothing AndAlso Not Rd.IsClosed AndAlso Rd.Read() Then
                Dim saveDialog As New SaveFileDialog()
                saveDialog.Filter = "PDF Files|*.pdf"
                saveDialog.Title = "Simpan Formulir Siswa"
                saveDialog.FileName = "Formulir_" & SafeValue(Rd("nama")) & ".pdf"

                If saveDialog.ShowDialog() = DialogResult.OK Then
                    Dim filePath As String = saveDialog.FileName

                    Dim doc As New Document(PageSize.A4, 50, 50, 50, 50)
                    PdfWriter.GetInstance(doc, New FileStream(filePath, FileMode.Create))
                    doc.Open()

                    Dim bfTitle As BaseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED)
                    Dim titleFont As New Font(bfTitle, 14, Font.Bold)

                    Dim bfNormal As BaseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED)
                    Dim normalFont As New Font(bfNormal, 11)

                    doc.Add(New Paragraph("FORMULIR PESERTA DIDIK BARU", titleFont))
                    doc.Add(New Paragraph(" "))

                    Dim isi As String =
                        "Jurusan: " & SafeValue(Rd("jurusan")) & vbCrLf &
                        "Nama: " & SafeValue(Rd("nama")) & vbCrLf &
                        "NISN: " & SafeValue(Rd("nisn")) & vbCrLf &
                        "NIK: " & SafeValue(Rd("nik")) & vbCrLf &
                        "TTL: " & SafeValue(Rd("ttl")) & vbCrLf &
                        "Kelamin: " & SafeValue(Rd("kelamin")) & vbCrLf &
                        "Agama: " & SafeValue(Rd("agama")) & vbCrLf &
                        "Alamat: " & SafeValue(Rd("alamat")) & vbCrLf &
                        "No. Telp: " & SafeValue(Rd("no_telp")) & vbCrLf & vbCrLf &
                        "Ayah: " & SafeValue(Rd("ayah")) & vbCrLf &
                        "Ibu: " & SafeValue(Rd("ibu")) & vbCrLf &
                        "No. Telp Ortu: " & SafeValue(Rd("no_telp_ortu")) & vbCrLf &
                        "Pekerjaan Ayah: " & SafeValue(Rd("pekerjaan_ayah")) & vbCrLf &
                        "Pekerjaan Ibu: " & SafeValue(Rd("pekerjaan_ibu")) & vbCrLf & vbCrLf &
                        "Nama Wali: " & SafeValue(Rd("nama_wali")) & vbCrLf &
                        "Alamat Wali: " & SafeValue(Rd("alamat_wali")) & vbCrLf &
                        "No. Telp Wali: " & SafeValue(Rd("no_telp_wali"))

                    doc.Add(New Paragraph(isi, normalFont))
                    doc.Close()

                    MessageBox.Show("Formulir berhasil disimpan sebagai PDF!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Else
                MessageBox.Show("Data siswa tidak ditemukan!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

            Rd.Close()
            Conn.Close()
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message)
        End Try
    End Sub
End Class
