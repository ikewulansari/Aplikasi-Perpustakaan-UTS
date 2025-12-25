Imports System.Data.OleDb

Public Class FormPengembalian

    'Konfigurasi Denda per Hari
    Const DendaPerHari As Integer = 2000

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        If txtIDPinjam.Text = "" Then Return

        Call Koneksi()
        'Ambil data dari tblPeminjaman berdasarkan IDPinjam dan Status masih 'Dipinjam'
        Cmd = New OleDbCommand("SELECT * FROM tblPeminjaman WHERE IDPinjam=" & txtIDPinjam.Text & " AND Status='Dipinjam'", Conn)
        Rd = Cmd.ExecuteReader
        Rd.Read()

        If Rd.HasRows Then
            'Tampilkan Data ke TextBox
            txtNama.Text = Rd.Item("NamaAnggota")
            txtJudul.Text = Rd.Item("JudulBuku")
            txtTglHarusKembali.Text = Rd.Item("TglKembali")

            '=== LOGIKA HITUNG DENDA ===
            Dim TglHarusKembali As Date = Rd.Item("TglKembali")
            Dim TglSekarang As Date = Date.Now
            Dim SelisihHari As Long = DateDiff(DateInterval.Day, TglHarusKembali, TglSekarang)

            If SelisihHari > 0 Then
                txtTelat.Text = SelisihHari & " Hari"
                txtDenda.Text = SelisihHari * DendaPerHari 'Hitung total denda
            Else
                txtTelat.Text = "0 Hari"
                txtDenda.Text = "0"
            End If
        Else
            MsgBox("Data Peminjaman Tidak Ditemukan atau Buku Sudah Dikembalikan!", MsgBoxStyle.Exclamation)
            Kosongkan()
        End If
        Rd.Close()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtNama.Text = "" Then
            MsgBox("Silakan cari data peminjaman terlebih dahulu!")
            Exit Sub
        End If

        Try
            Call Koneksi()

            '1. Simpan ke tblPengembalian 
            Dim sqlSimpan As String = "INSERT INTO tblPengembalian (IDPinjam, TglKembali, Denda) VALUES ('" & txtIDPinjam.Text & "', '" & Date.Now & "', '" & txtDenda.Text & "')"
            Cmd = New OleDbCommand(sqlSimpan, Conn)
            Cmd.ExecuteNonQuery()

            '2. Update Status di tblPeminjaman menjadi 'Dikembalikan' 
            Dim sqlUpdate As String = "UPDATE tblPeminjaman SET Status='Dikembalikan' WHERE IDPinjam=" & txtIDPinjam.Text
            Cmd = New OleDbCommand(sqlUpdate, Conn)
            Cmd.ExecuteNonQuery()

            '3. (Opsional) Kembalikan Stok Buku di tblBuku
            'Anda bisa menambahkan query UPDATE tblBuku SET Stok = Stok + 1 ... disini

            MsgBox("Pengembalian Berhasil Disimpan!", MsgBoxStyle.Information)
            Kosongkan()

        Catch ex As Exception
            MsgBox("Gagal Menyimpan: " & ex.Message)
        End Try
    End Sub

    Sub Kosongkan()
        txtIDPinjam.Clear()
        txtNama.Clear()
        txtJudul.Clear()
        txtTglHarusKembali.Clear()
        txtTelat.Text = ""
        txtDenda.Text = ""
        txtIDPinjam.Focus()
    End Sub


    'TOMBOL BACK / KEMBALI
    Private Sub btnKembali_Click(sender As Object, e As EventArgs) Handles btnKembali.Click
        Me.Close()
    End Sub
End Class