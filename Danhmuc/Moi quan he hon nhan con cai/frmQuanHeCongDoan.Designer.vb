<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmQuanHeCongDoan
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
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmQuanHeCongDoan))
        Dim UltraGridBand1 As Infragistics.Win.UltraWinGrid.UltraGridBand = New Infragistics.Win.UltraWinGrid.UltraGridBand("", -1)
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Me.XpCaption1 = New SteepValley.Windows.Forms.XPCaption
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.chkColamviec = New System.Windows.Forms.CheckBox
        Me.txtSoTheQH = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.dtpNgaySinhQH = New System.Windows.Forms.DateTimePicker
        Me.Label41 = New System.Windows.Forms.Label
        Me.cbMoiQH = New Infragistics.Win.UltraWinEditors.UltraComboEditor
        Me.chkNamSinhQH = New System.Windows.Forms.CheckBox
        Me.lblNgaysinhQH = New System.Windows.Forms.Label
        Me.txtHoTenQH = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.Label52 = New System.Windows.Forms.Label
        Me.txtchuyenmon = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.Label51 = New System.Windows.Forms.Label
        Me.txtChucVu = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.Label43 = New System.Windows.Forms.Label
        Me.txtCVIEC = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.Label56 = New System.Windows.Forms.Label
        Me.txtDiachi = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.txtMANV = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.Label37 = New System.Windows.Forms.Label
        Me.Label39 = New System.Windows.Forms.Label
        Me.txtTENNV = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.txtDV = New Infragistics.Win.UltraWinEditors.UltraTextEditor
        Me.Label38 = New System.Windows.Forms.Label
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.dtpNgaykyHD = New System.Windows.Forms.DateTimePicker
        Me.dtpNgayVaoCD = New System.Windows.Forms.DateTimePicker
        Me.dtpNgayVaoNV = New System.Windows.Forms.DateTimePicker
        Me.dtpNgaySinhNV = New System.Windows.Forms.DateTimePicker
        Me.Label54 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label40 = New System.Windows.Forms.Label
        Me.pnlButton = New System.Windows.Forms.Panel
        Me.ToolBar1 = New TD.SandBar.ToolBar
        Me.btThem = New TD.SandBar.ButtonItem
        Me.btCapNhat = New TD.SandBar.ButtonItem
        Me.btXoa = New TD.SandBar.ButtonItem
        Me.btnExcel = New TD.SandBar.ButtonItem
        Me.btRefresh = New TD.SandBar.ButtonItem
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.XpCaption3 = New SteepValley.Windows.Forms.XPCaption
        Me.dgrBC = New Infragistics.Win.UltraWinGrid.UltraGrid
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog
        Me.UltraGridExcelExporter1 = New Infragistics.Win.UltraWinGrid.ExcelExport.UltraGridExcelExporter(Me.components)
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.txtSoTheQH, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbMoiQH, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtHoTenQH, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        CType(Me.txtchuyenmon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtChucVu, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCVIEC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtDiachi, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMANV, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTENNV, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtDV, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox4.SuspendLayout()
        Me.pnlButton.SuspendLayout()
        CType(Me.dgrBC, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'XpCaption1
        '
        Me.XpCaption1.Dock = System.Windows.Forms.DockStyle.Top
        Me.XpCaption1.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold)
        Me.XpCaption1.InactiveGradientHighColor = System.Drawing.Color.CornflowerBlue
        Me.XpCaption1.InactiveGradientLowColor = System.Drawing.Color.RoyalBlue
        Me.XpCaption1.Location = New System.Drawing.Point(0, 0)
        Me.XpCaption1.Name = "XpCaption1"
        Me.XpCaption1.Size = New System.Drawing.Size(796, 24)
        Me.XpCaption1.TabIndex = 5
        Me.XpCaption1.Text = "Cập Nhật Hồ Sơ Quan Hệ"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox1.Location = New System.Drawing.Point(0, 24)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(796, 287)
        Me.GroupBox1.TabIndex = 6
        Me.GroupBox1.TabStop = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Controls.Add(Me.chkColamviec)
        Me.GroupBox3.Controls.Add(Me.txtSoTheQH)
        Me.GroupBox3.Controls.Add(Me.dtpNgaySinhQH)
        Me.GroupBox3.Controls.Add(Me.Label41)
        Me.GroupBox3.Controls.Add(Me.cbMoiQH)
        Me.GroupBox3.Controls.Add(Me.chkNamSinhQH)
        Me.GroupBox3.Controls.Add(Me.lblNgaysinhQH)
        Me.GroupBox3.Controls.Add(Me.txtHoTenQH)
        Me.GroupBox3.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.ForeColor = System.Drawing.Color.DarkBlue
        Me.GroupBox3.Location = New System.Drawing.Point(3, 202)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(790, 77)
        Me.GroupBox3.TabIndex = 23
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Thông tin quan hệ"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Blue
        Me.Label6.Location = New System.Drawing.Point(11, 29)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(89, 13)
        Me.Label6.TabIndex = 46
        Me.Label6.Text = "Quan hệ với ĐV :"
        '
        'chkColamviec
        '
        Me.chkColamviec.AutoSize = True
        Me.chkColamviec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkColamviec.ForeColor = System.Drawing.Color.Blue
        Me.chkColamviec.Location = New System.Drawing.Point(459, 19)
        Me.chkColamviec.Name = "chkColamviec"
        Me.chkColamviec.Size = New System.Drawing.Size(119, 17)
        Me.chkColamviec.TabIndex = 39
        Me.chkColamviec.Text = "Có làm việc tại Cty :"
        Me.chkColamviec.UseVisualStyleBackColor = True
        '
        'txtSoTheQH
        '
        Me.txtSoTheQH.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSoTheQH.Location = New System.Drawing.Point(584, 15)
        Me.txtSoTheQH.MaxLength = 6
        Me.txtSoTheQH.Name = "txtSoTheQH"
        Me.txtSoTheQH.NullText = "<Số thẻ>"
        Me.txtSoTheQH.Size = New System.Drawing.Size(60, 21)
        Me.txtSoTheQH.TabIndex = 38
        '
        'dtpNgaySinhQH
        '
        Me.dtpNgaySinhQH.CustomFormat = ""
        Me.dtpNgaySinhQH.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpNgaySinhQH.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpNgaySinhQH.Location = New System.Drawing.Point(532, 50)
        Me.dtpNgaySinhQH.Name = "dtpNgaySinhQH"
        Me.dtpNgaySinhQH.Size = New System.Drawing.Size(112, 20)
        Me.dtpNgaySinhQH.TabIndex = 37
        '
        'Label41
        '
        Me.Label41.AutoSize = True
        Me.Label41.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label41.ForeColor = System.Drawing.Color.Blue
        Me.Label41.Location = New System.Drawing.Point(52, 52)
        Me.Label41.Name = "Label41"
        Me.Label41.Size = New System.Drawing.Size(48, 13)
        Me.Label41.TabIndex = 18
        Me.Label41.Text = "Họ tên  :"
        '
        'cbMoiQH
        '
        Me.cbMoiQH.DropDownStyle = Infragistics.Win.DropDownStyle.DropDownList
        Me.cbMoiQH.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbMoiQH.Location = New System.Drawing.Point(104, 22)
        Me.cbMoiQH.Name = "cbMoiQH"
        Me.cbMoiQH.Size = New System.Drawing.Size(226, 21)
        Me.cbMoiQH.TabIndex = 16
        '
        'chkNamSinhQH
        '
        Me.chkNamSinhQH.AutoSize = True
        Me.chkNamSinhQH.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkNamSinhQH.ForeColor = System.Drawing.Color.Blue
        Me.chkNamSinhQH.Location = New System.Drawing.Point(459, 36)
        Me.chkNamSinhQH.Name = "chkNamSinhQH"
        Me.chkNamSinhQH.Size = New System.Drawing.Size(101, 17)
        Me.chkNamSinhQH.TabIndex = 36
        Me.chkNamSinhQH.Text = "Chỉ có năm sinh"
        Me.chkNamSinhQH.UseVisualStyleBackColor = False
        '
        'lblNgaysinhQH
        '
        Me.lblNgaysinhQH.AutoSize = True
        Me.lblNgaysinhQH.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNgaysinhQH.ForeColor = System.Drawing.Color.Blue
        Me.lblNgaysinhQH.Location = New System.Drawing.Point(456, 56)
        Me.lblNgaysinhQH.Name = "lblNgaysinhQH"
        Me.lblNgaysinhQH.Size = New System.Drawing.Size(60, 13)
        Me.lblNgaysinhQH.TabIndex = 35
        Me.lblNgaysinhQH.Text = "Ngày sinh :"
        '
        'txtHoTenQH
        '
        Me.txtHoTenQH.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHoTenQH.Location = New System.Drawing.Point(104, 49)
        Me.txtHoTenQH.MaxLength = 1000
        Me.txtHoTenQH.Name = "txtHoTenQH"
        Me.txtHoTenQH.Size = New System.Drawing.Size(226, 21)
        Me.txtHoTenQH.TabIndex = 19
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.GroupBox5)
        Me.GroupBox2.Controls.Add(Me.GroupBox4)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.ForeColor = System.Drawing.Color.DarkBlue
        Me.GroupBox2.Location = New System.Drawing.Point(3, 16)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(790, 186)
        Me.GroupBox2.TabIndex = 22
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Thông tin đoàn viên"
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.Label52)
        Me.GroupBox5.Controls.Add(Me.txtchuyenmon)
        Me.GroupBox5.Controls.Add(Me.Label51)
        Me.GroupBox5.Controls.Add(Me.txtChucVu)
        Me.GroupBox5.Controls.Add(Me.Label43)
        Me.GroupBox5.Controls.Add(Me.txtCVIEC)
        Me.GroupBox5.Controls.Add(Me.Label56)
        Me.GroupBox5.Controls.Add(Me.txtDiachi)
        Me.GroupBox5.Controls.Add(Me.txtMANV)
        Me.GroupBox5.Controls.Add(Me.Label37)
        Me.GroupBox5.Controls.Add(Me.Label39)
        Me.GroupBox5.Controls.Add(Me.txtTENNV)
        Me.GroupBox5.Controls.Add(Me.txtDV)
        Me.GroupBox5.Controls.Add(Me.Label38)
        Me.GroupBox5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox5.Location = New System.Drawing.Point(9, 19)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(351, 167)
        Me.GroupBox5.TabIndex = 43
        Me.GroupBox5.TabStop = False
        '
        'Label52
        '
        Me.Label52.AutoSize = True
        Me.Label52.ForeColor = System.Drawing.Color.Blue
        Me.Label52.Location = New System.Drawing.Point(22, 142)
        Me.Label52.Name = "Label52"
        Me.Label52.Size = New System.Drawing.Size(73, 13)
        Me.Label52.TabIndex = 30
        Me.Label52.Text = "Chuyên Môn :"
        '
        'txtchuyenmon
        '
        Me.txtchuyenmon.Location = New System.Drawing.Point(95, 138)
        Me.txtchuyenmon.MaxLength = 50
        Me.txtchuyenmon.Name = "txtchuyenmon"
        Me.txtchuyenmon.Size = New System.Drawing.Size(226, 21)
        Me.txtchuyenmon.TabIndex = 32
        '
        'Label51
        '
        Me.Label51.AutoSize = True
        Me.Label51.ForeColor = System.Drawing.Color.Blue
        Me.Label51.Location = New System.Drawing.Point(41, 90)
        Me.Label51.Name = "Label51"
        Me.Label51.Size = New System.Drawing.Size(54, 13)
        Me.Label51.TabIndex = 28
        Me.Label51.Text = "Chức Vụ :"
        '
        'txtChucVu
        '
        Me.txtChucVu.Location = New System.Drawing.Point(95, 86)
        Me.txtChucVu.MaxLength = 50
        Me.txtChucVu.Name = "txtChucVu"
        Me.txtChucVu.Size = New System.Drawing.Size(226, 21)
        Me.txtChucVu.TabIndex = 33
        '
        'Label43
        '
        Me.Label43.AutoSize = True
        Me.Label43.ForeColor = System.Drawing.Color.Blue
        Me.Label43.Location = New System.Drawing.Point(33, 115)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(62, 13)
        Me.Label43.TabIndex = 29
        Me.Label43.Text = "Công Việc :"
        '
        'txtCVIEC
        '
        Me.txtCVIEC.Location = New System.Drawing.Point(95, 111)
        Me.txtCVIEC.MaxLength = 50
        Me.txtCVIEC.Name = "txtCVIEC"
        Me.txtCVIEC.Size = New System.Drawing.Size(226, 21)
        Me.txtCVIEC.TabIndex = 31
        '
        'Label56
        '
        Me.Label56.AutoSize = True
        Me.Label56.ForeColor = System.Drawing.Color.Blue
        Me.Label56.Location = New System.Drawing.Point(48, 63)
        Me.Label56.Name = "Label56"
        Me.Label56.Size = New System.Drawing.Size(47, 13)
        Me.Label56.TabIndex = 26
        Me.Label56.Text = "Địa Chỉ :"
        '
        'txtDiachi
        '
        Me.txtDiachi.Location = New System.Drawing.Point(95, 60)
        Me.txtDiachi.MaxLength = 50
        Me.txtDiachi.Name = "txtDiachi"
        Me.txtDiachi.Size = New System.Drawing.Size(226, 21)
        Me.txtDiachi.TabIndex = 27
        '
        'txtMANV
        '
        Me.txtMANV.Location = New System.Drawing.Point(95, 9)
        Me.txtMANV.MaxLength = 50
        Me.txtMANV.Name = "txtMANV"
        Me.txtMANV.Size = New System.Drawing.Size(68, 21)
        Me.txtMANV.TabIndex = 13
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.ForeColor = System.Drawing.Color.Blue
        Me.Label37.Location = New System.Drawing.Point(17, 12)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(78, 13)
        Me.Label37.TabIndex = 12
        Me.Label37.Text = "Mã nhân viên :"
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.ForeColor = System.Drawing.Color.Blue
        Me.Label39.Location = New System.Drawing.Point(46, 38)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(49, 13)
        Me.Label39.TabIndex = 14
        Me.Label39.Text = "Họ Tên :"
        '
        'txtTENNV
        '
        Me.txtTENNV.Location = New System.Drawing.Point(95, 34)
        Me.txtTENNV.MaxLength = 50
        Me.txtTENNV.Name = "txtTENNV"
        Me.txtTENNV.Size = New System.Drawing.Size(226, 21)
        Me.txtTENNV.TabIndex = 15
        '
        'txtDV
        '
        Me.txtDV.Location = New System.Drawing.Point(237, 9)
        Me.txtDV.MaxLength = 50
        Me.txtDV.Name = "txtDV"
        Me.txtDV.Size = New System.Drawing.Size(84, 21)
        Me.txtDV.TabIndex = 17
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.ForeColor = System.Drawing.Color.Blue
        Me.Label38.Location = New System.Drawing.Point(187, 12)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(45, 13)
        Me.Label38.TabIndex = 16
        Me.Label38.Text = "Đơn Vị :"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.dtpNgaykyHD)
        Me.GroupBox4.Controls.Add(Me.dtpNgayVaoCD)
        Me.GroupBox4.Controls.Add(Me.dtpNgayVaoNV)
        Me.GroupBox4.Controls.Add(Me.dtpNgaySinhNV)
        Me.GroupBox4.Controls.Add(Me.Label54)
        Me.GroupBox4.Controls.Add(Me.Label2)
        Me.GroupBox4.Controls.Add(Me.Label1)
        Me.GroupBox4.Controls.Add(Me.Label40)
        Me.GroupBox4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox4.Location = New System.Drawing.Point(366, 19)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(303, 167)
        Me.GroupBox4.TabIndex = 42
        Me.GroupBox4.TabStop = False
        '
        'dtpNgaykyHD
        '
        Me.dtpNgaykyHD.CustomFormat = ""
        Me.dtpNgaykyHD.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpNgaykyHD.Location = New System.Drawing.Point(119, 87)
        Me.dtpNgaykyHD.Name = "dtpNgaykyHD"
        Me.dtpNgaykyHD.Size = New System.Drawing.Size(156, 20)
        Me.dtpNgaykyHD.TabIndex = 41
        '
        'dtpNgayVaoCD
        '
        Me.dtpNgayVaoCD.CustomFormat = ""
        Me.dtpNgayVaoCD.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpNgayVaoCD.Location = New System.Drawing.Point(120, 63)
        Me.dtpNgayVaoCD.Name = "dtpNgayVaoCD"
        Me.dtpNgayVaoCD.Size = New System.Drawing.Size(155, 20)
        Me.dtpNgayVaoCD.TabIndex = 40
        '
        'dtpNgayVaoNV
        '
        Me.dtpNgayVaoNV.CustomFormat = ""
        Me.dtpNgayVaoNV.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpNgayVaoNV.Location = New System.Drawing.Point(120, 37)
        Me.dtpNgayVaoNV.Name = "dtpNgayVaoNV"
        Me.dtpNgayVaoNV.Size = New System.Drawing.Size(155, 20)
        Me.dtpNgayVaoNV.TabIndex = 39
        '
        'dtpNgaySinhNV
        '
        Me.dtpNgaySinhNV.CustomFormat = ""
        Me.dtpNgaySinhNV.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpNgaySinhNV.Location = New System.Drawing.Point(120, 13)
        Me.dtpNgaySinhNV.Name = "dtpNgaySinhNV"
        Me.dtpNgaySinhNV.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.dtpNgaySinhNV.Size = New System.Drawing.Size(154, 20)
        Me.dtpNgaySinhNV.TabIndex = 38
        Me.dtpNgaySinhNV.Value = New Date(2018, 12, 5, 9, 2, 32, 0)
        '
        'Label54
        '
        Me.Label54.AutoSize = True
        Me.Label54.ForeColor = System.Drawing.Color.Blue
        Me.Label54.Location = New System.Drawing.Point(31, 90)
        Me.Label54.Name = "Label54"
        Me.Label54.Size = New System.Drawing.Size(86, 13)
        Me.Label54.TabIndex = 24
        Me.Label54.Text = "Ngày Ký HDLD :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ForeColor = System.Drawing.Color.Blue
        Me.Label2.Location = New System.Drawing.Point(57, 17)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(60, 13)
        Me.Label2.TabIndex = 22
        Me.Label2.Text = "Ngày sinh :"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.Blue
        Me.Label1.Location = New System.Drawing.Point(6, 65)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(111, 13)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "Ngày vào công đoàn:"
        '
        'Label40
        '
        Me.Label40.AutoSize = True
        Me.Label40.ForeColor = System.Drawing.Color.Blue
        Me.Label40.Location = New System.Drawing.Point(20, 42)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(97, 13)
        Me.Label40.TabIndex = 18
        Me.Label40.Text = "Ngày vào công ty :"
        '
        'pnlButton
        '
        Me.pnlButton.Controls.Add(Me.ToolBar1)
        Me.pnlButton.Controls.Add(Me.XpCaption3)
        Me.pnlButton.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlButton.Location = New System.Drawing.Point(0, 311)
        Me.pnlButton.Name = "pnlButton"
        Me.pnlButton.Size = New System.Drawing.Size(796, 52)
        Me.pnlButton.TabIndex = 8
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
        Me.ToolBar1.Location = New System.Drawing.Point(2, 26)
        Me.ToolBar1.Name = "ToolBar1"
        Me.ToolBar1.Size = New System.Drawing.Size(794, 26)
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
        Me.XpCaption3.Size = New System.Drawing.Size(796, 24)
        Me.XpCaption3.TabIndex = 0
        Me.XpCaption3.Text = "Danh sách nhân viên "
        '
        'dgrBC
        '
        Appearance1.AlphaLevel = CType(1, Short)
        Appearance1.FontData.BoldAsString = "True"
        UltraGridBand1.Header.Appearance = Appearance1
        Me.dgrBC.DisplayLayout.BandsSerializer.Add(UltraGridBand1)
        Me.dgrBC.DisplayLayout.Override.FilterUIType = Infragistics.Win.UltraWinGrid.FilterUIType.FilterRow
        Appearance2.FontData.BoldAsString = "True"
        Me.dgrBC.DisplayLayout.Override.HeaderAppearance = Appearance2
        Me.dgrBC.DisplayLayout.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.None
        Me.dgrBC.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgrBC.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgrBC.Location = New System.Drawing.Point(0, 363)
        Me.dgrBC.Name = "dgrBC"
        Me.dgrBC.Size = New System.Drawing.Size(796, 252)
        Me.dgrBC.TabIndex = 42
        '
        'frmQuanHeCongDoan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(796, 615)
        Me.Controls.Add(Me.dgrBC)
        Me.Controls.Add(Me.pnlButton)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.XpCaption1)
        Me.Name = "frmQuanHeCongDoan"
        Me.Tag = "1frmQuanHeCongDoan"
        Me.Text = "frmQuanHeCongDoan"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.txtSoTheQH, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbMoiQH, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtHoTenQH, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        CType(Me.txtchuyenmon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtChucVu, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCVIEC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtDiachi, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMANV, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTENNV, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtDV, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.pnlButton.ResumeLayout(False)
        CType(Me.dgrBC, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents XpCaption1 As SteepValley.Windows.Forms.XPCaption
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents pnlButton As System.Windows.Forms.Panel
    Friend WithEvents ToolBar1 As TD.SandBar.ToolBar
    Friend WithEvents btThem As TD.SandBar.ButtonItem
    Friend WithEvents btCapNhat As TD.SandBar.ButtonItem
    Friend WithEvents btXoa As TD.SandBar.ButtonItem
    Friend WithEvents btnExcel As TD.SandBar.ButtonItem
    Friend WithEvents btRefresh As TD.SandBar.ButtonItem
    Friend WithEvents XpCaption3 As SteepValley.Windows.Forms.XPCaption
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label52 As System.Windows.Forms.Label
    Friend WithEvents txtchuyenmon As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Label51 As System.Windows.Forms.Label
    Friend WithEvents txtChucVu As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Label43 As System.Windows.Forms.Label
    Friend WithEvents txtCVIEC As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Label56 As System.Windows.Forms.Label
    Friend WithEvents txtDiachi As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Label54 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtMANV As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Label37 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label39 As System.Windows.Forms.Label
    Friend WithEvents txtTENNV As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Label40 As System.Windows.Forms.Label
    Friend WithEvents txtDV As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents Label38 As System.Windows.Forms.Label
    Friend WithEvents chkColamviec As System.Windows.Forms.CheckBox
    Friend WithEvents txtSoTheQH As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents dtpNgaySinhQH As System.Windows.Forms.DateTimePicker
    Friend WithEvents chkNamSinhQH As System.Windows.Forms.CheckBox
    Friend WithEvents lblNgaysinhQH As System.Windows.Forms.Label
    Friend WithEvents Label41 As System.Windows.Forms.Label
    Friend WithEvents txtHoTenQH As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents cbMoiQH As Infragistics.Win.UltraWinEditors.UltraComboEditor
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents dtpNgaykyHD As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpNgayVaoCD As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpNgayVaoNV As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpNgaySinhNV As System.Windows.Forms.DateTimePicker
    Friend WithEvents dgrBC As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
    Friend WithEvents UltraGridExcelExporter1 As Infragistics.Win.UltraWinGrid.ExcelExport.UltraGridExcelExporter
End Class
