Imports System.Data.OleDb

Public Class FormPeminjaman
    'Saat form dibuka, isi ComboBox dengan data dari database [cite: 730, 740]
    Private Sub FormPeminjaman_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call Koneksi()

        'Isi Combo Anggota
        Cmd = New OleDbCommand("SELECT Nama FROM tblAnggota", Conn)
        Rd = Cmd.ExecuteReader
        While Rd.Read
            cbAnggota.Items.Add(Rd("Nama"))
        End While

        'Isi Combo Buku
        Cmd = New OleDbCommand("SELECT Judul FROM tblBuku", Conn)
        Rd = Cmd.ExecuteReader
        While Rd.Read
            cbBuku.Items.Add(Rd("Judul"))
        End While
    End Sub

    'Simpan Transaksi Peminjaman 
    Private Sub btnPinjam_Click(sender As Object, e As EventArgs) Handles btnPinjam.Click
        If cbAnggota.Text = "" Or cbBuku.Text = "" Then
            MsgBox("Pilih Anggota dan Buku terlebih dahulu")
            Exit Sub
        End If

        Call Koneksi()
        Dim sql As String = "INSERT INTO tblPeminjaman (NamaAnggota, JudulBuku, TglPinjam, TglKembali, Status) VALUES ('" & cbAnggota.Text & "','" & cbBuku.Text & "','" & dtPinjam.Value & "','" & dtKembali.Value & "','Dipinjam')"

        Cmd = New OleDbCommand(sql, Conn)
        Cmd.ExecuteNonQuery()

        MsgBox("Transaksi Peminjaman Berhasil!")
        Me.Close()
    End Sub

    'TOMBOL BACK / KEMBALI
    Private Sub btnKembali_Click(sender As Object, e As EventArgs) Handles btnKembali.Click
        Me.Close()
    End Sub
End Class