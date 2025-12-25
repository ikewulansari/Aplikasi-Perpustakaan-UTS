Public Class FormMenuUtama

    '1. TOMBOL ANGGOTA
    Private Sub btnAnggota_Click(sender As Object, e As EventArgs) Handles btnAnggota.Click
        Me.Hide()                   ' Sembunyikan Menu Utama
        FormAnggota.ShowDialog()    ' Buka Form Anggota
        Me.Show()                   ' Munculkan lagi setelah Form Anggota ditutup
    End Sub

    '2. TOMBOL PEMINJAMAN
    Private Sub btnPeminjaman_Click(sender As Object, e As EventArgs) Handles btnPeminjaman.Click
        Me.Hide()
        FormPeminjaman.ShowDialog()
        Me.Show()
    End Sub

    '3. TOMBOL BUKU
    Private Sub btnBuku_Click(sender As Object, e As EventArgs) Handles btnBUKU.Click
        Me.Hide()
        FormBuku.ShowDialog()
        Me.Show()
    End Sub

    '4. TOMBOL PENGEMBALIAN
    Private Sub btnPengembalian_Click(sender As Object, e As EventArgs) Handles btnPengembalian.Click
        Me.Hide()
        FormPengembalian.ShowDialog()
        Me.Show()
    End Sub

    '5. TOMBOL KELUAR (LOGOUT)
    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        ' Konfirmasi sebelum keluar
        Dim yakin As Integer = MsgBox("Apakah Anda yakin ingin Logout?", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Konfirmasi")

        If yakin = vbYes Then
            Me.Hide()       ' Tutup Menu Utama
            Form1.Show()    ' Kembali ke Halaman Login
            ' Atau gunakan Application.Exit() jika ingin menutup aplikasi total
        End If
    End Sub

End Class