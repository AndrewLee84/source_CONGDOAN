<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmHoTroTrungThu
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmHoTroTrungThu))
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("", -1)
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.pnlDetail = New System.Windows.Forms.Panel()
        Me.lblsothe = New System.Windows.Forms.Label()
        Me.NbTien = New System.Windows.Forms.NumericUpDown()
        Me.dtpNgay = New System.Windows.Forms.DateTimePicker()
        Me.XpCaption1 = New SteepValley.Windows.Forms.XPCaption()
        Me.pnlButton = New System.Windows.Forms.Panel()
        Me.chkToanBo = New System.Windows.Forms.CheckBox()
        Me.ToolBar1 = New TD.SandBar.ToolBar()
        Me.btThem = New TD.SandBar.ButtonItem()
        Me.btCapNhat = New TD.SandBar.ButtonItem()
        Me.btXoa = New TD.SandBar.ButtonItem()
        Me.btnExcel = New TD.SandBar.ButtonItem()
        Me.btRefresh = New TD.SandBar.ButtonItem()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.XpCaption3 = New SteepValley.Windows.Forms.XPCaption()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.UltraGridExcelExporter1 = New Infragistics.Win.UltraWinGrid.ExcelExport.UltraGridExcelExporter(Me.components)
        Me.dgrBC = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.grNam = New System.Windows.Forms.GroupBox()
        Me.grSotien = New System.Windows.Forms.GroupBox()
        Me.pnlDetail.SuspendLayout()
        CType(Me.NbTien, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlButton.SuspendLayout()
        CType(Me.dgrBC, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grNam.SuspendLayout()
        Me.grSotien.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlDetail
        '
        Me.pnlDetail.Controls.Add(Me.grSotien)
        Me.pnlDetail.Controls.Add(Me.grNam)
        Me.pnlDetail.Controls.Add(Me.lblsothe)
        Me.pnlDetail.Controls.Add(Me.XpCaption1)
        Me.pnlDetail.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlDetail.Location = New System.Drawing.Point(0, 0)
        Me.pnlDetail.Name = "pnlDetail"
        Me.pnlDetail.Size = New System.Drawing.Size(806, 96)
        Me.pnlDetail.TabIndex = 39
        '
        'lblsothe
        '
        Me.lblsothe.AutoSize = True
        Me.lblsothe.ForeColor = System.Drawing.Color.Blue
        Me.lblsothe.Location = New System.Drawing.Point(220, 85)
        Me.lblsothe.Name = "lblsothe"
        Me.lblsothe.Size = New System.Drawing.Size(0, 13)
        Me.lblsothe.TabIndex = 43
        '
        'NbTien
        '
        Me.NbTien.Location = New System.Drawing.Point(35, 19)
        Me.NbTien.Maximum = New Decimal(New Integer() {100000000, 0, 0, 0})
        Me.NbTien.Name = "NbTien"
        Me.NbTien.Size = New System.Drawing.Size(119, 20)
        Me.NbTien.TabIndex = 42
        '
        'dtpNgay
        '
        Me.dtpNgay.CustomFormat = "yyyy"
        Me.dtpNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpNgay.Location = New System.Drawing.Point(33, 19)
        Me.dtpNgay.Name = "dtpNgay"
        Me.dtpNgay.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.dtpNgay.Size = New System.Drawing.Size(119, 20)
        Me.dtpNgay.TabIndex = 40
        Me.dtpNgay.Value = New Date(2018, 12, 5, 9, 2, 32, 0)
        '
        'XpCaption1
        '
        Me.XpCaption1.Dock = System.Windows.Forms.DockStyle.Top
        Me.XpCaption1.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold)
        Me.XpCaption1.InactiveGradientHighColor = System.Drawing.Color.CornflowerBlue
        Me.XpCaption1.InactiveGradientLowColor = System.Drawing.Color.RoyalBlue
        Me.XpCaption1.Location = New System.Drawing.Point(0, 0)
        Me.XpCaption1.Name = "XpCaption1"
        Me.XpCaption1.Size = New System.Drawing.Size(806, 24)
        Me.XpCaption1.TabIndex = 4
        Me.XpCaption1.Text = "HỖ TRỢ TRUNG THU"
        '
        'pnlButton
        '
        Me.pnlButton.Controls.Add(Me.chkToanBo)
        Me.pnlButton.Controls.Add(Me.ToolBar1)
        Me.pnlButton.Controls.Add(Me.XpCaption3)
        Me.pnlButton.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlButton.Location = New System.Drawing.Point(0, 96)
        Me.pnlButton.Name = "pnlButton"
        Me.pnlButton.Size = New System.Drawing.Size(806, 49)
        Me.pnlButton.TabIndex = 40
        '
        'chkToanBo
        '
        Me.chkToanBo.AutoSize = True
        Me.chkToanBo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkToanBo.Location = New System.Drawing.Point(339, 30)
        Me.chkToanBo.Name = "chkToanBo"
        Me.chkToanBo.Size = New System.Drawing.Size(93, 20)
        Me.chkToanBo.TabIndex = 43
        Me.chkToanBo.Text = "Chọn tất cả"
        Me.chkToanBo.UseVisualStyleBackColor = True
        '
        'ToolBar1
        '
        Me.ToolBar1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ToolBar1.Buttons.AddRange(New TD.SandBar.ToolbarItemBase() {Me.btThem, Me.btCapNhat, Me.btXoa, Me.btnExcel, Me.btRefresh})
        Me.ToolBar1.Dock = System.Windows.Forms.DockStyle.None
        Me.ToolBar1.Guid = New System.Guid("942fc5f3-6e2d-4d57-a1de-1e28245f9a05")
        Me.ToolBar1.ImageList = Me.ImageList1
        Me.ToolBar1.Location = New System.Drawing.Point(-1, 24)
        Me.ToolBar1.Name = "ToolBar1"
        Me.ToolBar1.Size = New System.Drawing.Size(804, 26)
        Me.ToolBar1.TabIndex = 11
        Me.ToolBar1.Text = "ToolBar1"
        '
        'btThem
        '
        Me.btThem.ImageIndex = 0
        Me.btThem.Text = "Thêm"
        '
        'btCapNhat
        '
        Me.btCapNhat.ImageIndex = 4
        Me.btCapNhat.Text = "Cập Nhật"
        '
        'btXoa
        '
        Me.btXoa.ImageIndex = 1
        Me.btXoa.Text = "Xóa"
        '
        'btnExcel
        '
        Me.btnExcel.ImageIndex = 6
        Me.btnExcel.Text = "Excel"
        '
        'btRefresh
        '
        Me.btRefresh.ImageIndex = 7
        Me.btRefresh.Text = "Refresh"
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "")
        Me.ImageList1.Images.SetKeyName(1, "")
        Me.ImageList1.Images.SetKeyName(2, "")
        Me.ImageList1.Images.SetKeyName(3, "")
        Me.ImageList1.Images.SetKeyName(4, "")
        Me.ImageList1.Images.SetKeyName(5, "")
        Me.ImageList1.Images.SetKeyName(6, "doc excel.ico")
        Me.ImageList1.Images.SetKeyName(7, "")
        '
        'XpCaption3
        '
        Me.XpCaption3.Dock = System.Windows.Forms.DockStyle.Top
        Me.XpCaption3.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold)
        Me.XpCaption3.InactiveGradientHighColor = System.Drawing.Color.CornflowerBlue
        Me.XpCaption3.InactiveGradientLowColor = System.Drawing.Color.RoyalBlue
        Me.XpCaption3.Location = New System.Drawing.Point(0, 0)
        Me.XpCaption3.Name = "XpCaption3"
        Me.XpCaption3.Size = New System.Drawing.Size(806, 24)
        Me.XpCaption3.TabIndex = 0
        Me.XpCaption3.Text = "Danh sách hỗ trợ trung thu"
        '
        'dgrBC
        '
        Appearance1.FontData.BoldAsString = "True"
        UltraGridBand1.Header.Appearance = Appearance1
        Me.dgrBC.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.dgrBC.DisplayLayout.Override.FilterUIType = Infragistics.Win.UltraWinGrid.FilterUIType.FilterRow
        Appearance2.FontData.BoldAsString = "True"
        Me.dgrBC.DisplayLayout.Override.HeaderAppearance = Appearance2
        Me.dgrBC.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgrBC.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgrBC.Location = New System.Drawing.Point(0, 145)
        Me.dgrBC.Name = "dgrBC"
        Me.dgrBC.Size = New System.Drawing.Size(806, 219)
        Me.dgrBC.TabIndex = 41
        '
        'grNam
        '
        Me.grNam.Controls.Add(Me.dtpNgay)
        Me.grNam.ForeColor = System.Drawing.Color.DarkBlue
        Me.grNam.Location = New System.Drawing.Point(14, 34)
        Me.grNam.Name = "grNam"
        Me.grNam.Size = New System.Drawing.Size(168, 48)
        Me.grNam.TabIndex = 44
        Me.grNam.TabStop = False
        Me.grNam.Text = "Năm"
        '
        'grSotien
        '
        Me.grSotien.Controls.Add(Me.NbTien)
        Me.grSotien.ForeColor = System.Drawing.Color.DarkBlue
        Me.grSotien.Location = New System.Drawing.Point(201, 34)
        Me.grSotien.Name = "grSotien"
        Me.grSotien.Size = New System.Drawing.Size(190, 48)
        Me.grSotien.TabIndex = 45
        Me.grSotien.TabStop = False
        Me.grSotien.Text = "Số tiền"
        '
        'frmHoTroTrungThu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(806, 364)
        Me.Controls.Add(Me.dgrBC)
        Me.Controls.Add(Me.pnlButton)
        Me.Controls.Add(Me.pnlDetail)
        Me.Name = "frmHoTroTrungThu"
        Me.Tag = "1frmHoTroTrungThu"
        Me.Text = "Hỗ trợ trung thu"
        Me.pnlDetail.ResumeLayout(False)
        Me.pnlDetail.PerformLayout()
        CType(Me.NbTien, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlButton.ResumeLayout(False)
        Me.pnlButton.PerformLayout()
        CType(Me.dgrBC, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grNam.ResumeLayout(False)
        Me.grSotien.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlDetail As System.Windows.Forms.Panel
    Friend WithEvents XpCaption1 As SteepValley.Windows.Forms.XPCaption
    Friend WithEvents dtpNgay As System.Windows.Forms.DateTimePicker
    Friend WithEvents NbTien As System.Windows.Forms.NumericUpDown
    Friend WithEvents pnlButton As System.Windows.Forms.Panel
    Friend WithEvents ToolBar1 As TD.SandBar.ToolBar
    Friend WithEvents btThem As TD.SandBar.ButtonItem
    Friend WithEvents btCapNhat As TD.SandBar.ButtonItem
    Friend WithEvents btXoa As TD.SandBar.ButtonItem
    Friend WithEvents btnExcel As TD.SandBar.ButtonItem
    Friend WithEvents btRefresh As TD.SandBar.ButtonItem
    Friend WithEvents XpCaption3 As SteepValley.Windows.Forms.XPCaption
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents chkToanBo As System.Windows.Forms.CheckBox
    Friend WithEvents lblsothe As System.Windows.Forms.Label
    Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
    Friend WithEvents UltraGridExcelExporter1 As Infragistics.Win.UltraWinGrid.ExcelExport.UltraGridExcelExporter
    Friend WithEvents dgrBC As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents grSotien As System.Windows.Forms.GroupBox
    Friend WithEvents grNam As System.Windows.Forms.GroupBox
End Class
