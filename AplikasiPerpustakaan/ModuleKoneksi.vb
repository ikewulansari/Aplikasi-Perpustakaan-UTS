Imports System.Data.OleDb 'Wajib import library ini

Module ModulKoneksi
    Public Conn As OleDbConnection
    Public Cmd As OleDbCommand
    Public Da As OleDbDataAdapter
    Public Rd As OleDbDataReader
    Public Ds As DataSet
    Public Str As String

    'Prosedur untuk membuka koneksi database
    Public Sub Koneksi()
        Try
            'Jika menggunakan format .accdb (Access 2007 ke atas)
            Str = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=DBPerpustakaan.accdb"

            'Jika menggunakan format .mdb (Access 2003 kebawah seperti di PDF)
            'Str = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=perpustakaan.mdb" [cite: 715]

            Conn = New OleDbConnection(Str)
            If Conn.State = ConnectionState.Closed Then
                Conn.Open()
            End If
        Catch ex As Exception
            MsgBox("Koneksi Gagal: " & ex.Message)
        End Try
    End Sub
End Module