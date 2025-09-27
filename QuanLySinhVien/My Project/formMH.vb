Imports System.Data.SqlClient

Public Class formMH
    Private Sub frmMonHoc_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub LoadData()
        KetNoi()
        Dim sql As String = "SELECT * FROM MonHoc"
        Dim da As New SqlDataAdapter(sql, conn)
        Dim dt As New DataTable
        da.Fill(dt)
        Dgv_MH.DataSource = dt
        DongKetNoi()
    End Sub

    Private Sub bt_Them_Click(sender As Object, e As EventArgs) Handles Bt_Them.Click
        KetNoi()
        Dim sql As String = "INSERT INTO MonHoc VALUES(@MaMH,@TenMH,@SoTinChi)"
        Dim cmd As New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaMH", Txt_MaMH.Text)
        cmd.Parameters.AddWithValue("@TenMH", Txt_TenMH.Text)
        cmd.Parameters.AddWithValue("@SoTinChi", Txt_SoTC.Text)
        cmd.ExecuteNonQuery()
        DongKetNoi()
        LoadData()
    End Sub

    Private Sub bt_Sua_Click(sender As Object, e As EventArgs) Handles Bt_Sua.Click
        KetNoi()
        Dim sql As String = "UPDATE MonHoc SET TenMH=@TenMH, SoTinChi=@SoTinChi WHERE MaMH=@MaMH"
        Dim cmd As New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaMH", Txt_MaMH.Text)
        cmd.Parameters.AddWithValue("@TenMH", Txt_TenMH.Text)
        cmd.Parameters.AddWithValue("@SoTinChi", Txt_SoTC.Text)
        cmd.ExecuteNonQuery()
        DongKetNoi()
        LoadData()
    End Sub

    Private Sub bt_Xoa_Click(sender As Object, e As EventArgs) Handles Bt_Xoa.Click
        KetNoi()
        Dim sql As String = "DELETE FROM MonHoc WHERE MaMH=@MaMH"
        Dim cmd As New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaMH", Txt_MaMH.Text)
        cmd.ExecuteNonQuery()
        DongKetNoi()
        LoadData()
    End Sub

    Private Sub Bt_TracuuMH_Click(sender As Object, e As EventArgs) Handles Bt_TracuuMH.Click
        KetNoi()
        Dim sql As String = "SELECT * FROM MonHoc WHERE TenMH LIKE '%' + @TenMH + '%'"
        Dim da As New SqlDataAdapter(sql, conn)
        da.SelectCommand.Parameters.AddWithValue("@TenMH", Txt_TenMH.Text)
        Dim dt As New DataTable
        da.Fill(dt)
        Dgv_MH.DataSource = dt
        DongKetNoi()
    End Sub
End Class
