<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSanPham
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
        dgvSanPham = New DataGridView()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        txtMaSP = New TextBox()
        cboTenSP = New ComboBox()
        cboHangSX = New ComboBox()
        cboNamSX = New ComboBox()
        cboTinhTrang = New ComboBox()
        numGiaNhap = New NumericUpDown()
        numGiaBan = New NumericUpDown()
        btnThem = New Button()
        btnSua = New Button()
        btnXoa = New Button()
        btnHienThi = New Button()
        CType(dgvSanPham, ComponentModel.ISupportInitialize).BeginInit()
        CType(numGiaNhap, ComponentModel.ISupportInitialize).BeginInit()
        CType(numGiaBan, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvSanPham
        ' 
        dgvSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvSanPham.Location = New Point(12, 361)
        dgvSanPham.Name = "dgvSanPham"
        dgvSanPham.RowHeadersWidth = 51
        dgvSanPham.Size = New Size(776, 183)
        dgvSanPham.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(117, 238)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 20)
        Label1.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(115, 294)
        Label2.Name = "Label2"
        Label2.Size = New Size(0, 20)
        Label2.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(29, 44)
        Label3.Name = "Label3"
        Label3.Size = New Size(50, 20)
        Label3.TabIndex = 5
        Label3.Text = "Mã SP"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(29, 99)
        Label4.Name = "Label4"
        Label4.Size = New Size(52, 20)
        Label4.TabIndex = 6
        Label4.Text = "Tên SP"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(31, 146)
        Label5.Name = "Label5"
        Label5.Size = New Size(66, 20)
        Label5.TabIndex = 7
        Label5.Text = "Hãng SX"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(31, 196)
        Label6.Name = "Label6"
        Label6.Size = New Size(62, 20)
        Label6.TabIndex = 8
        Label6.Text = "Năm SX"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(396, 41)
        Label7.Name = "Label7"
        Label7.Size = New Size(71, 20)
        Label7.TabIndex = 9
        Label7.Text = "Giá Nhập"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(396, 91)
        Label8.Name = "Label8"
        Label8.Size = New Size(64, 20)
        Label8.TabIndex = 10
        Label8.Text = "Giá bán "
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(396, 138)
        Label9.Name = "Label9"
        Label9.Size = New Size(78, 20)
        Label9.TabIndex = 11
        Label9.Text = "Tình Trạng"
        ' 
        ' txtMaSP
        ' 
        txtMaSP.Location = New Point(110, 41)
        txtMaSP.Name = "txtMaSP"
        txtMaSP.ReadOnly = True
        txtMaSP.Size = New Size(93, 27)
        txtMaSP.TabIndex = 12
        ' 
        ' cboTenSP
        ' 
        cboTenSP.FormattingEnabled = True
        cboTenSP.Location = New Point(110, 91)
        cboTenSP.Name = "cboTenSP"
        cboTenSP.Size = New Size(131, 28)
        cboTenSP.TabIndex = 13
        ' 
        ' cboHangSX
        ' 
        cboHangSX.FormattingEnabled = True
        cboHangSX.Location = New Point(110, 138)
        cboHangSX.Name = "cboHangSX"
        cboHangSX.Size = New Size(135, 28)
        cboHangSX.TabIndex = 14
        ' 
        ' cboNamSX
        ' 
        cboNamSX.FormattingEnabled = True
        cboNamSX.Location = New Point(109, 188)
        cboNamSX.Name = "cboNamSX"
        cboNamSX.Size = New Size(139, 28)
        cboNamSX.TabIndex = 15
        ' 
        ' cboTinhTrang
        ' 
        cboTinhTrang.FormattingEnabled = True
        cboTinhTrang.Location = New Point(511, 135)
        cboTinhTrang.Name = "cboTinhTrang"
        cboTinhTrang.Size = New Size(158, 28)
        cboTinhTrang.TabIndex = 16
        ' 
        ' numGiaNhap
        ' 
        numGiaNhap.Location = New Point(511, 37)
        numGiaNhap.Name = "numGiaNhap"
        numGiaNhap.Size = New Size(158, 27)
        numGiaNhap.TabIndex = 17
        ' 
        ' numGiaBan
        ' 
        numGiaBan.Location = New Point(511, 84)
        numGiaBan.Name = "numGiaBan"
        numGiaBan.Size = New Size(158, 27)
        numGiaBan.TabIndex = 18
        ' 
        ' btnThem
        ' 
        btnThem.Location = New Point(113, 268)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(99, 47)
        btnThem.TabIndex = 19
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = True
        ' 
        ' btnSua
        ' 
        btnSua.Location = New Point(262, 268)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(93, 47)
        btnSua.TabIndex = 20
        btnSua.Text = "Sửa"
        btnSua.UseVisualStyleBackColor = True
        ' 
        ' btnXoa
        ' 
        btnXoa.Location = New Point(420, 268)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(90, 47)
        btnXoa.TabIndex = 21
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = True
        ' 
        ' btnHienThi
        ' 
        btnHienThi.Location = New Point(570, 268)
        btnHienThi.Name = "btnHienThi"
        btnHienThi.Size = New Size(99, 47)
        btnHienThi.TabIndex = 22
        btnHienThi.Text = "Hiển Thị"
        btnHienThi.UseVisualStyleBackColor = True
        ' 
        ' frmSanPham
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 556)
        Controls.Add(btnHienThi)
        Controls.Add(btnXoa)
        Controls.Add(btnSua)
        Controls.Add(btnThem)
        Controls.Add(numGiaBan)
        Controls.Add(numGiaNhap)
        Controls.Add(cboTinhTrang)
        Controls.Add(cboNamSX)
        Controls.Add(cboHangSX)
        Controls.Add(cboTenSP)
        Controls.Add(txtMaSP)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(dgvSanPham)
        Name = "frmSanPham"
        Text = "Sản Phẩm"
        CType(dgvSanPham, ComponentModel.ISupportInitialize).EndInit()
        CType(numGiaNhap, ComponentModel.ISupportInitialize).EndInit()
        CType(numGiaBan, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvSanPham As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtMaSP As TextBox
    Friend WithEvents cboTenSP As ComboBox
    Friend WithEvents cboHangSX As ComboBox
    Friend WithEvents cboNamSX As ComboBox
    Friend WithEvents cboTinhTrang As ComboBox
    Friend WithEvents numGiaNhap As NumericUpDown
    Friend WithEvents numGiaBan As NumericUpDown
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnHienThi As Button
End Class
