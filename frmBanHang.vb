Imports System.Data
Imports System.Data.SqlClient

Public Class frmBanHang
    ' Sửa chuỗi kết nối nếu cần (server/database)
    Private connectionString As String = "Server=.\SQLEXPRESS;Database=quanlydienthoai3;Trusted_Connection=True;"

    ' Khi form load
    Private Sub frmBanHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtMaHD.ReadOnly = True
        dtpNgay.Value = DateTime.Today
        numSoLuong.Minimum = 1
        numSoLuong.Maximum = 1000

        LoadDienThoai()        ' nạp combobox sản phẩm (TenDT, Value = MaDT)
        lblThanhTien.Text = "0"
        dgvBanHang.Visible = False
    End Sub

    ' Nạp danh sách DienThoai vào cboSanPham
    Private Sub LoadDienThoai()
        Try
            Using conn As New SqlConnection(connectionString)
                Dim sql As String = "SELECT MaDT, TenDT, GiaBan FROM DienThoai"
                Dim da As New SqlDataAdapter(sql, conn)
                Dim dt As New DataTable()
                da.Fill(dt)

                cboSanPham.DataSource = dt
                cboSanPham.DisplayMember = "TenDT"
                cboSanPham.ValueMember = "MaDT"
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi nạp danh sách điện thoại: " & ex.Message)
        End Try
    End Sub

    ' Lấy Giá bán của sản phẩm hiện chọn (trong DataSource của combo)
    Private Function GetGiaBanBySelectedProduct() As Decimal
        If cboSanPham.SelectedItem Is Nothing Then Return 0D
        Dim drv As DataRowView = CType(cboSanPham.SelectedItem, DataRowView)
        If drv("GiaBan") Is DBNull.Value Then Return 0D
        Return Convert.ToDecimal(drv("GiaBan"))
    End Function

    ' Cập nhật Thành Tiền khi chọn sp hoặc thay đổi số lượng
    Private Sub UpdateThanhTien() Handles cboSanPham.SelectedIndexChanged, numSoLuong.ValueChanged
        Try
            Dim gia As Decimal = GetGiaBanBySelectedProduct()
            Dim sl As Integer = Convert.ToInt32(numSoLuong.Value)
            Dim thanhTien As Decimal = gia * sl
            lblThanhTien.Text = thanhTien.ToString("N0") & " VND"
        Catch ex As Exception
            lblThanhTien.Text = "0"
        End Try
    End Sub

    ' Sinh mã HD tự động (HD01, HD02, ...)
    Private Function TaoMaHD() As String
        Dim newID As String = "HD01"
        Try
            Using conn As New SqlConnection(connectionString)
                Dim sql As String = "SELECT TOP 1 MaHD FROM BanHang WHERE MaHD LIKE 'HD%' ORDER BY MaHD DESC"
                Using cmd As New SqlCommand(sql, conn)
                    conn.Open()
                    Dim res = cmd.ExecuteScalar()
                    conn.Close()
                    If res IsNot Nothing Then
                        Dim lastID As String = res.ToString()
                        Dim numPart As Integer = 0
                        If lastID.Length > 2 AndAlso Integer.TryParse(lastID.Substring(2), numPart) Then
                            numPart += 1
                            newID = "HD" & numPart.ToString("D2")
                        End If
                    End If
                End Using
            End Using
        Catch
            ' fallback newID = "HD01"
        End Try
        Return newID
    End Function

    ' Nút Thêm: lưu 1 bản ghi vào BanHang
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        If cboSanPham.SelectedValue Is Nothing Then
            MessageBox.Show("Vui lòng chọn sản phẩm.")
            Return
        End If

        Dim maHD As String = TaoMaHD()
        Dim maDT As String = cboSanPham.SelectedValue.ToString()
        Dim ngayBan As Date = dtpNgay.Value.Date
        Dim soLuong As Integer = Convert.ToInt32(numSoLuong.Value)

        Try
            Using conn As New SqlConnection(connectionString)
                Dim sql As String = "INSERT INTO BanHang(MaHD, MaDT, NgayBan, SoLuong) VALUES(@MaHD, @MaDT, @NgayBan, @SoLuong)"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaHD", maHD)
                    cmd.Parameters.AddWithValue("@MaDT", maDT)
                    cmd.Parameters.AddWithValue("@NgayBan", ngayBan)
                    cmd.Parameters.AddWithValue("@SoLuong", soLuong)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                    conn.Close()
                End Using
            End Using

            txtMaHD.Text = maHD
            MessageBox.Show("Thêm bán hàng thành công! Mã: " & maHD)
            LoadBanHang()        ' cập nhật lưới nếu muốn
            dgvBanHang.Visible = True
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm bán hàng: " & ex.Message)
        End Try
    End Sub

    ' Nút Hiển Thị: load danh sách BanHang (kèm tên DT và thành tiền)
    Private Sub btnHienThi_Click(sender As Object, e As EventArgs) Handles btnHienThi.Click
        LoadBanHang()
        dgvBanHang.Visible = True
    End Sub

    Private Sub LoadBanHang()
        Try
            Using conn As New SqlConnection(connectionString)
                Dim sql As String =
                    "SELECT bh.MaHD, bh.NgayBan, bh.MaDT, dt.TenDT, bh.SoLuong, (bh.SoLuong * dt.GiaBan) AS ThanhTien " &
                    "FROM BanHang bh LEFT JOIN DienThoai dt ON bh.MaDT = dt.MaDT " &
                    "ORDER BY bh.NgayBan DESC, bh.MaHD DESC"
                Dim da As New SqlDataAdapter(sql, conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgvBanHang.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải danh sách bán hàng: " & ex.Message)
        End Try
    End Sub

    ' Nút Xóa: xóa bản ghi BanHang theo MaHD (hoặc dòng đang chọn)
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Dim maHD As String = txtMaHD.Text.Trim()
        If String.IsNullOrEmpty(maHD) AndAlso dgvBanHang.CurrentRow IsNot Nothing Then
            If dgvBanHang.CurrentRow.Cells("MaHD").Value IsNot Nothing Then
                maHD = dgvBanHang.CurrentRow.Cells("MaHD").Value.ToString()
            End If
        End If

        If String.IsNullOrEmpty(maHD) Then
            MessageBox.Show("Vui lòng chọn mã hóa đơn để xóa.")
            Return
        End If

        If MessageBox.Show("Bạn có chắc muốn xóa " & maHD & "?", "Xác nhận", MessageBoxButtons.YesNo) <> DialogResult.Yes Then
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                Dim sql As String = "DELETE FROM BanHang WHERE MaHD = @MaHD"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaHD", maHD)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                    conn.Close()
                End Using
            End Using

            MessageBox.Show("Xóa thành công.")
            LoadBanHang()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa: " & ex.Message)
        End Try
    End Sub

    ' Khi click 1 dòng trên dgv -> đổ ngược lên form (để sửa/xóa)
    Private Sub dgvBanHang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBanHang.CellClick
        If e.RowIndex < 0 Then Return
        Try
            Dim row As DataGridViewRow = dgvBanHang.Rows(e.RowIndex)
            txtMaHD.Text = If(row.Cells("MaHD").Value IsNot Nothing, row.Cells("MaHD").Value.ToString(), "")
            If row.Cells("NgayBan").Value IsNot Nothing Then
                dtpNgay.Value = Convert.ToDateTime(row.Cells("NgayBan").Value)
            End If
            If row.Cells("MaDT").Value IsNot Nothing Then
                Try
                    cboSanPham.SelectedValue = row.Cells("MaDT").Value.ToString()
                Catch
                    ' ignore nếu không thể set SelectedValue
                End Try
            End If
            If row.Cells("SoLuong").Value IsNot Nothing Then
                numSoLuong.Value = Convert.ToDecimal(row.Cells("SoLuong").Value)
            End If
        Catch ex As Exception
            ' ignore
        End Try
    End Sub
End Class
