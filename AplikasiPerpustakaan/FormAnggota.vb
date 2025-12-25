Imports System.Data.OleDb

Public Class FormAnggota
    'Prosedur menampilkan data ke tabel grid 
    Sub TampilData()
        Call Koneksi()
        Da = New OleDbDataAdapter("SELECT * FROM tblAnggota", Conn)
        Ds = New DataSet
        Da.Fill(Ds, "tblAnggota")
        dgvAnggota.DataSource = Ds.Tables("tblAnggota")
    End Sub

    Private Sub FormAnggota_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()
    End Sub

    'Simpan Data 
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtNama.Text = "" Or txtAlamat.Text = "" Then
            MsgBox("Data belum lengkap")
            Exit Sub
        End If

        Call Koneksi()
        Dim simpan As String = "INSERT INTO tblAnggota (Nama, Alamat, NoTelp) VALUES ('" & txtNama.Text & "','" & txtAlamat.Text & "','" & txtNoTelp.Text & "')"
        Cmd = New OleDbCommand(simpan, Conn)
        Cmd.ExecuteNonQuery()
        MsgBox("Data Berhasil Disimpan")
        TampilData()
        txtNama.Text = "" 'Bersihkan form
        txtAlamat.Text = ""
        txtNoTelp.Text = ""
    End Sub

    'Hapus Data (Opsional, merujuk logika hapus di [cite: 657])
    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        'Pastikan ada baris yang dipilih di Grid
        Dim ID As String = dgvAnggota.CurrentRow.Cells("IDAnggota").Value.ToString
        Call Koneksi()
        Cmd = New OleDbCommand("DELETE FROM tblAnggota WHERE IDAnggota=" & ID, Conn)
        Cmd.ExecuteNonQuery()
        MsgBox("Data Dihapus")
        TampilData()
    End Sub

    'TOMBOL BACK / KEMBALI
    Private Sub btnKembali_Click(sender As Object, e As EventArgs) Handles btnKembali.Click
        Me.Close()
    End Sub

End Class