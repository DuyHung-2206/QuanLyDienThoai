Imports System.Data.SqlClient

Public Class frmSanPham
    Private connectionString As String = "Server=.\SQLEXPRESS;Database=quanlydienthoai3;Trusted_Connection=True;"

    ' Khi load form
    Private Sub frmSanPham_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadComboBoxData()
        LoadSanPham()
    End Sub

    ' 📌 Load dữ liệu cho các ComboBox
    Private Sub LoadComboBoxData()
        ' Tên điện thoại
        cboTenSP.Items.Clear()
        cboTenSP.Items.AddRange({"iPhone 14", "Galaxy S23", "Xiaomi 13", "OPPO Reno8", "Vivo V25", "Realme C55"})

        ' Hãng sản xuất
        cboHangSX.Items.Clear()
        cboHangSX.Items.AddRange({"Apple", "Samsung", "Xiaomi", "OPPO", "Vivo", "Realme"})

        ' Năm sản xuất
        cboNamSX.Items.Clear()
        For y As Integer = 2020 To DateTime.Now.Year
            cboNamSX.Items.Add(y)
        Next

        ' Tình trạng
        cboTinhTrang.Items.Clear()
        cboTinhTrang.Items.AddRange({"Còn hàng", "Hết hàng", "Ngừng kinh doanh"})
    End Sub

    ' 📋 Hiển thị danh sách sản phẩm
    Private Sub LoadSanPham()
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "SELECT * FROM DienThoai"
            Dim adapter As New SqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            dgvSanPham.DataSource = dt
        End Using
    End Sub

    ' ➕ Thêm sản phẩm
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "INSERT INTO DienThoai (MaDT, TenDT, HangSX, NamSX, GiaNhap, GiaBan, TinhTrang)
                                   VALUES (@MaDT, @TenDT, @HangSX, @NamSX, @GiaNhap, @GiaBan, @TinhTrang)"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@MaDT", txtMaSP.Text)
            cmd.Parameters.AddWithValue("@TenDT", cboTenSP.Text)
            cmd.Parameters.AddWithValue("@HangSX", cboHangSX.Text)
            cmd.Parameters.AddWithValue("@NamSX", cboNamSX.Text)
            cmd.Parameters.AddWithValue("@GiaNhap", numGiaNhap.Value)
            cmd.Parameters.AddWithValue("@GiaBan", numGiaBan.Value)
            cmd.Parameters.AddWithValue("@TinhTrang", cboTinhTrang.Text)

            conn.Open()
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("✅ Thêm sản phẩm thành công!")
        LoadSanPham()
    End Sub

    ' ✏️ Sửa sản phẩm
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "UPDATE DienThoai 
                                   SET TenDT=@TenDT, HangSX=@HangSX, NamSX=@NamSX, GiaNhap=@GiaNhap, GiaBan=@GiaBan, TinhTrang=@TinhTrang
                                   WHERE MaDT=@MaDT"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@MaDT", txtMaSP.Text)
            cmd.Parameters.AddWithValue("@TenDT", cboTenSP.Text)
            cmd.Parameters.AddWithValue("@HangSX", cboHangSX.Text)
            cmd.Parameters.AddWithValue("@NamSX", cboNamSX.Text)
            cmd.Parameters.AddWithValue("@GiaNhap", numGiaNhap.Value)
            cmd.Parameters.AddWithValue("@GiaBan", numGiaBan.Value)
            cmd.Parameters.AddWithValue("@TinhTrang", cboTinhTrang.Text)

            conn.Open()
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("✅ Sửa sản phẩm thành công!")
        LoadSanPham()
    End Sub

    ' ❌ Xóa sản phẩm
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "DELETE FROM DienThoai WHERE MaDT=@MaDT"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@MaDT", txtMaSP.Text)

            conn.Open()
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("✅ Xóa sản phẩm thành công!")
        LoadSanPham()
    End Sub

    ' 📋 Hiển thị danh sách
    Private Sub btnHienThi_Click(sender As Object, e As EventArgs) Handles btnHienThi.Click
        LoadSanPham()
    End Sub
End Class
