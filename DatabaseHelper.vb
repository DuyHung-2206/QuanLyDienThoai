Imports System.Data
Imports System.Data.SqlClient
Module DatabaseHelper
    Public connectionString As String = "Data Source=DESKTOP-491H9S6\SQLEXPRESS;Initial Catalog=QuanLyDienThoai;Integrated Security=True"

    Public Function GetDataTable(sql As String) As DataTable
        Dim dt As New DataTable()
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Using da As New SqlDataAdapter(sql, conn)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    Public Sub ExecuteNonQuery(sql As String)
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Using cmd As New SqlCommand(sql, conn)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Module
