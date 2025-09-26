Imports System.Data.SqlClient

Public Class Database
    Public Shared Function GetConnection() As SqlConnection
        ' Sửa chuỗi kết nối cho đúng với SQL Server và database bạn đã tạo
        Dim connStr As String = "Data Source=.\SQLEXPRESS;Initial Catalog=quanlydienthoai3;Integrated Security=True"
        Return New SqlConnection(connStr)
    End Function
End Class
