Imports System.Data.OleDb

Public Class FormBuku

    '1. Prosedur Menampilkan Data ke Grid
    Sub TampilData()
        Call Koneksi()
        Da = New OleDbDataAdapter("SELECT * FROM tblBuku ORDER BY IDBuku DESC", Conn)
        Ds = New DataSet
        Da.Fill(Ds, "tblBuku")
        dgvBuku.DataSource = Ds.Tables("tblBuku")
        dgvBuku.ReadOnly = True 'Agar tabel tidak bisa diedit langsung
    End Sub

    '2. Prosedur Membersihkan TextBox
    Sub Bersihkan()
        txtIDBuku.Clear()
        txtJudul.Clear()
        txtPengarang.Clear()
        txtPenerbit.Clear()
        txtTahun.Clear()
        txtGenre.Clear()
        txtRak.Clear()
        txtStok.Clear()
        txtJudul.Focus()
    End Sub

    '3. Saat Form Dibuka
    Private Sub FormBuku_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()
        Bersihkan()
    End Sub

    '4. Tombol SIMPAN
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtJudul.Text = "" Or txtPengarang.Text = "" Then
            MsgBox("Data Judul dan Pengarang wajib diisi!", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Try
            Call Koneksi()
            Dim sql As String = "INSERT INTO tblBuku (Judul, Pengarang, Penerbit, TahunTerbit, Genre, Kode_Rak, Stok) VALUES ('" & txtJudul.Text & "', '" & txtPengarang.Text & "', '" & txtPenerbit.Text & "', '" & txtTahun.Text & "', '" & txtGenre.Text & "', '" & txtRak.Text & "', '" & txtStok.Text & "')"
            Cmd = New OleDbCommand(sql, Conn)
            Cmd.ExecuteNonQuery()

            MsgBox("Data Buku Berhasil Disimpan!", MsgBoxStyle.Information)
            TampilData()
            Bersihkan()
        Catch ex As Exception
            MsgBox("Gagal Menyimpan: " & ex.Message)
        End Try
    End Sub

    '5. Saat Tabel Diklik (Memindahkan data ke TextBox untuk diedit/hapus)
    Private Sub dgvBuku_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBuku.CellClick
        If e.RowIndex >= 0 Then
            Dim baris As DataGridViewRow = dgvBuku.Rows(e.RowIndex)
            txtIDBuku.Text = baris.Cells("IDBuku").Value.ToString
            txtJudul.Text = baris.Cells("Judul").Value.ToString
            txtPengarang.Text = baris.Cells("Pengarang").Value.ToString
            txtPenerbit.Text = baris.Cells("Penerbit").Value.ToString
            txtTahun.Text = baris.Cells("TahunTerbit").Value.ToString
            txtGenre.Text = baris.Cells("Genre").Value.ToString
            txtRak.Text = baris.Cells("Kode_Rak").Value.ToString
            txtStok.Text = baris.Cells("Stok").Value.ToString
        End If
    End Sub

    '6. Tombol EDIT
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If txtIDBuku.Text = "" Then
            MsgBox("Pilih buku yang akan diedit dari tabel!", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Try
            Call Koneksi()
            Dim sql As String = "UPDATE tblBuku SET Judul='" & txtJudul.Text & "', Pengarang='" & txtPengarang.Text & "', Penerbit='" & txtPenerbit.Text & "', TahunTerbit='" & txtTahun.Text & "', Genre='" & txtGenre.Text & "', Kode_Rak='" & txtRak.Text & "', Stok='" & txtStok.Text & "' WHERE IDBuku=" & txtIDBuku.Text
            Cmd = New OleDbCommand(sql, Conn)
            Cmd.ExecuteNonQuery()

            MsgBox("Data Buku Berhasil Diupdate!", MsgBoxStyle.Information)
            TampilData()
            Bersihkan()
        Catch ex As Exception
            MsgBox("Gagal Edit: " & ex.Message)
        End Try
    End Sub

    '7. Tombol HAPUS
    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If txtIDBuku.Text = "" Then
            MsgBox("Pilih buku yang akan dihapus!", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        If MsgBox("Yakin ingin menghapus buku ini?", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Konfirmasi") = MsgBoxResult.Yes Then
            Try
                Call Koneksi()
                Dim sql As String = "DELETE FROM tblBuku WHERE IDBuku=" & txtIDBuku.Text
                Cmd = New OleDbCommand(sql, Conn)
                Cmd.ExecuteNonQuery()

                MsgBox("Data Buku Berhasil Dihapus!", MsgBoxStyle.Information)
                TampilData()
                Bersihkan()
            Catch ex As Exception
                MsgBox("Gagal Hapus: " & ex.Message)
            End Try
        End If
    End Sub

    '8. Tombol BERSIHKAN / BATAL
    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        Bersihkan()
    End Sub

    'TOMBOL BACK / KEMBALI
    Private Sub btnKembali_Click(sender As Object, e As EventArgs) Handles btnKembali.Click
        Me.Close()
    End Sub

End Class