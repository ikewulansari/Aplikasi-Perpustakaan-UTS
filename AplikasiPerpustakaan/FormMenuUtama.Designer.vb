<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormMenuUtama
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnAnggota = New System.Windows.Forms.Button()
        Me.btnPeminjaman = New System.Windows.Forms.Button()
        Me.btnBUKU = New System.Windows.Forms.Button()
        Me.btnPengembalian = New System.Windows.Forms.Button()
        Me.btnKeluar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Bookman Old Style", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(357, 60)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(486, 35)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "MENU UTAMA PERPUSTAKAAN"
        '
        'btnAnggota
        '
        Me.btnAnggota.Font = New System.Drawing.Font("Bookman Old Style", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAnggota.Location = New System.Drawing.Point(310, 142)
        Me.btnAnggota.Name = "btnAnggota"
        Me.btnAnggota.Size = New System.Drawing.Size(226, 43)
        Me.btnAnggota.TabIndex = 2
        Me.btnAnggota.Text = "ANGGOTA"
        Me.btnAnggota.UseVisualStyleBackColor = True
        '
        'btnPeminjaman
        '
        Me.btnPeminjaman.Font = New System.Drawing.Font("Bookman Old Style", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPeminjaman.Location = New System.Drawing.Point(310, 201)
        Me.btnPeminjaman.Name = "btnPeminjaman"
        Me.btnPeminjaman.Size = New System.Drawing.Size(226, 43)
        Me.btnPeminjaman.TabIndex = 3
        Me.btnPeminjaman.Text = "PEMINJAMAN"
        Me.btnPeminjaman.UseVisualStyleBackColor = True
        '
        'btnBUKU
        '
        Me.btnBUKU.Font = New System.Drawing.Font("Bookman Old Style", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBUKU.Location = New System.Drawing.Point(310, 264)
        Me.btnBUKU.Name = "btnBUKU"
        Me.btnBUKU.Size = New System.Drawing.Size(226, 43)
        Me.btnBUKU.TabIndex = 4
        Me.btnBUKU.Text = "BUKU"
        Me.btnBUKU.UseVisualStyleBackColor = True
        '
        'btnPengembalian
        '
        Me.btnPengembalian.Font = New System.Drawing.Font("Bookman Old Style", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPengembalian.Location = New System.Drawing.Point(636, 142)
        Me.btnPengembalian.Name = "btnPengembalian"
        Me.btnPengembalian.Size = New System.Drawing.Size(256, 43)
        Me.btnPengembalian.TabIndex = 5
        Me.btnPengembalian.Text = "PENGEMBALIAN"
        Me.btnPengembalian.UseVisualStyleBackColor = True
        '
        'btnKeluar
        '
        Me.btnKeluar.Font = New System.Drawing.Font("Bookman Old Style", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKeluar.Location = New System.Drawing.Point(636, 201)
        Me.btnKeluar.Name = "btnKeluar"
        Me.btnKeluar.Size = New System.Drawing.Size(256, 43)
        Me.btnKeluar.TabIndex = 6
        Me.btnKeluar.Text = "KELUAR"
        Me.btnKeluar.UseVisualStyleBackColor = True
        '
        'FormMenuUtama
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1200, 692)
        Me.Controls.Add(Me.btnKeluar)
        Me.Controls.Add(Me.btnPengembalian)
        Me.Controls.Add(Me.btnBUKU)
        Me.Controls.Add(Me.btnPeminjaman)
        Me.Controls.Add(Me.btnAnggota)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormMenuUtama"
        Me.Text = "FormMenuUtama"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnAnggota As Button
    Friend WithEvents btnPeminjaman As Button
    Friend WithEvents btnBUKU As Button
    Friend WithEvents btnPengembalian As Button
    Friend WithEvents btnKeluar As Button
End Class
