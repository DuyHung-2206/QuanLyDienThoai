<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmKhachhang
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
        txtMaKH = New TextBox()
        txtTenKH = New TextBox()
        txtDiaChi = New TextBox()
        txtDienThoai = New TextBox()
        btnThem = New Button()
        btnSua = New Button()
        btnXoa = New Button()
        dgvKhachHang = New DataGridView()
        btnHienThi = New Button()
        CType(dgvKhachHang, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(36, 49)
        Label1.Name = "Label1"
        Label1.Size = New Size(114, 20)
        Label1.TabIndex = 0
        Label1.Text = "Mã Khách Hàng"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(36, 119)
        Label2.Name = "Label2"
        Label2.Size = New Size(116, 20)
        Label2.TabIndex = 1
        Label2.Text = "Tên Khách Hàng"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(36, 185)
        Label3.Name = "Label3"
        Label3.Size = New Size(57, 20)
        Label3.TabIndex = 2
        Label3.Text = "Địa Chỉ"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(36, 256)
        Label4.Name = "Label4"
        Label4.Size = New Size(102, 20)
        Label4.TabIndex = 3
        Label4.Text = "Số Điện Thoại"
        ' 
        ' txtMaKH
        ' 
        txtMaKH.Location = New Point(258, 42)
        txtMaKH.Name = "txtMaKH"
        txtMaKH.ReadOnly = True
        txtMaKH.Size = New Size(254, 27)
        txtMaKH.TabIndex = 4
        ' 
        ' txtTenKH
        ' 
        txtTenKH.Location = New Point(258, 112)
        txtTenKH.Name = "txtTenKH"
        txtTenKH.Size = New Size(254, 27)
        txtTenKH.TabIndex = 5
        ' 
        ' txtDiaChi
        ' 
        txtDiaChi.Location = New Point(258, 178)
        txtDiaChi.Name = "txtDiaChi"
        txtDiaChi.Size = New Size(253, 27)
        txtDiaChi.TabIndex = 6
        ' 
        ' txtDienThoai
        ' 
        txtDienThoai.Location = New Point(255, 249)
        txtDienThoai.Name = "txtDienThoai"
        txtDienThoai.Size = New Size(257, 27)
        txtDienThoai.TabIndex = 7
        ' 
        ' btnThem
        ' 
        btnThem.Location = New Point(183, 307)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(78, 50)
        btnThem.TabIndex = 8
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = True
        ' 
        ' btnSua
        ' 
        btnSua.Location = New Point(343, 308)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(78, 50)
        btnSua.TabIndex = 9
        btnSua.Text = "Sửa"
        btnSua.UseVisualStyleBackColor = True
        ' 
        ' btnXoa
        ' 
        btnXoa.Location = New Point(507, 310)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(78, 47)
        btnXoa.TabIndex = 10
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = True
        ' 
        ' dgvKhachHang
        ' 
        dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvKhachHang.Location = New Point(5, 380)
        dgvKhachHang.Name = "dgvKhachHang"
        dgvKhachHang.RowHeadersWidth = 51
        dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvKhachHang.Size = New Size(791, 128)
        dgvKhachHang.TabIndex = 11
        ' 
        ' btnHienThi
        ' 
        btnHienThi.Location = New Point(619, 151)
        btnHienThi.Name = "btnHienThi"
        btnHienThi.Size = New Size(91, 64)
        btnHienThi.TabIndex = 12
        btnHienThi.Text = "Hiển Thị"
        btnHienThi.UseVisualStyleBackColor = True
        ' 
        ' frmKhachHang
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 519)
        Controls.Add(btnHienThi)
        Controls.Add(dgvKhachHang)
        Controls.Add(btnXoa)
        Controls.Add(btnSua)
        Controls.Add(btnThem)
        Controls.Add(txtDienThoai)
        Controls.Add(txtDiaChi)
        Controls.Add(txtTenKH)
        Controls.Add(txtMaKH)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmKhachHang"
        Text = "khách Hàng"
        CType(dgvKhachHang, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtMaKH As TextBox
    Friend WithEvents txtTenKH As TextBox
    Friend WithEvents txtDiaChi As TextBox
    Friend WithEvents txtDienThoai As TextBox
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents dgvKhachHang As DataGridView
    Friend WithEvents btnHienThi As Button
End Class
