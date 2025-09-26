Public Class Form1
    Private Sub btnSanPham_Click(sender As Object, e As EventArgs) Handles btnSanPham.Click
        Dim f As New frmSanPham()
        f.ShowDialog()
    End Sub

    Private Sub btnKhachHang_Click(sender As Object, e As EventArgs) Handles btnKhachHang.Click
        Dim f As New frmKhachhang()
        f.ShowDialog()
    End Sub

    Private Sub btnHoaDon_Click(sender As Object, e As EventArgs) Handles btnHoaDon.Click
        Dim f As New frmBanHang()
        f.ShowDialog()
    End Sub
End Class

