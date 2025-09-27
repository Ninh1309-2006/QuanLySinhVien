<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class formTKe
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
        Cb_chonSV = New ComboBox()
        Bt_DS = New Button()
        Bt_TB = New Button()
        Bt_Truot = New Button()
        Dgv_Tke = New DataGridView()
        CType(Dgv_Tke, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(37, 31)
        Label1.Name = "Label1"
        Label1.Size = New Size(87, 25)
        Label1.TabIndex = 0
        Label1.Text = "Sinh viên:"
        ' 
        ' Cb_chonSV
        ' 
        Cb_chonSV.FormattingEnabled = True
        Cb_chonSV.Location = New Point(130, 23)
        Cb_chonSV.Name = "Cb_chonSV"
        Cb_chonSV.Size = New Size(182, 33)
        Cb_chonSV.TabIndex = 1
        ' 
        ' Bt_DS
        ' 
        Bt_DS.Location = New Point(37, 109)
        Bt_DS.Name = "Bt_DS"
        Bt_DS.Size = New Size(161, 34)
        Bt_DS.TabIndex = 2
        Bt_DS.Text = "Danh sách điểm"
        Bt_DS.UseVisualStyleBackColor = True
        ' 
        ' Bt_TB
        ' 
        Bt_TB.Location = New Point(297, 109)
        Bt_TB.Name = "Bt_TB"
        Bt_TB.Size = New Size(161, 34)
        Bt_TB.TabIndex = 3
        Bt_TB.Text = "Điểm trung bình"
        Bt_TB.UseVisualStyleBackColor = True
        ' 
        ' Bt_Truot
        ' 
        Bt_Truot.Location = New Point(557, 109)
        Bt_Truot.Name = "Bt_Truot"
        Bt_Truot.Size = New Size(196, 34)
        Bt_Truot.TabIndex = 4
        Bt_Truot.Text = "Sinh viên trượt môn"
        Bt_Truot.UseVisualStyleBackColor = True
        ' 
        ' Dgv_Tke
        ' 
        Dgv_Tke.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Dgv_Tke.Location = New Point(37, 181)
        Dgv_Tke.Name = "Dgv_Tke"
        Dgv_Tke.RowHeadersWidth = 62
        Dgv_Tke.Size = New Size(716, 240)
        Dgv_Tke.TabIndex = 5
        ' 
        ' formTKe
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Dgv_Tke)
        Controls.Add(Bt_Truot)
        Controls.Add(Bt_TB)
        Controls.Add(Bt_DS)
        Controls.Add(Cb_chonSV)
        Controls.Add(Label1)
        Name = "formTKe"
        Text = "formTKe"
        CType(Dgv_Tke, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Cb_chonSV As ComboBox
    Friend WithEvents Bt_DS As Button
    Friend WithEvents Bt_TB As Button
    Friend WithEvents Bt_Truot As Button
    Friend WithEvents Dgv_Tke As DataGridView
End Class
