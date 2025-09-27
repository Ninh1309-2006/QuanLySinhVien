Imports System.Data.SqlClient
Public Class formSV
    Private Sub formSV_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub LoadData()
        KetNoi()
        Dim sql As String = "SELECT * FROM SinhVien"
        Dim da As New SqlDataAdapter(sql, conn)
        Dim dt As New DataTable
        da.Fill(dt)
        Dgv_SV.DataSource = dt
        DongKetNoi()
    End Sub

    Private Sub bt_Them_Click(sender As Object, e As EventArgs) Handles Bt_ThemSV.Click
        KetNoi()
        Dim sql As String = "INSERT INTO SinhVien VALUES(@MaSV,@HoTen,@NgaySinh,@Lop)"
        Dim cmd As New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaSV", txt_maSV.Text)
        cmd.Parameters.AddWithValue("@HoTen", Txt_Hoten.Text)
        cmd.Parameters.AddWithValue("@NgaySinh", Dtp_Ngaysinh.Value)
        cmd.Parameters.AddWithValue("@Lop", Txt_Lop.Text)
        cmd.ExecuteNonQuery()
        DongKetNoi()
        LoadData()
    End Sub

    Private Sub bt_Sua_Click(sender As Object, e As EventArgs) Handles Bt_SuaSV.Click
        KetNoi()
        Dim sql As String = "UPDATE SinhVien SET HoTen=@HoTen, NgaySinh=@NgaySinh, Lop=@Lop WHERE MaSV=@MaSV"
        Dim cmd As New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaSV", txt_maSV.Text)
        cmd.Parameters.AddWithValue("@HoTen", Txt_Hoten.Text)
        cmd.Parameters.AddWithValue("@NgaySinh", Dtp_Ngaysinh.Value)
        cmd.Parameters.AddWithValue("@Lop", Txt_Lop.Text)
        cmd.ExecuteNonQuery()
        DongKetNoi()
        LoadData()
    End Sub

    Private Sub bt_XoaSV_Click(sender As Object, e As EventArgs) Handles Bt_XoaSV.Click
        KetNoi()
        Dim sql As String = "DELETE FROM SinhVien WHERE MaSV=@MaSV"
        Dim cmd As New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaSV", txt_maSV.Text)
        cmd.ExecuteNonQuery()
        DongKetNoi()
        LoadData()
    End Sub

    Private Sub bt_TKSV_Click(sender As Object, e As EventArgs) Handles Bt_TKSV.Click
        KetNoi()
        Dim sql As String = "SELECT * FROM SinhVien WHERE HoTen LIKE '%' + @HoTen + '%'"
        Dim da As New SqlDataAdapter(sql, conn)
        da.SelectCommand.Parameters.AddWithValue("@HoTen", Txt_Hoten.Text)
        Dim dt As New DataTable
        da.Fill(dt)
        Dgv_SV.DataSource = dt
        DongKetNoi()
    End Sub
End Class