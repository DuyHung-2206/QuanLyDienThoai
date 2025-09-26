<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        btnSanPham = New Button()
        btnKhachHang = New Button()
        btnHoaDon = New Button()
        SuspendLayout()
        ' 
        ' btnSanPham
        ' 
        btnSanPham.Location = New Point(166, 58)
        btnSanPham.Name = "btnSanPham"
        btnSanPham.Size = New Size(224, 50)
        btnSanPham.TabIndex = 0
        btnSanPham.Text = "Sản Phẩm"
        btnSanPham.UseVisualStyleBackColor = True
        ' 
        ' btnKhachHang
        ' 
        btnKhachHang.Location = New Point(166, 149)
        btnKhachHang.Name = "btnKhachHang"
        btnKhachHang.Size = New Size(224, 50)
        btnKhachHang.TabIndex = 1
        btnKhachHang.Text = "Khách Hàng"
        btnKhachHang.UseVisualStyleBackColor = True
        ' 
        ' btnHoaDon
        ' 
        btnHoaDon.Location = New Point(166, 239)
        btnHoaDon.Name = "btnHoaDon"
        btnHoaDon.Size = New Size(224, 50)
        btnHoaDon.TabIndex = 2
        btnHoaDon.Text = "Hóa Đơn"
        btnHoaDon.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(584, 342)
        Controls.Add(btnHoaDon)
        Controls.Add(btnKhachHang)
        Controls.Add(btnSanPham)
        Name = "Form1"
        Text = "Menu Chính"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnSanPham As Button
    Friend WithEvents btnKhachHang As Button
    Friend WithEvents btnHoaDon As Button

End Class
