Imports MySql.Data.MySqlClient
Imports System.Data             ' Tambahkan ini agar ConnectionState terbaca
Imports System.Windows.Forms    ' Tambahkan ini agar MessageBox terbaca

Module Koneksi
    Public conn As MySqlConnection

    Public Sub koneksi()
        Try
            Dim str As String = "server=localhost;user id=root;password=;database=pendaftaran"
            conn = New MySqlConnection(str)
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
        Catch ex As Exception
            MessageBox.Show("Koneksi gagal: " & ex.Message)
        End Try
    End Sub
End Module
