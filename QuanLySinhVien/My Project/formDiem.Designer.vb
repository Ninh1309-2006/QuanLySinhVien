<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class formDiem
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Cb_SV_diem = New ComboBox()
        Cb_MH_diem = New ComboBox()
        Txt_Diem = New TextBox()
        Bt_Nhapdiem = New Button()
        Bt_Suadiem = New Button()
        Bt_xoadiem = New Button()
        Bt_diemtb = New Button()
        Dgv_Diem = New DataGridView()
        CType(Dgv_Diem, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(24, 44)
        Label1.Name = "Label1"
        Label1.Size = New Size(87, 25)
        Label1.TabIndex = 0
        Label1.Text = "Sinh viên:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(348, 44)
        Label2.Name = "Label2"
        Label2.Size = New Size(87, 25)
        Label2.TabIndex = 1
        Label2.Text = "Môn học:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(656, 44)
        Label3.Name = "Label3"
        Label3.Size = New Size(58, 25)
        Label3.TabIndex = 2
        Label3.Text = "Điểm:"
        ' 
        ' Cb_SV_diem
        ' 
        Cb_SV_diem.FormattingEnabled = True
        Cb_SV_diem.Location = New Point(107, 36)
        Cb_SV_diem.Name = "Cb_SV_diem"
        Cb_SV_diem.Size = New Size(235, 33)
        Cb_SV_diem.TabIndex = 3
        ' 
        ' Cb_MH_diem
        ' 
        Cb_MH_diem.FormattingEnabled = True
        Cb_MH_diem.Location = New Point(434, 36)
        Cb_MH_diem.Name = "Cb_MH_diem"
        Cb_MH_diem.Size = New Size(209, 33)
        Cb_MH_diem.TabIndex = 4
        ' 
        ' Txt_Diem
        ' 
        Txt_Diem.Location = New Point(711, 36)
        Txt_Diem.Name = "Txt_Diem"
        Txt_Diem.Size = New Size(68, 31)
        Txt_Diem.TabIndex = 5
        ' 
        ' Bt_Nhapdiem
        ' 
        Bt_Nhapdiem.Location = New Point(63, 132)
        Bt_Nhapdiem.Name = "Bt_Nhapdiem"
        Bt_Nhapdiem.Size = New Size(112, 34)
        Bt_Nhapdiem.TabIndex = 6
        Bt_Nhapdiem.Text = "Nhập"
        Bt_Nhapdiem.UseVisualStyleBackColor = True
        ' 
        ' Bt_Suadiem
        ' 
        Bt_Suadiem.Location = New Point(230, 132)
        Bt_Suadiem.Name = "Bt_Suadiem"
        Bt_Suadiem.Size = New Size(112, 34)
        Bt_Suadiem.TabIndex = 7
        Bt_Suadiem.Text = "Sửa"
        Bt_Suadiem.UseVisualStyleBackColor = True
        ' 
        ' Bt_xoadiem
        ' 
        Bt_xoadiem.Location = New Point(409, 132)
        Bt_xoadiem.Name = "Bt_xoadiem"
        Bt_xoadiem.Size = New Size(112, 34)
        Bt_xoadiem.TabIndex = 8
        Bt_xoadiem.Text = "Xóa"
        Bt_xoadiem.UseVisualStyleBackColor = True
        ' 
        ' Bt_diemtb
        ' 
        Bt_diemtb.Location = New Point(593, 132)
        Bt_diemtb.Name = "Bt_diemtb"
        Bt_diemtb.Size = New Size(159, 34)
        Bt_diemtb.TabIndex = 9
        Bt_diemtb.Text = "Điểm trung bình"
        Bt_diemtb.UseVisualStyleBackColor = True
        ' 
        ' Dgv_Diem
        ' 
        Dgv_Diem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Dgv_Diem.Location = New Point(50, 214)
        Dgv_Diem.Name = "Dgv_Diem"
        Dgv_Diem.RowHeadersWidth = 62
        Dgv_Diem.Size = New Size(705, 215)
        Dgv_Diem.TabIndex = 10
        ' 
        ' formDiem
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Dgv_Diem)
        Controls.Add(Bt_diemtb)
        Controls.Add(Bt_xoadiem)
        Controls.Add(Bt_Suadiem)
        Controls.Add(Bt_Nhapdiem)
        Controls.Add(Txt_Diem)
        Controls.Add(Cb_MH_diem)
        Controls.Add(Cb_SV_diem)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "formDiem"
        Text = "formDiem"
        CType(Dgv_Diem, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Cb_SV_diem As ComboBox
    Friend WithEvents Cb_MH_diem As ComboBox
    Friend WithEvents Txt_Diem As TextBox
    Friend WithEvents Bt_Nhapdiem As Button
    Friend WithEvents Bt_Suadiem As Button
    Friend WithEvents Bt_xoadiem As Button
    Friend WithEvents Bt_diemtb As Button
    Friend WithEvents Dgv_Diem As DataGridView
End Class
