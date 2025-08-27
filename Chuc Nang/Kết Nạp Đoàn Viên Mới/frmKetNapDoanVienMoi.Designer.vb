Imports Infragistics.Win.UltraWinGrid

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmKetNapDoanVienMoi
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKetNapDoanVienMoi))
        Dim UltraToolbar1 As Infragistics.Win.UltraWinToolbars.UltraToolbar = New Infragistics.Win.UltraWinToolbars.UltraToolbar("UltraToolbar1")
        Dim PopupMenuTool1 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("PopupMenuTool1")
        Dim PopupMenuTool2 As Infragistics.Win.UltraWinToolbars.PopupMenuTool = New Infragistics.Win.UltraWinToolbars.PopupMenuTool("PopupMenuTool1")
        Dim ButtonTool1 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuThem")
        Dim ButtonTool2 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSua")
        Dim ButtonTool3 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuXoa")
        Dim ButtonTool4 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuLuu")
        Dim ButtonTool5 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuIn")
        Dim ButtonTool6 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuThem")
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool7 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuSua")
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool8 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuXoa")
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool9 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuLuu")
        Dim Appearance16 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim ButtonTool10 As Infragistics.Win.UltraWinToolbars.ButtonTool = New Infragistics.Win.UltraWinToolbars.ButtonTool("mnuIn")
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.pnlList = New System.Windows.Forms.Panel()
        Me.dgrBC = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.pnlButton = New System.Windows.Forms.Panel()
        Me.ToolBar1 = New TD.SandBar.ToolBar()
        Me.btnLayDuLieu = New TD.SandBar.ButtonItem()
        Me.btNhap = New TD.SandBar.ButtonItem()
        Me.btketNap = New TD.SandBar.ButtonItem()
        Me.ButtonItem1 = New TD.SandBar.ButtonItem()
        Me.ButtonItem2 = New TD.SandBar.ButtonItem()
        Me.btnSuaKetNap = New TD.SandBar.ButtonItem()
        Me.btnXoaKetNap = New TD.SandBar.ButtonItem()
        Me.ButtonItem3 = New TD.SandBar.ButtonItem()
        Me.btlydo = New TD.SandBar.ButtonItem()
        Me.XpCaption2 = New SteepValley.Windows.Forms.XPCaption()
        Me.UltraCheckEditor1 = New Infragistics.Win.UltraWinEditors.UltraCheckEditor()
        Me.splDetail = New NJFLib.Controls.CollapsibleSplitter()
        Me.pnlDetail = New System.Windows.Forms.Panel()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.lblTimThay = New System.Windows.Forms.Label()
        Me.lblDS = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtDS = New System.Windows.Forms.TextBox()
        Me.lblTongCong = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblTongSoNu = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblTongSoNam = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.dtdNgayVaoDoan = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtSoQD = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtMaNv = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.lblTenNhanVien = New System.Windows.Forms.Label()
        Me.XpCaption1 = New SteepValley.Windows.Forms.XPCaption()
        Me.lblAn = New System.Windows.Forms.Label()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.txtGhiChu = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me._frmHDLD_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.UltraGroupBox1 = New Infragistics.Win.Misc.UltraGroupBox()
        Me.tolTip = New System.Windows.Forms.ToolTip(Me.components)
        Me.UltraGridExcelExporter1 = New Infragistics.Win.UltraWinGrid.ExcelExport.UltraGridExcelExporter(Me.components)
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.SaveFileDialog2 = New System.Windows.Forms.SaveFileDialog()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.UltraToolbarsManager1 = New Infragistics.Win.UltraWinToolbars.UltraToolbarsManager(Me.components)
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_1_Bottom = New Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea()
        Me.pnlList.SuspendLayout()
        CType(Me.dgrBC, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlButton.SuspendLayout()
        CType(Me.UltraCheckEditor1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDetail.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.txtSoQD, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.txtMaNv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox4.SuspendLayout()
        CType(Me.txtGhiChu, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UltraGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraGroupBox1.SuspendLayout()
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "0.add.ico")
        Me.ImageList1.Images.SetKeyName(1, "1.xoa.ico")
        Me.ImageList1.Images.SetKeyName(2, "2.note.ico")
        Me.ImageList1.Images.SetKeyName(3, "3.PRINTER.ico")
        Me.ImageList1.Images.SetKeyName(4, "4.save.ico")
        Me.ImageList1.Images.SetKeyName(5, "5.a91.ico")
        Me.ImageList1.Images.SetKeyName(6, "OpenHyperlink_16x16.png")
        Me.ImageList1.Images.SetKeyName(7, "SolidOrangeDataBar_16x16.png")
        Me.ImageList1.Images.SetKeyName(8, "SolidLightBlueDataBar_32x32.png")
        Me.ImageList1.Images.SetKeyName(9, "WordWrap_16x16.png")
        Me.ImageList1.Images.SetKeyName(10, "AddNewDataSource_32x32.png")
        Me.ImageList1.Images.SetKeyName(11, "RenameDataSource_32x32.png")
        Me.ImageList1.Images.SetKeyName(12, "ResetModelDifferences_32x32.png")
        Me.ImageList1.Images.SetKeyName(13, "EditDataSource_32x32.png")
        Me.ImageList1.Images.SetKeyName(14, "DeleteDataSource_32x32.png")
        Me.ImageList1.Images.SetKeyName(15, "excel.png")
        '
        'pnlList
        '
        Me.pnlList.Controls.Add(Me.dgrBC)
        Me.pnlList.Controls.Add(Me.pnlButton)
        Me.pnlList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlList.Location = New System.Drawing.Point(3, 220)
        Me.pnlList.Name = "pnlList"
        Me.pnlList.Size = New System.Drawing.Size(982, 230)
        Me.pnlList.TabIndex = 5
        '
        'dgrBC
        '
        Me.dgrBC.DisplayLayout.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.None
        Me.dgrBC.DisplayLayout.Scrollbars = Infragistics.Win.UltraWinGrid.Scrollbars.Both
        Me.dgrBC.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgrBC.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgrBC.Location = New System.Drawing.Point(0, 55)
        Me.dgrBC.Name = "dgrBC"
        Me.dgrBC.Size = New System.Drawing.Size(982, 175)
        Me.dgrBC.TabIndex = 15
        '
        'pnlButton
        '
        Me.pnlButton.Controls.Add(Me.ToolBar1)
        Me.pnlButton.Controls.Add(Me.XpCaption2)
        Me.pnlButton.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlButton.Location = New System.Drawing.Point(0, 0)
        Me.pnlButton.Name = "pnlButton"
        Me.pnlButton.Size = New System.Drawing.Size(982, 55)
        Me.pnlButton.TabIndex = 7
        '
        'ToolBar1
        '
        Me.ToolBar1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ToolBar1.Buttons.AddRange(New TD.SandBar.ToolbarItemBase() {Me.btnLayDuLieu, Me.btNhap, Me.btketNap, Me.ButtonItem1, Me.ButtonItem2, Me.btnSuaKetNap, Me.btnXoaKetNap, Me.ButtonItem3, Me.btlydo})
        Me.ToolBar1.Dock = System.Windows.Forms.DockStyle.None
        Me.ToolBar1.Guid = New System.Guid("942fc5f3-6e2d-4d57-a1de-1e28245f9a05")
        Me.ToolBar1.ImageList = Me.ImageList1
        Me.ToolBar1.Location = New System.Drawing.Point(2, 23)
        Me.ToolBar1.Name = "ToolBar1"
        Me.ToolBar1.Size = New System.Drawing.Size(980, 26)
        Me.ToolBar1.TabIndex = 11
        Me.ToolBar1.Text = "ToolBar1"
        '
        'btnLayDuLieu
        '
        Me.btnLayDuLieu.ImageIndex = 8
        Me.btnLayDuLieu.Text = "Lấy Dữ Liệu Chưa Kết Nạp"
        '
        'btNhap
        '
        Me.btNhap.ImageIndex = 9
        Me.btNhap.Text = "Nhập"
        '
        'btketNap
        '
        Me.btketNap.ImageIndex = 10
        Me.btketNap.Text = "Kết nạp"
        '
        'ButtonItem1
        '
        Me.ButtonItem1.Text = "|"
        '
        'ButtonItem2
        '
        Me.ButtonItem2.ImageIndex = 7
        Me.ButtonItem2.Text = "Lấy Dữ Liệu Đã Kết Nạp"
        '
        'btnSuaKetNap
        '
        Me.btnSuaKetNap.ImageIndex = 13
        Me.btnSuaKetNap.Text = "Sửa Kết Nạp"
        '
        'btnXoaKetNap
        '
        Me.btnXoaKetNap.ImageIndex = 14
        Me.btnXoaKetNap.Text = "Xóa Kết Nạp"
        '
        'ButtonItem3
        '
        Me.ButtonItem3.ImageIndex = 15
        Me.ButtonItem3.Text = "Xuất Excel"
        '
        'btlydo
        '
        Me.btlydo.ImageIndex = 11
        Me.btlydo.Text = "Cập nhật lý do chưa kết nạp"
        '
        'XpCaption2
        '
        Me.XpCaption2.Dock = System.Windows.Forms.DockStyle.Top
        Me.XpCaption2.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold)
        Me.XpCaption2.InactiveGradientHighColor = System.Drawing.Color.CornflowerBlue
        Me.XpCaption2.InactiveGradientLowColor = System.Drawing.Color.RoyalBlue
        Me.XpCaption2.Location = New System.Drawing.Point(0, 0)
        Me.XpCaption2.Name = "XpCaption2"
        Me.XpCaption2.Size = New System.Drawing.Size(982, 23)
        Me.XpCaption2.TabIndex = 0
        Me.XpCaption2.Text = "Danh sách đoàn viên chưa kết nạp"
        '
        'UltraCheckEditor1
        '
        Me.UltraCheckEditor1.Location = New System.Drawing.Point(41, 19)
        Me.UltraCheckEditor1.Name = "UltraCheckEditor1"
        Me.UltraCheckEditor1.Size = New System.Drawing.Size(31, 25)
        Me.UltraCheckEditor1.TabIndex = 14
        '
        'splDetail
        '
        Me.splDetail.AnimationDelay = 20
        Me.splDetail.AnimationStep = 20
        Me.splDetail.BorderStyle3D = System.Windows.Forms.Border3DStyle.Flat
        Me.splDetail.ControlToHide = Me.pnlDetail
        Me.splDetail.Dock = System.Windows.Forms.DockStyle.Top
        Me.splDetail.ExpandParentForm = False
        Me.splDetail.Location = New System.Drawing.Point(3, 212)
        Me.splDetail.Name = "splDetail"
        Me.splDetail.TabIndex = 7
        Me.splDetail.TabStop = False
        Me.splDetail.UseAnimations = False
        Me.splDetail.VisualStyle = NJFLib.Controls.VisualStyles.Mozilla
        '
        'pnlDetail
        '
        Me.pnlDetail.Controls.Add(Me.GroupBox5)
        Me.pnlDetail.Controls.Add(Me.lblTongCong)
        Me.pnlDetail.Controls.Add(Me.Label2)
        Me.pnlDetail.Controls.Add(Me.lblTongSoNu)
        Me.pnlDetail.Controls.Add(Me.Label3)
        Me.pnlDetail.Controls.Add(Me.lblTongSoNam)
        Me.pnlDetail.Controls.Add(Me.Label1)
        Me.pnlDetail.Controls.Add(Me.GroupBox3)
        Me.pnlDetail.Controls.Add(Me.GroupBox2)
        Me.pnlDetail.Controls.Add(Me.GroupBox1)
        Me.pnlDetail.Controls.Add(Me.XpCaption1)
        Me.pnlDetail.Controls.Add(Me.lblAn)
        Me.pnlDetail.Controls.Add(Me.GroupBox4)
        Me.pnlDetail.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlDetail.Location = New System.Drawing.Point(3, 0)
        Me.pnlDetail.Name = "pnlDetail"
        Me.pnlDetail.Size = New System.Drawing.Size(982, 212)
        Me.pnlDetail.TabIndex = 0
        '
        'GroupBox5
        '
        Me.GroupBox5.BackColor = System.Drawing.SystemColors.Control
        Me.GroupBox5.Controls.Add(Me.lblTimThay)
        Me.GroupBox5.Controls.Add(Me.lblDS)
        Me.GroupBox5.Controls.Add(Me.Label5)
        Me.GroupBox5.Controls.Add(Me.Label4)
        Me.GroupBox5.Controls.Add(Me.txtDS)
        Me.GroupBox5.ForeColor = System.Drawing.Color.DarkBlue
        Me.GroupBox5.Location = New System.Drawing.Point(544, 81)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(272, 107)
        Me.GroupBox5.TabIndex = 36
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Dán danh sách nhân viên cần kết nạp vào đây"
        '
        'lblTimThay
        '
        Me.lblTimThay.AutoSize = True
        Me.lblTimThay.Location = New System.Drawing.Point(208, 46)
        Me.lblTimThay.Name = "lblTimThay"
        Me.lblTimThay.Size = New System.Drawing.Size(0, 13)
        Me.lblTimThay.TabIndex = 41
        '
        'lblDS
        '
        Me.lblDS.AutoSize = True
        Me.lblDS.Location = New System.Drawing.Point(208, 26)
        Me.lblDS.Name = "lblDS"
        Me.lblDS.Size = New System.Drawing.Size(0, 13)
        Me.lblDS.TabIndex = 40
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(143, 26)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(62, 13)
        Me.Label5.TabIndex = 39
        Me.Label5.Text = "Danh sách:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(155, 46)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(50, 13)
        Me.Label4.TabIndex = 38
        Me.Label4.Text = "Tìm thấy:"
        '
        'txtDS
        '
        Me.txtDS.Location = New System.Drawing.Point(28, 26)
        Me.txtDS.Multiline = True
        Me.txtDS.Name = "txtDS"
        Me.txtDS.Size = New System.Drawing.Size(109, 45)
        Me.txtDS.TabIndex = 37
        '
        'lblTongCong
        '
        Me.lblTongCong.AutoSize = True
        Me.lblTongCong.Location = New System.Drawing.Point(273, 194)
        Me.lblTongCong.Name = "lblTongCong"
        Me.lblTongCong.Size = New System.Drawing.Size(0, 13)
        Me.lblTongCong.TabIndex = 35
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(215, 193)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(62, 13)
        Me.Label2.TabIndex = 34
        Me.Label2.Text = "Tộng cộng:"
        '
        'lblTongSoNu
        '
        Me.lblTongSoNu.AutoSize = True
        Me.lblTongSoNu.Location = New System.Drawing.Point(176, 192)
        Me.lblTongSoNu.Name = "lblTongSoNu"
        Me.lblTongSoNu.Size = New System.Drawing.Size(0, 13)
        Me.lblTongSoNu.TabIndex = 33
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(115, 192)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(64, 13)
        Me.Label3.TabIndex = 33
        Me.Label3.Text = "Tổng số nữ:"
        '
        'lblTongSoNam
        '
        Me.lblTongSoNam.AutoSize = True
        Me.lblTongSoNam.Location = New System.Drawing.Point(78, 192)
        Me.lblTongSoNam.Name = "lblTongSoNam"
        Me.lblTongSoNam.Size = New System.Drawing.Size(0, 13)
        Me.lblTongSoNam.TabIndex = 33
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 192)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(72, 13)
        Me.Label1.TabIndex = 33
        Me.Label1.Text = "Tổng số nam:"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.dtdNgayVaoDoan)
        Me.GroupBox3.Controls.Add(Me.UltraCheckEditor1)
        Me.GroupBox3.ForeColor = System.Drawing.Color.DarkBlue
        Me.GroupBox3.Location = New System.Drawing.Point(9, 135)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(193, 54)
        Me.GroupBox3.TabIndex = 31
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Ngày kết nạp"
        '
        'dtdNgayVaoDoan
        '
        Me.dtdNgayVaoDoan.CustomFormat = "yyyy-MM-dd"
        Me.dtdNgayVaoDoan.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtdNgayVaoDoan.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtdNgayVaoDoan.Location = New System.Drawing.Point(16, 21)
        Me.dtdNgayVaoDoan.Name = "dtdNgayVaoDoan"
        Me.dtdNgayVaoDoan.Size = New System.Drawing.Size(155, 24)
        Me.dtdNgayVaoDoan.TabIndex = 25
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtSoQD)
        Me.GroupBox2.ForeColor = System.Drawing.Color.DarkBlue
        Me.GroupBox2.Location = New System.Drawing.Point(9, 78)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(193, 56)
        Me.GroupBox2.TabIndex = 25
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Số quyết định"
        '
        'txtSoQD
        '
        Me.txtSoQD.Location = New System.Drawing.Point(15, 19)
        Me.txtSoQD.Multiline = True
        Me.txtSoQD.Name = "txtSoQD"
        Me.txtSoQD.Size = New System.Drawing.Size(155, 23)
        Me.txtSoQD.TabIndex = 24
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtMaNv)
        Me.GroupBox1.Controls.Add(Me.lblTenNhanVien)
        Me.GroupBox1.ForeColor = System.Drawing.Color.DarkBlue
        Me.GroupBox1.Location = New System.Drawing.Point(9, 30)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(357, 46)
        Me.GroupBox1.TabIndex = 30
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Mã Nhân viên "
        '
        'txtMaNv
        '
        Me.txtMaNv.Location = New System.Drawing.Point(15, 15)
        Me.txtMaNv.Multiline = True
        Me.txtMaNv.Name = "txtMaNv"
        Me.txtMaNv.Size = New System.Drawing.Size(137, 22)
        Me.txtMaNv.TabIndex = 24
        '
        'lblTenNhanVien
        '
        Me.lblTenNhanVien.AutoSize = True
        Me.lblTenNhanVien.Location = New System.Drawing.Point(158, 29)
        Me.lblTenNhanVien.Name = "lblTenNhanVien"
        Me.lblTenNhanVien.Size = New System.Drawing.Size(0, 13)
        Me.lblTenNhanVien.TabIndex = 26
        '
        'XpCaption1
        '
        Me.XpCaption1.Dock = System.Windows.Forms.DockStyle.Top
        Me.XpCaption1.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold)
        Me.XpCaption1.InactiveGradientHighColor = System.Drawing.Color.CornflowerBlue
        Me.XpCaption1.InactiveGradientLowColor = System.Drawing.Color.RoyalBlue
        Me.XpCaption1.Location = New System.Drawing.Point(0, 0)
        Me.XpCaption1.Name = "XpCaption1"
        Me.XpCaption1.Size = New System.Drawing.Size(982, 24)
        Me.XpCaption1.TabIndex = 4
        Me.XpCaption1.Text = "KẾT NẠP ĐOÀN VIÊN MỚI"
        '
        'lblAn
        '
        Me.lblAn.AutoSize = True
        Me.lblAn.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.lblAn.Location = New System.Drawing.Point(391, 192)
        Me.lblAn.Name = "lblAn"
        Me.lblAn.Size = New System.Drawing.Size(0, 13)
        Me.lblAn.TabIndex = 23
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.txtGhiChu)
        Me.GroupBox4.ForeColor = System.Drawing.Color.DarkBlue
        Me.GroupBox4.Location = New System.Drawing.Point(208, 81)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(330, 107)
        Me.GroupBox4.TabIndex = 32
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Ghi chú"
        '
        'txtGhiChu
        '
        Me.txtGhiChu.Location = New System.Drawing.Point(27, 19)
        Me.txtGhiChu.Multiline = True
        Me.txtGhiChu.Name = "txtGhiChu"
        Me.txtGhiChu.Size = New System.Drawing.Size(269, 52)
        Me.txtGhiChu.TabIndex = 27
        '
        '_frmHDLD_Toolbars_Dock_Area_Bottom
        '
        Me._frmHDLD_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmHDLD_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmHDLD_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmHDLD_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmHDLD_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 453)
        Me._frmHDLD_Toolbars_Dock_Area_Bottom.Name = "_frmHDLD_Toolbars_Dock_Area_Bottom"
        Me._frmHDLD_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(988, 0)
        '
        'UltraGroupBox1
        '
        Me.UltraGroupBox1.Controls.Add(Me.pnlList)
        Me.UltraGroupBox1.Controls.Add(Me.splDetail)
        Me.UltraGroupBox1.Controls.Add(Me.pnlDetail)
        Me.UltraGroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraGroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.UltraGroupBox1.Name = "UltraGroupBox1"
        Me.UltraGroupBox1.Size = New System.Drawing.Size(988, 453)
        Me.UltraGroupBox1.TabIndex = 22
        '
        '_frmKetNapDoanVienMoi_Toolbars_Dock_Area_Bottom
        '
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_Bottom.Location = New System.Drawing.Point(0, 0)
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_Bottom.Name = "_frmKetNapDoanVienMoi_Toolbars_Dock_Area_Bottom"
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_Bottom.Size = New System.Drawing.Size(0, 0)
        '
        'UltraToolbarsManager1
        '
        Me.UltraToolbarsManager1.DesignerFlags = 1
        Me.UltraToolbarsManager1.DockWithinContainerBaseType = GetType(System.Windows.Forms.Form)
        Me.UltraToolbarsManager1.ImageListSmall = Me.ImageList1
        UltraToolbar1.DockedColumn = 0
        UltraToolbar1.DockedRow = 0
        UltraToolbar1.FloatingLocation = New System.Drawing.Point(372, 326)
        UltraToolbar1.FloatingSize = New System.Drawing.Size(102, 42)
        UltraToolbar1.NonInheritedTools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {PopupMenuTool1})
        UltraToolbar1.Text = "UltraToolbar1"
        Me.UltraToolbarsManager1.Toolbars.AddRange(New Infragistics.Win.UltraWinToolbars.UltraToolbar() {UltraToolbar1})
        PopupMenuTool2.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {ButtonTool1, ButtonTool2, ButtonTool3, ButtonTool4, ButtonTool5})
        Appearance13.Image = 0
        ButtonTool6.SharedPropsInternal.AppearancesSmall.Appearance = Appearance13
        ButtonTool6.SharedPropsInternal.Caption = "Thêm"
        Appearance14.Image = 1
        ButtonTool7.SharedPropsInternal.AppearancesSmall.Appearance = Appearance14
        ButtonTool7.SharedPropsInternal.Caption = "Sửa"
        Appearance15.Image = 2
        ButtonTool8.SharedPropsInternal.AppearancesSmall.Appearance = Appearance15
        ButtonTool8.SharedPropsInternal.Caption = "Xóa"
        Appearance16.Image = 3
        ButtonTool9.SharedPropsInternal.AppearancesSmall.Appearance = Appearance16
        ButtonTool9.SharedPropsInternal.Caption = "Lưu"
        Appearance17.Image = 4
        ButtonTool10.SharedPropsInternal.AppearancesSmall.Appearance = Appearance17
        ButtonTool10.SharedPropsInternal.Caption = "In"
        Me.UltraToolbarsManager1.Tools.AddRange(New Infragistics.Win.UltraWinToolbars.ToolBase() {PopupMenuTool2, ButtonTool6, ButtonTool7, ButtonTool8, ButtonTool9, ButtonTool10})
        Me.UltraToolbarsManager1.Visible = False
        '
        '_frmKetNapDoanVienMoi_Toolbars_Dock_Area_1_Bottom
        '
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_1_Bottom.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_1_Bottom.BackColor = System.Drawing.SystemColors.Control
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_1_Bottom.DockedPosition = Infragistics.Win.UltraWinToolbars.DockedPosition.Bottom
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_1_Bottom.ForeColor = System.Drawing.SystemColors.ControlText
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_1_Bottom.Location = New System.Drawing.Point(0, 0)
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_1_Bottom.Name = "_frmKetNapDoanVienMoi_Toolbars_Dock_Area_1_Bottom"
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_1_Bottom.Size = New System.Drawing.Size(0, 0)
        Me._frmKetNapDoanVienMoi_Toolbars_Dock_Area_1_Bottom.ToolbarsManager = Me.UltraToolbarsManager1
        '
        'frmKetNapDoanVienMoi
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(988, 453)
        Me.Controls.Add(Me._frmHDLD_Toolbars_Dock_Area_Bottom)
        Me.Controls.Add(Me.UltraGroupBox1)
        Me.Name = "frmKetNapDoanVienMoi"
        Me.Tag = "frmKetNapDoanVienMoi"
        Me.Text = "Kết nạp đoàn viên mới"
        Me.pnlList.ResumeLayout(False)
        CType(Me.dgrBC, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlButton.ResumeLayout(False)
        CType(Me.UltraCheckEditor1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDetail.ResumeLayout(False)
        Me.pnlDetail.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.txtSoQD, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.txtMaNv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        CType(Me.txtGhiChu, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UltraGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraGroupBox1.ResumeLayout(False)
        CType(Me.UltraToolbarsManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents pnlList As System.Windows.Forms.Panel
    Friend WithEvents pnlButton As System.Windows.Forms.Panel
    Friend WithEvents XpCaption2 As SteepValley.Windows.Forms.XPCaption
    Friend WithEvents splDetail As NJFLib.Controls.CollapsibleSplitter
    Friend WithEvents pnlDetail As System.Windows.Forms.Panel
    Friend WithEvents XpCaption1 As SteepValley.Windows.Forms.XPCaption
    Friend WithEvents _frmHDLD_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
    Friend WithEvents UltraGroupBox1 As Infragistics.Win.Misc.UltraGroupBox
    Friend WithEvents tolTip As System.Windows.Forms.ToolTip
    Friend WithEvents UltraGridExcelExporter1 As Infragistics.Win.UltraWinGrid.ExcelExport.UltraGridExcelExporter
    Friend WithEvents UltraToolbarsManager1 As Infragistics.Win.UltraWinToolbars.UltraToolbarsManager
    Friend WithEvents _frmKetNapDoanVienMoi_Toolbars_Dock_Area_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents ToolBar1 As TD.SandBar.ToolBar
    Friend WithEvents btnLayDuLieu As TD.SandBar.ButtonItem
    Friend WithEvents btNhap As TD.SandBar.ButtonItem
    Friend WithEvents btketNap As TD.SandBar.ButtonItem
    Friend WithEvents dtdNgayVaoDoan As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtSoQD As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents txtMaNv As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents lblTenNhanVien As System.Windows.Forms.Label
    Friend WithEvents UltraCheckEditor1 As Infragistics.Win.UltraWinEditors.UltraCheckEditor
    Friend WithEvents lblAn As System.Windows.Forms.Label
    Friend WithEvents ButtonItem1 As TD.SandBar.ButtonItem
    Friend WithEvents ButtonItem2 As TD.SandBar.ButtonItem
    Friend WithEvents btnSuaKetNap As TD.SandBar.ButtonItem
    Friend WithEvents btnXoaKetNap As TD.SandBar.ButtonItem
    Friend WithEvents ButtonItem3 As TD.SandBar.ButtonItem
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents txtGhiChu As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents SaveFileDialog2 As System.Windows.Forms.SaveFileDialog
    Friend WithEvents dgrBC As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents lblTongSoNu As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblTongSoNam As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblTongCong As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents txtDS As TextBox
    Friend WithEvents lblTimThay As Label
    Friend WithEvents lblDS As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents _frmKetNapDoanVienMoi_Toolbars_Dock_Area_1_Bottom As Infragistics.Win.UltraWinToolbars.UltraToolbarsDockArea
    Friend WithEvents btlydo As TD.SandBar.ButtonItem
End Class
