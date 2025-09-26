<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBanHang
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtMaHD = New TextBox()
        dtpNgay = New DateTimePicker()
        cboKhachHang = New ComboBox()
        cboSanPham = New ComboBox()
        Label5 = New Label()
        numsoLuong = New NumericUpDown()
        Label6 = New Label()
        lblThanhTien = New Label()
        dgvBanHang = New DataGridView()
        btnThem = New Button()
        btnSua = New Button()
        btnXoa = New Button()
        btnHienThi = New Button()
        CType(numsoLuong, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvBanHang, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(27, 64)
        Label1.Name = "Label1"
        Label1.Size = New Size(56, 20)
        Label1.TabIndex = 0
        Label1.Text = "Mã HD"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(362, 68)
        Label2.Name = "Label2"
        Label2.Size = New Size(73, 20)
        Label2.TabIndex = 1
        Label2.Text = "Ngày Bán"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(75, 155)
        Label3.Name = "Label3"
        Label3.Size = New Size(89, 20)
        Label3.TabIndex = 2
        Label3.Text = "Khách Hàng"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(75, 229)
        Label4.Name = "Label4"
        Label4.Size = New Size(74, 20)
        Label4.TabIndex = 3
        Label4.Text = "Sản Phẩm"
        ' 
        ' txtMaHD
        ' 
        txtMaHD.Location = New Point(111, 61)
        txtMaHD.Name = "txtMaHD"
        txtMaHD.Size = New Size(111, 27)
        txtMaHD.TabIndex = 4
        ' 
        ' dtpNgay
        ' 
        dtpNgay.Location = New Point(442, 64)
        dtpNgay.Name = "dtpNgay"
        dtpNgay.Size = New Size(232, 27)
        dtpNgay.TabIndex = 5
        ' 
        ' cboKhachHang
        ' 
        cboKhachHang.FormattingEnabled = True
        cboKhachHang.Location = New Point(197, 147)
        cboKhachHang.Name = "cboKhachHang"
        cboKhachHang.Size = New Size(233, 28)
        cboKhachHang.TabIndex = 6
        ' 
        ' cboSanPham
        ' 
        cboSanPham.FormattingEnabled = True
        cboSanPham.Location = New Point(197, 221)
        cboSanPham.Name = "cboSanPham"
        cboSanPham.Size = New Size(237, 28)
        cboSanPham.TabIndex = 7
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(39, 290)
        Label5.Name = "Label5"
        Label5.Size = New Size(72, 20)
        Label5.TabIndex = 8
        Label5.Text = "Số Lượng"
        ' 
        ' numsoLuong
        ' 
        numsoLuong.Location = New Point(129, 290)
        numsoLuong.Name = "numsoLuong"
        numsoLuong.Size = New Size(127, 27)
        numsoLuong.TabIndex = 9
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(389, 297)
        Label6.Name = "Label6"
        Label6.Size = New Size(81, 20)
        Label6.TabIndex = 10
        Label6.Text = "Thành Tiền"
        ' 
        ' lblThanhTien
        ' 
        lblThanhTien.AutoSize = True
        lblThanhTien.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblThanhTien.ForeColor = Color.Red
        lblThanhTien.Location = New Point(489, 297)
        lblThanhTien.Name = "lblThanhTien"
        lblThanhTien.Size = New Size(0, 20)
        lblThanhTien.TabIndex = 11
        ' 
        ' dgvBanHang
        ' 
        dgvBanHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBanHang.Location = New Point(7, 418)
        dgvBanHang.Name = "dgvBanHang"
        dgvBanHang.RowHeadersWidth = 51
        dgvBanHang.Size = New Size(789, 102)
        dgvBanHang.TabIndex = 12
        ' 
        ' btnThem
        ' 
        btnThem.Location = New Point(61, 339)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(63, 49)
        btnThem.TabIndex = 14
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = True
        ' 
        ' btnSua
        ' 
        btnSua.Location = New Point(210, 339)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(92, 54)
        btnSua.TabIndex = 15
        btnSua.Text = "Sửa"
        btnSua.UseVisualStyleBackColor = True
        ' 
        ' btnXoa
        ' 
        btnXoa.Location = New Point(382, 344)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(92, 47)
        btnXoa.TabIndex = 16
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = True
        ' 
        ' btnHienThi
        ' 
        btnHienThi.Location = New Point(543, 336)
        btnHienThi.Name = "btnHienThi"
        btnHienThi.Size = New Size(94, 52)
        btnHienThi.TabIndex = 17
        btnHienThi.Text = "Hiển Thị"
        btnHienThi.UseVisualStyleBackColor = True
        ' 
        ' frmBanHang
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 532)
        Controls.Add(btnHienThi)
        Controls.Add(btnXoa)
        Controls.Add(btnSua)
        Controls.Add(btnThem)
        Controls.Add(dgvBanHang)
        Controls.Add(lblThanhTien)
        Controls.Add(Label6)
        Controls.Add(numsoLuong)
        Controls.Add(Label5)
        Controls.Add(cboSanPham)
        Controls.Add(cboKhachHang)
        Controls.Add(dtpNgay)
        Controls.Add(txtMaHD)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmBanHang"
        Text = "Hóa Đơn"
        CType(numsoLuong, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvBanHang, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtMaHD As TextBox
    Friend WithEvents dtpNgay As DateTimePicker
    Friend WithEvents cboKhachHang As ComboBox
    Friend WithEvents cboSanPham As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents numsoLuong As NumericUpDown
    Friend WithEvents Label6 As Label
    Friend WithEvents lblThanhTien As Label
    Friend WithEvents dgvBanHang As DataGridView
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnHienThi As Button
End Class
