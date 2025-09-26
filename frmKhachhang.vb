Imports System.Data
Imports System.Data.SqlClient

Public Class frmKhachHang

    ' === CHỈNH Ở ĐÂY NẾU CẦN ===
    Private connectionString As String = "Server=.\SQLEXPRESS;Database=quanlydienthoai3;Trusted_Connection=True;"
    ' ===========================

    ' Khi form mở
    Private Sub frmKhachHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtMaKH.ReadOnly = True
        dgvKhachHang.Visible = False     ' ẩn DataGridView lúc mở (hiện khi bấm Hiển Thị)
        LoadDataToCombosIfAny()          ' (nếu bạn có combobox phụ, để mở rộng)
    End Sub

    ' (Hàm placeholder nếu cần nạp dữ liệu cho combo khác)
    Private Sub LoadDataToCombosIfAny()
        ' hiện tại KH không cần combo, giữ như placeholder
    End Sub

    ' ================== Load danh sách khách hàng ==================
    Private Sub LoadKhachHang()
        Try
            Using conn As New SqlConnection(connectionString)
                Dim sql As String = "SELECT MaKH, TenKH, DiaChi, DienThoai FROM KhachHang ORDER BY MaKH"
                Dim da As New SqlDataAdapter(sql, conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgvKhachHang.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi load danh sách khách hàng: " & ex.Message)
        End Try
    End Sub

    Private Sub btnHienThi_Click(sender As Object, e As EventArgs) Handles btnHienThi.Click
        LoadKhachHang()
        dgvKhachHang.Visible = True
    End Sub

    ' ================== Sinh mã KH tự động ==================
    Private Function TaoMaKH() As String
        Dim newID As String = "KH01"
        Try
            Using conn As New SqlConnection(connectionString)
                Dim sql As String = "SELECT TOP 1 MaKH FROM KhachHang WHERE MaKH LIKE 'KH%' ORDER BY MaKH DESC"
                Using cmd As New SqlCommand(sql, conn)
                    conn.Open()
                    Dim res = cmd.ExecuteScalar()
                    conn.Close()
                    If res IsNot Nothing Then
                        Dim lastID As String = res.ToString() ' ví dụ "KH05"
                        Dim numPart As Integer = 0
                        If lastID.Length > 2 Then Integer.TryParse(lastID.Substring(2), numPart)
                        newID = "KH" & (numPart + 1).ToString("D2") ' KH06
                    End If
                End Using
            End Using
        Catch ex As Exception
            ' nếu lỗi, trả về mặc định KH01
        End Try
        Return newID
    End Function

    ' ================== Thêm khách hàng ==================
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        ' Validate cơ bản
        If String.IsNullOrWhiteSpace(txtTenKH.Text) Then
            MessageBox.Show("Vui lòng nhập tên khách hàng.")
            txtTenKH.Focus()
            Return
        End If

        Dim ma As String = TaoMaKH()
        txtMaKH.Text = ma ' hiển thị mã tự sinh

        Try
            Using conn As New SqlConnection(connectionString)
                Dim sql As String = "INSERT INTO KhachHang(MaKH, TenKH, DiaChi, DienThoai) VALUES(@MaKH, @TenKH, @DiaChi, @DienThoai)"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaKH", ma)
                    cmd.Parameters.AddWithValue("@TenKH", txtTenKH.Text.Trim())
                    cmd.Parameters.AddWithValue("@DiaChi", If(String.IsNullOrWhiteSpace(txtDiaChi.Text), DBNull.Value, txtDiaChi.Text.Trim()))
                    cmd.Parameters.AddWithValue("@DienThoai", If(String.IsNullOrWhiteSpace(txtDienThoai.Text), DBNull.Value, txtDienThoai.Text.Trim()))

                    conn.Open()
                    cmd.ExecuteNonQuery()
                    conn.Close()
                End Using
            End Using

            MessageBox.Show("Thêm khách hàng thành công: " & ma)
            LoadKhachHang()
            dgvKhachHang.Visible = True
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm khách hàng: " & ex.Message)
        End Try
    End Sub

    ' ================== Sửa khách hàng ==================
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If String.IsNullOrWhiteSpace(txtMaKH.Text) Then
            MessageBox.Show("Vui lòng chọn khách hàng để sửa (double-click hoặc chọn hàng).")
            Return
        End If

        If String.IsNullOrWhiteSpace(txtTenKH.Text) Then
            MessageBox.Show("Tên khách hàng không được để trống.")
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                Dim sql As String = "UPDATE KhachHang SET TenKH=@TenKH, DiaChi=@DiaChi, DienThoai=@DienThoai WHERE MaKH=@MaKH"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text.Trim())
                    cmd.Parameters.AddWithValue("@TenKH", txtTenKH.Text.Trim())
                    cmd.Parameters.AddWithValue("@DiaChi", If(String.IsNullOrWhiteSpace(txtDiaChi.Text), DBNull.Value, txtDiaChi.Text.Trim()))
                    cmd.Parameters.AddWithValue("@DienThoai", If(String.IsNullOrWhiteSpace(txtDienThoai.Text), DBNull.Value, txtDienThoai.Text.Trim()))

                    conn.Open()
                    cmd.ExecuteNonQuery()
                    conn.Close()
                End Using
            End Using

            MessageBox.Show("Cập nhật khách hàng thành công.")
            LoadKhachHang()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi cập nhật khách hàng: " & ex.Message)
        End Try
    End Sub

    ' ================== Xóa khách hàng ==================
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If String.IsNullOrWhiteSpace(txtMaKH.Text) Then
            MessageBox.Show("Vui lòng chọn khách hàng để xóa.")
            Return
        End If

        If MessageBox.Show("Bạn có chắc muốn xóa khách hàng " & txtMaKH.Text & " ?", "Xác nhận", MessageBoxButtons.YesNo) <> DialogResult.Yes Then
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                Dim sql As String = "DELETE FROM KhachHang WHERE MaKH=@MaKH"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text.Trim())
                    conn.Open()
                    cmd.ExecuteNonQuery()
                    conn.Close()
                End Using
            End Using

            MessageBox.Show("Xóa khách hàng thành công.")
            LoadKhachHang()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa khách hàng: " & ex.Message)
        End Try
    End Sub

    ' ================== Khi click 1 dòng trên DataGridView => đổ dữ liệu lên form ==================
    Private Sub dgvKhachHang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKhachHang.CellClick
        If e.RowIndex < 0 Then Return
        Try
            Dim row As DataGridViewRow = dgvKhachHang.Rows(e.RowIndex)
            txtMaKH.Text = row.Cells("MaKH").Value.ToString()
            txtTenKH.Text = If(row.Cells("TenKH").Value IsNot Nothing, row.Cells("TenKH").Value.ToString(), "")
            txtDiaChi.Text = If(row.Cells("DiaChi").Value IsNot Nothing, row.Cells("DiaChi").Value.ToString(), "")
            txtDienThoai.Text = If(row.Cells("DienThoai").Value IsNot Nothing, row.Cells("DienThoai").Value.ToString(), "")
        Catch ex As Exception
            ' ignore
        End Try
    End Sub

    ' Tùy chọn: double-click hàng cũng fill
    Private Sub dgvKhachHang_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKhachHang.CellDoubleClick
        dgvKhachHang_CellClick(sender, e)
    End Sub

End Class
