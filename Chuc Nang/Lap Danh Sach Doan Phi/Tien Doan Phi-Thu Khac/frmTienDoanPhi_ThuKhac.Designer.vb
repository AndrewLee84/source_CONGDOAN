<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTienDoanPhi_ThuKhac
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
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.UltraGroupBox1 = New Infragistics.Win.Misc.UltraGroupBox()
        Me.nuTienThuKhac = New Infragistics.Win.UltraWinEditors.UltraNumericEditor()
        Me.nuTienDP = New Infragistics.Win.UltraWinEditors.UltraNumericEditor()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnChon = New Infragistics.Win.Misc.UltraButton()
        Me.btnDong = New Infragistics.Win.Misc.UltraButton()
        CType(Me.UltraGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraGroupBox1.SuspendLayout()
        CType(Me.nuTienThuKhac, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nuTienDP, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraGroupBox1
        '
        Appearance3.BackColor = System.Drawing.Color.GhostWhite
        Me.UltraGroupBox1.Appearance = Appearance3
        Me.UltraGroupBox1.Controls.Add(Me.nuTienThuKhac)
        Me.UltraGroupBox1.Controls.Add(Me.nuTienDP)
        Me.UltraGroupBox1.Controls.Add(Me.Label2)
        Me.UltraGroupBox1.Controls.Add(Me.Label1)
        Me.UltraGroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraGroupBox1.ForeColor = System.Drawing.Color.Blue
        Appearance4.FontData.BoldAsString = "True"
        Me.UltraGroupBox1.HeaderAppearance = Appearance4
        Me.UltraGroupBox1.Location = New System.Drawing.Point(6, 2)
        Me.UltraGroupBox1.Name = "UltraGroupBox1"
        Me.UltraGroupBox1.Size = New System.Drawing.Size(272, 84)
        Me.UltraGroupBox1.TabIndex = 5
        Me.UltraGroupBox1.Text = "Cập nhật mức tiền ĐP-Thu Khác"
        Me.UltraGroupBox1.ViewStyle = Infragistics.Win.Misc.GroupBoxViewStyle.Office2000
        '
        'nuTienThuKhac
        '
        Me.nuTienThuKhac.Location = New System.Drawing.Point(114, 53)
        Me.nuTienThuKhac.Name = "nuTienThuKhac"
        Me.nuTienThuKhac.NumericType = Infragistics.Win.UltraWinEditors.NumericType.[Double]
        Me.nuTienThuKhac.Size = New System.Drawing.Size(148, 23)
        Me.nuTienThuKhac.TabIndex = 3
        '
        'nuTienDP
        '
        Me.nuTienDP.Enabled = False
        Me.nuTienDP.Location = New System.Drawing.Point(114, 22)
        Me.nuTienDP.Name = "nuTienDP"
        Me.nuTienDP.NumericType = Infragistics.Win.UltraWinEditors.NumericType.[Double]
        Me.nuTienDP.Size = New System.Drawing.Size(148, 23)
        Me.nuTienDP.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.White
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Blue
        Me.Label2.Location = New System.Drawing.Point(10, 53)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(103, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Tiền thu khác :"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.White
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Blue
        Me.Label1.Location = New System.Drawing.Point(9, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(103, 20)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Đoàn phí 0.5% :"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnChon
        '
        Appearance1.ForeColor = System.Drawing.Color.Blue
        Me.btnChon.Appearance = Appearance1
        Me.btnChon.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Button3D
        Me.btnChon.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChon.Location = New System.Drawing.Point(124, 88)
        Me.btnChon.Name = "btnChon"
        Me.btnChon.Size = New System.Drawing.Size(71, 26)
        Me.btnChon.TabIndex = 8
        Me.btnChon.Text = "Chọn"
        '
        'btnDong
        '
        Appearance2.ForeColor = System.Drawing.Color.Blue
        Me.btnDong.Appearance = Appearance2
        Me.btnDong.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Button3D
        Me.btnDong.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDong.Location = New System.Drawing.Point(201, 88)
        Me.btnDong.Name = "btnDong"
        Me.btnDong.Size = New System.Drawing.Size(76, 26)
        Me.btnDong.TabIndex = 9
        Me.btnDong.Text = "Đóng"
        '
        'frmTienDoanPhi_ThuKhac
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.AliceBlue
        Me.ClientSize = New System.Drawing.Size(282, 116)
        Me.ControlBox = False
        Me.Controls.Add(Me.btnChon)
        Me.Controls.Add(Me.btnDong)
        Me.Controls.Add(Me.UltraGroupBox1)
        Me.MaximizeBox = False
        Me.Name = "frmTienDoanPhi_ThuKhac"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        CType(Me.UltraGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraGroupBox1.ResumeLayout(False)
        Me.UltraGroupBox1.PerformLayout()
        CType(Me.nuTienThuKhac, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nuTienDP, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents UltraGroupBox1 As Infragistics.Win.Misc.UltraGroupBox
    Friend WithEvents btnChon As Infragistics.Win.Misc.UltraButton
    Friend WithEvents btnDong As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents nuTienThuKhac As Infragistics.Win.UltraWinEditors.UltraNumericEditor
    Friend WithEvents nuTienDP As Infragistics.Win.UltraWinEditors.UltraNumericEditor
End Class
