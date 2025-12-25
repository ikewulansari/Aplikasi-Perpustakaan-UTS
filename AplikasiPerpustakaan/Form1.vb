Imports System.Data.OleDb

Public Class Form1

    '=== SAAT TOMBOL LOGIN DIKLIK ===
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        '1. Cek apakah kolom kosong
        If txtUsername.Text = "" Or txtPassword.Text = "" Then
            MsgBox("Username dan Password tidak boleh kosong!", MsgBoxStyle.Exclamation, "Peringatan")
            Exit Sub
        End If

        Try
            '2. Buka Koneksi ke Database
            Call Koneksi()

            '3. Cek Username & Password di tabel petugas
            Dim sql As String = "SELECT * FROM tblPetugas WHERE Username='" & txtUsername.Text & "' AND Password='" & txtPassword.Text & "'"
            Cmd = New OleDbCommand(sql, Conn)
            Rd = Cmd.ExecuteReader
            Rd.Read()

            '4. Cek Hasilnya
            If Rd.HasRows Then
                '--- JIKA LOGIN SUKSES ---
                MsgBox("Login Berhasil! Selamat Datang, " & Rd.Item("NamaPetugas"), MsgBoxStyle.Information, "Sukses")

                'Buka Menu Utama
                FormMenuUtama.Show()

                'Sembunyikan Form Login
                Me.Hide()
            Else
                '--- JIKA LOGIN GAGAL ---
                MsgBox("Username atau Password Salah!", MsgBoxStyle.Critical, "Gagal Login")
                txtPassword.Clear()
                txtPassword.Focus()
            End If

            'Tutup Reader
            Rd.Close()

        Catch ex As Exception
            MsgBox("Terjadi Kesalahan Koneksi: " & ex.Message)
        End Try
    End Sub

    '=== (OPSIONAL) AGAR PASSWORD JADI BINTANG (*) ===
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.UseSystemPasswordChar = True
    End Sub

    '=== (OPSIONAL) AGAR BISA TEKAN ENTER UNTUK LOGIN ===
    Private Sub txtPassword_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPassword.KeyPress
        If e.KeyChar = Chr(13) Then '13 adalah kode tombol Enter
            btnLogin.PerformClick()
        End If
    End Sub

End Class