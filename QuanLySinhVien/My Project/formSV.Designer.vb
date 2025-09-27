<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class formSV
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
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        txt_maSV = New TextBox()
        Txt_GTinh = New TextBox()
        Txt_Hoten = New TextBox()
        Txt_QQ = New TextBox()
        Txt_Lop = New TextBox()
        Dtp_Ngaysinh = New DateTimePicker()
        Bt_ThemSV = New Button()
        Bt_XoaSV = New Button()
        Bt_SuaSV = New Button()
        Bt_TKSV = New Button()
        Dgv_SV = New DataGridView()
        CType(Dgv_SV, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(29, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(115, 25)
        Label1.TabIndex = 0
        Label1.Text = "Mã sinh viên:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(289, 30)
        Label2.Name = "Label2"
        Label2.Size = New Size(93, 25)
        Label2.TabIndex = 1
        Label2.Text = "Họ và tên:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(600, 96)
        Label3.Name = "Label3"
        Label3.Size = New Size(94, 25)
        Label3.TabIndex = 2
        Label3.Text = "Quê quán:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(289, 96)
        Label4.Name = "Label4"
        Label4.Size = New Size(95, 25)
        Label4.TabIndex = 3
        Label4.Text = "Ngày sinh:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(600, 30)
        Label5.Name = "Label5"
        Label5.Size = New Size(46, 25)
        Label5.TabIndex = 4
        Label5.Text = "Lớp:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(25, 96)
        Label6.Name = "Label6"
        Label6.Size = New Size(82, 25)
        Label6.TabIndex = 5
        Label6.Text = "Gioi tính:"
        ' 
        ' txt_maSV
        ' 
        txt_maSV.Location = New Point(140, 24)
        txt_maSV.Name = "txt_maSV"
        txt_maSV.Size = New Size(133, 31)
        txt_maSV.TabIndex = 6
        ' 
        ' Txt_GTinh
        ' 
        Txt_GTinh.Location = New Point(140, 90)
        Txt_GTinh.Name = "Txt_GTinh"
        Txt_GTinh.Size = New Size(133, 31)
        Txt_GTinh.TabIndex = 7
        ' 
        ' Txt_Hoten
        ' 
        Txt_Hoten.Location = New Point(379, 24)
        Txt_Hoten.Name = "Txt_Hoten"
        Txt_Hoten.Size = New Size(215, 31)
        Txt_Hoten.TabIndex = 8
        ' 
        ' Txt_QQ
        ' 
        Txt_QQ.Location = New Point(690, 90)
        Txt_QQ.Name = "Txt_QQ"
        Txt_QQ.Size = New Size(98, 31)
        Txt_QQ.TabIndex = 9
        ' 
        ' Txt_Lop
        ' 
        Txt_Lop.Location = New Point(645, 24)
        Txt_Lop.Name = "Txt_Lop"
        Txt_Lop.Size = New Size(133, 31)
        Txt_Lop.TabIndex = 10
        ' 
        ' Dtp_Ngaysinh
        ' 
        Dtp_Ngaysinh.Location = New Point(379, 91)
        Dtp_Ngaysinh.Name = "Dtp_Ngaysinh"
        Dtp_Ngaysinh.Size = New Size(215, 31)
        Dtp_Ngaysinh.TabIndex = 11
        ' 
        ' Bt_ThemSV
        ' 
        Bt_ThemSV.Location = New Point(66, 170)
        Bt_ThemSV.Name = "Bt_ThemSV"
        Bt_ThemSV.Size = New Size(112, 34)
        Bt_ThemSV.TabIndex = 12
        Bt_ThemSV.Text = "Thêm"
        Bt_ThemSV.UseVisualStyleBackColor = True
        ' 
        ' Bt_XoaSV
        ' 
        Bt_XoaSV.Location = New Point(443, 170)
        Bt_XoaSV.Name = "Bt_XoaSV"
        Bt_XoaSV.Size = New Size(112, 34)
        Bt_XoaSV.TabIndex = 13
        Bt_XoaSV.Text = "Xóa"
        Bt_XoaSV.UseVisualStyleBackColor = True
        ' 
        ' Bt_SuaSV
        ' 
        Bt_SuaSV.Location = New Point(254, 170)
        Bt_SuaSV.Name = "Bt_SuaSV"
        Bt_SuaSV.Size = New Size(112, 34)
        Bt_SuaSV.TabIndex = 14
        Bt_SuaSV.Text = "Sửa"
        Bt_SuaSV.UseVisualStyleBackColor = True
        ' 
        ' Bt_TKSV
        ' 
        Bt_TKSV.Location = New Point(627, 170)
        Bt_TKSV.Name = "Bt_TKSV"
        Bt_TKSV.Size = New Size(112, 34)
        Bt_TKSV.TabIndex = 15
        Bt_TKSV.Text = "Tìm kiếm"
        Bt_TKSV.UseVisualStyleBackColor = True
        ' 
        ' Dgv_SV
        ' 
        Dgv_SV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Dgv_SV.Location = New Point(43, 226)
        Dgv_SV.Name = "Dgv_SV"
        Dgv_SV.RowHeadersWidth = 62
        Dgv_SV.Size = New Size(714, 204)
        Dgv_SV.TabIndex = 16
        ' 
        ' formSV
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Dgv_SV)
        Controls.Add(Bt_TKSV)
        Controls.Add(Bt_SuaSV)
        Controls.Add(Bt_XoaSV)
        Controls.Add(Bt_ThemSV)
        Controls.Add(Dtp_Ngaysinh)
        Controls.Add(Txt_Lop)
        Controls.Add(Txt_QQ)
        Controls.Add(Txt_Hoten)
        Controls.Add(Txt_GTinh)
        Controls.Add(txt_maSV)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "formSV"
        Text = "formSV"
        CType(Dgv_SV, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txt_maSV As TextBox
    Friend WithEvents Txt_GTinh As TextBox
    Friend WithEvents Txt_Hoten As TextBox
    Friend WithEvents Txt_QQ As TextBox
    Friend WithEvents Txt_Lop As TextBox
    Friend WithEvents Dtp_Ngaysinh As DateTimePicker
    Friend WithEvents Bt_ThemSV As Button
    Friend WithEvents Bt_XoaSV As Button
    Friend WithEvents Bt_SuaSV As Button
    Friend WithEvents Bt_TKSV As Button
    Friend WithEvents Dgv_SV As DataGridView
End Class
