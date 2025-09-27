Imports System.Data.SqlClient

Public Class formDiem
    Private Sub formDiem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub LoadData()
        KetNoi()
        Dim sql As String = "SELECT * FROM Diem"
        Dim da As New SqlDataAdapter(sql, conn)
        Dim dt As New DataTable
        da.Fill(dt)
        Dgv_Diem.DataSource = dt
        DongKetNoi()
    End Sub

    Private Sub bt_Nhapdiem_Click(sender As Object, e As EventArgs) Handles Bt_Nhapdiem.Click
        KetNoi()
        Dim sql As String = "INSERT INTO Diem VALUES(@MaSV,@MaMH,@Diem)"
        Dim cmd As New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaSV", Cb_SV_diem.Text)
        cmd.Parameters.AddWithValue("@MaMH", Cb_MH_diem.Text)
        cmd.Parameters.AddWithValue("@Diem", Txt_Diem.Text)
        cmd.ExecuteNonQuery()
        DongKetNoi()
        LoadData()
    End Sub

    Private Sub bt_Suadiem_Click(sender As Object, e As EventArgs) Handles Bt_Suadiem.Click
        KetNoi()
        Dim sql As String = "UPDATE Diem SET Diem=@Diem WHERE MaSV=@MaSV AND MaMH=@MaMH"
        Dim cmd As New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaSV", Cb_SV_diem.Text)
        cmd.Parameters.AddWithValue("@MaMH", Cb_MH_diem.Text)
        cmd.Parameters.AddWithValue("@Diem", Txt_Diem.Text)
        cmd.ExecuteNonQuery()
        DongKetNoi()
        LoadData()
    End Sub

    Private Sub bt_Xoadiem_Click(sender As Object, e As EventArgs) Handles Bt_xoadiem.Click
        KetNoi()
        Dim sql As String = "DELETE FROM Diem WHERE MaSV=@MaSV AND MaMH=@MaMH"
        Dim cmd As New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaSV", Cb_SV_diem.Text)
        cmd.Parameters.AddWithValue("@MaMH", Cb_MH_diem.Text)
        cmd.ExecuteNonQuery()
        DongKetNoi()
        LoadData()
    End Sub

    Private Sub bt_diemtb_Click(sender As Object, e As EventArgs) Handles Bt_diemtb.Click
        KetNoi()
        Dim sql As String = "SELECT MaSV, AVG(Diem) AS DiemTB FROM Diem GROUP BY MaSV"
        Dim da As New SqlDataAdapter(sql, conn)
        Dim dt As New DataTable
        da.Fill(dt)
        Dgv_Diem.DataSource = dt
        DongKetNoi()
    End Sub
End Class
