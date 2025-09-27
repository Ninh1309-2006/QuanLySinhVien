Imports System.Data.SqlClient

Public Class formTKe

    Private Sub frmThongKe_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Load danh sách sinh viên vào combobox
        Dim da As New SqlDataAdapter("SELECT MaSV, HoTen FROM SinhVien", conn)
        Dim dt As New DataTable()
        da.Fill(dt)

        Cb_chonSV.DataSource = dt
        Cb_chonSV.DisplayMember = "HoTen"
        Cb_chonSV.ValueMember = "MaSV"
    End Sub

    Private Sub bt_DS_Click(sender As Object, e As EventArgs) Handles Bt_DS.Click
        Dim maSV As String = Cb_chonSV.SelectedValue.ToString()
        Dim sql As String = "SELECT MonHoc.TenMH, Diem.Diem 
                             FROM Diem INNER JOIN MonHoc ON Diem.MaMH = MonHoc.MaMH 
                             WHERE Diem.MaSV = @MaSV"
        Dim da As New SqlDataAdapter(sql, conn)
        da.SelectCommand.Parameters.AddWithValue("@MaSV", maSV)

        Dim dt As New DataTable()
        da.Fill(dt)
        Dgv_Tke.DataSource = dt
    End Sub

    Private Sub bt_TB_Click(sender As Object, e As EventArgs) Handles Bt_TB.Click
        Dim maSV As String = Cb_chonSV.SelectedValue.ToString()
        Dim sql As String = "SELECT AVG(Diem) FROM Diem WHERE MaSV = @MaSV"
        Dim cmd As New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaSV", maSV)

        conn.Open()
        Dim dtb As Object = cmd.ExecuteScalar()
        conn.Close()

        MessageBox.Show("Điểm trung bình: " & Format(dtb, "0.00"))
    End Sub

    Private Sub btnTruotMon_Click(sender As Object, e As EventArgs) Handles Bt_Truot.Click
        Dim maSV As String = Cb_chonSV.SelectedValue.ToString()
        Dim sql As String = "SELECT MonHoc.TenMH, Diem.Diem 
                             FROM Diem INNER JOIN MonHoc ON Diem.MaMH = MonHoc.MaMH 
                             WHERE Diem.MaSV = @MaSV AND Diem.Diem < 5"
        Dim da As New SqlDataAdapter(sql, conn)
        da.SelectCommand.Parameters.AddWithValue("@MaSV", maSV)

        Dim dt As New DataTable()
        da.Fill(dt)
        Dgv_Tke.DataSource = dt
    End Sub

End Class
