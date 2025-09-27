<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class formMH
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
        Txt_MaMH = New TextBox()
        Txt_TenMH = New TextBox()
        Txt_SoTC = New TextBox()
        Bt_Them = New Button()
        Bt_Sua = New Button()
        Bt_Xoa = New Button()
        Dgv_MH = New DataGridView()
        Bt_TracuuMH = New Button()
        CType(Dgv_MH, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(34, 18)
        Label1.Name = "Label1"
        Label1.Size = New Size(117, 25)
        Label1.TabIndex = 0
        Label1.Text = "Mã môn học:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(34, 78)
        Label2.Name = "Label2"
        Label2.Size = New Size(118, 25)
        Label2.TabIndex = 1
        Label2.Text = "Tên môn học:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(34, 134)
        Label3.Name = "Label3"
        Label3.Size = New Size(89, 25)
        Label3.TabIndex = 2
        Label3.Text = "Số tín chỉ:"
        ' 
        ' Txt_MaMH
        ' 
        Txt_MaMH.Location = New Point(157, 12)
        Txt_MaMH.Name = "Txt_MaMH"
        Txt_MaMH.Size = New Size(254, 31)
        Txt_MaMH.TabIndex = 3
        ' 
        ' Txt_TenMH
        ' 
        Txt_TenMH.Location = New Point(157, 72)
        Txt_TenMH.Name = "Txt_TenMH"
        Txt_TenMH.Size = New Size(254, 31)
        Txt_TenMH.TabIndex = 4
        ' 
        ' Txt_SoTC
        ' 
        Txt_SoTC.Location = New Point(157, 128)
        Txt_SoTC.Name = "Txt_SoTC"
        Txt_SoTC.Size = New Size(254, 31)
        Txt_SoTC.TabIndex = 5
        ' 
        ' Bt_Them
        ' 
        Bt_Them.Location = New Point(507, 33)
        Bt_Them.Name = "Bt_Them"
        Bt_Them.Size = New Size(112, 34)
        Bt_Them.TabIndex = 6
        Bt_Them.Text = "Thêm"
        Bt_Them.UseVisualStyleBackColor = True
        ' 
        ' Bt_Sua
        ' 
        Bt_Sua.Location = New Point(644, 33)
        Bt_Sua.Name = "Bt_Sua"
        Bt_Sua.Size = New Size(112, 34)
        Bt_Sua.TabIndex = 7
        Bt_Sua.Text = "Sửa"
        Bt_Sua.UseVisualStyleBackColor = True
        ' 
        ' Bt_Xoa
        ' 
        Bt_Xoa.Location = New Point(507, 104)
        Bt_Xoa.Name = "Bt_Xoa"
        Bt_Xoa.Size = New Size(112, 34)
        Bt_Xoa.TabIndex = 8
        Bt_Xoa.Text = "Xóa"
        Bt_Xoa.UseVisualStyleBackColor = True
        ' 
        ' Dgv_MH
        ' 
        Dgv_MH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Dgv_MH.Location = New Point(34, 195)
        Dgv_MH.Name = "Dgv_MH"
        Dgv_MH.RowHeadersWidth = 62
        Dgv_MH.Size = New Size(713, 212)
        Dgv_MH.TabIndex = 9
        ' 
        ' Bt_TracuuMH
        ' 
        Bt_TracuuMH.Location = New Point(644, 104)
        Bt_TracuuMH.Name = "Bt_TracuuMH"
        Bt_TracuuMH.Size = New Size(112, 34)
        Bt_TracuuMH.TabIndex = 10
        Bt_TracuuMH.Text = "Tra cứu"
        Bt_TracuuMH.UseVisualStyleBackColor = True
        ' 
        ' formMH
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Bt_TracuuMH)
        Controls.Add(Dgv_MH)
        Controls.Add(Bt_Xoa)
        Controls.Add(Bt_Sua)
        Controls.Add(Bt_Them)
        Controls.Add(Txt_SoTC)
        Controls.Add(Txt_TenMH)
        Controls.Add(Txt_MaMH)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "formMH"
        Text = "formMH"
        CType(Dgv_MH, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Txt_MaMH As TextBox
    Friend WithEvents Txt_TenMH As TextBox
    Friend WithEvents Txt_SoTC As TextBox
    Friend WithEvents Bt_Them As Button
    Friend WithEvents Bt_Sua As Button
    Friend WithEvents Bt_Xoa As Button
    Friend WithEvents Dgv_MH As DataGridView
    Friend WithEvents Bt_TracuuMH As Button
End Class
