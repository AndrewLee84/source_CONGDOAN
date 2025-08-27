Imports Infragistics.Win
Imports Infragistics.Win.Misc
Imports Infragistics.Win.UltraWinEditors
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinTabControl
Imports Infragistics.Win.UltraWinToolbars
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices
Imports NJFLib.Controls
Imports SteepValley.Windows.Forms
Imports System
Imports System.ComponentModel
Imports System.Data
Imports System.Diagnostics
Imports System.Drawing
Imports System.Resources
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms
Imports TD.SandBar
Imports System.DBNull
Imports System.Drawing.Bitmap
Imports System.Configuration
Imports System.Data.SqlClient
Imports Infragistics.Excel
Imports Microsoft.Office.Interop
Imports Infragistics.Documents.Excel


Public Class frmChamLoDoanVien
    Friend WithEvents d As clsDChamLoDoanVien  ' Nested Types
    Friend WithEvents b As clsBChamLoDoanVien
    Public Delegate Sub _errorRaiseEventHandler(ByVal messege As String)
    Dim obj As New objChamLoDoanVien
    Dim Table As New DataTable

    Private Sub btnLuu_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLuu.Activate
        Select Case UltraTabControl1.SelectedTab.Index
            Case 0
                LuuDuLieuThamHoi()
                XoaDuLieu_TH()
                LoadDSThamHoi()
                LoadGridView_TH()
            Case 1
                LuuDuLieuHoanCanh()
                XoaDuLieu_HC()
                LoadDSHoanCanh()
                LoadGridView_HC()
            Case 2
                LuuDuLieuTLV()
                XoaDuLieu_TLV()
                'LoadDSQuyTLV()
                LayDL()
                LoadGridView_TLV()
        End Select
    End Sub

    Private Sub btnXem_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnXem.Activate
        Select Case UltraTabControl1.SelectedTab.Index
            Case 0
                LoadDSThamHoi()
                LoadGridView_TH()
            Case 1
                LoadDSHoanCanh()
                LoadGridView_HC()
            Case 2
                LoadDSQuyTLV()
                LoadGridView_TLV()
                btnNhom.Enabled = True
                btnToanBo.Enabled = True
            Case 3
                LoadDSBinhBau()
                LoadGridView_BB()
        End Select
    End Sub

    Private Sub btnExcel_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExcel.Activate
        If Me.dgrBC.Rows.Count = 0 Then
            MessageBox.Show("Chưa có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            Me.SaveFileDialog1.Filter() = "Excell Files(*.xls)|*.xls|All Files(*.*)|*.*"
            If Me.SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
                Select Case UltraTabControl1.SelectedTab.Index
                    Case 0
                        XuatExcel_TH()
                    Case 1
                        Me.UltraGridExcelExporter1.Export(Me.dgrBC, Me.SaveFileDialog1.FileName)
                        MessageBox.Show("Đã xuất excel xong.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Case 2
                        Me.UltraGridExcelExporter1.Export(Me.dgrBC, Me.SaveFileDialog1.FileName)
                        MessageBox.Show("Đã xuất excel xong.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Case 3
                        Me.UltraGridExcelExporter1.Export(Me.dgrBC, Me.SaveFileDialog1.FileName)
                        MessageBox.Show("Đã xuất excel xong.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Select
            End If
        End If
    End Sub

    Private Sub LuuDuLieuThamHoi()
        Me.dgrBC.UpdateData()
        Dim frm As New frmTienTHDV
        frm.ShowDialog()
        If Me.txtMaNV_TH.Text = "" Or Me.txtMaTTCD.Text = "" Then
            MessageBox.Show("Mã Nhân Viên Không Được Để Trống!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        Else
            If frm.flag = True Then
                obj.MANV = Me.txtMaNV_TH.Text
                obj.MATTCD = Me.txtMaTTCD.Text
                obj.TENTTCD = Me.txtTenTTCD.Text
                obj.DVTTCD = Me.txtDVTTCD.Text
                obj.THANG = CDate(Me.dtpThamHoi.Value).Year.ToString + "/" + CDate(Me.dtpThamHoi.Value).Month.ToString + "/" + CDate(Me.dtpThamHoi.Value).Day.ToString
                obj.TIENKH = frm.TienKH
                obj.TIENTSL1 = frm.TienTSL1
                obj.TIENTSL2 = frm.TienTSL2
                obj.TIENBHXH = frm.TienBHXH
                obj.TIENST = frm.TienST
                obj.TIENNAMVIEN = frm.TienNamVien
                obj.TIENPHAUTHUAT = frm.TienPhauThuat
                obj.TIENKHHGD = frm.TienKHHGD
                obj.TIENDAMTANG = frm.TienDamTang
                obj.TIENKHOKHAN = frm.TienKhoKhan

                obj.CHONBANG = 1
                Me.b = New clsBChamLoDoanVien
                Table = Me.b.LoadDS(obj)
                If Table.Rows.Count > 0 Then
                    Me.b.UpdateInfo(obj)
                    MessageBox.Show("Update Thành Công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    Me.b.InsertInfo(obj)
                    MessageBox.Show("Lưu Thành Công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        End If
    End Sub

    Private Sub LuuDuLieuHoanCanh()

        If Me.txtMaNV_HC.Text = "" Then
            MessageBox.Show("Mã Nhân Viên Không Được Để Trống!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        Else
            obj.MANV = Me.txtMaNV_HC.Text
            obj.THANG = CDate(Me.dtpHoanCanh.Value).Year.ToString
            If radNgheo.Checked = True Then
                obj.NGHEO = 1
            Else
                obj.NGHEO = 0
            End If
            If radCanNgheo.Checked = True Then
                obj.CANNGHEO = 1
            Else
                obj.CANNGHEO = 0
            End If
            obj.GHICHU = txtgc.Text.Trim
            obj.ngayphatqua = dtpngayphat.Text
            obj.CHONBANG = 2
            Me.b = New clsBChamLoDoanVien
            Table = Me.b.LoadDS(obj)
            If Table.Rows.Count > 0 Then
                If (MessageBox.Show(("Đoàn Viên Đã Được Thêm!. Bạn có muốn cập nhật dữ liệu của nhân viên có số thẻ " & obj.MANV & " trong năm " & CDate(Me.dtpTLV.Value).Year.ToString & " ?"), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
                    Me.b.UpdateInfo(obj)
                End If
            Else
                Me.b.InsertInfo(obj)
                MessageBox.Show("Lưu Thành Công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
    End Sub

    Private Sub LuuDuLieuTLV()
        If Me.txtMaNV_TLV.Text = "" Then
            MessageBox.Show("Mã Nhân Viên Không Được Để Trống!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        Else
            obj.MANV = Me.txtMaNV_TLV.Text
            obj.THANG = CDate(Me.dtpTLV.Value).Year.ToString
            If Me.txtSoTien_TLV.Text = "" Then
                obj.SOTIEN = 0
            Else
                obj.SOTIEN = Me.txtSoTien_TLV.Text.ToString
            End If
            obj.GHICHU = Me.txtGhiChu.Text
            obj.CHONBANG = 3
            Me.b = New clsBChamLoDoanVien
            Table = Me.b.LoadDS(obj)
            If Table.Rows.Count > 0 Then
                'MessageBox.Show("Đoàn Viên Đã Được Thêm!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                'Exit Sub
                Me.b.UpdateInfo(obj)
                MessageBox.Show("Đã Update", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                Me.b.InsertInfo(obj)
                MessageBox.Show("Lưu Thành Công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
    End Sub

    Public Sub LoadDSThamHoi()
        Me.b = New clsBChamLoDoanVien
        Dim tungay, denngay As String

        tungay = CDate(Me.dtpThamHoi_TN.Value).Year.ToString + "/" + CDate(Me.dtpThamHoi_TN.Value).Month.ToString + "/" + CDate(Me.dtpThamHoi_TN.Value).Day.ToString
        denngay = CDate(Me.dtpThamHoi_DN.Value).Year.ToString + "/" + CDate(Me.dtpThamHoi_DN.Value).Month.ToString + "/" + CDate(Me.dtpThamHoi_DN.Value).Day.ToString

        Dim SqlParam As SqlParameter() = {New SqlParameter("@TUNGAY", SqlDbType.Text), _
                                          New SqlParameter("@DENNGAY", SqlDbType.Text)}

        SqlParam(0).Value = tungay
        SqlParam(1).Value = denngay
        Me.dgrBC.DataSource = Me.b.getTableProcedure_CoThamSo("LOADDS_THAMHOI_DOANVIEN", SqlParam)

    End Sub

    Public Sub LoadDSHoanCanh()
        Me.b = New clsBChamLoDoanVien
        Dim nam As String
        nam = CDate(Me.dtpHoanCanh.Value).Year.ToString
        obj.THANG = nam
        Dim SqlParam As SqlParameter() = {New SqlParameter("@NAM", SqlDbType.Text), _
                                          New SqlParameter("@NGHEO", SqlDbType.Bit), _
                                          New SqlParameter("@CANNGHEO", SqlDbType.Bit), _
                                          New SqlParameter("@ALL", SqlDbType.Bit)}
        SqlParam(0).Value = obj.THANG
        If radNgheo.Checked = True Then
            SqlParam(1).Value = 1
            SqlParam(2).Value = 0
            SqlParam(3).Value = 0
        ElseIf radCanNgheo.Checked = True Then
            SqlParam(1).Value = 0
            SqlParam(2).Value = 1
            SqlParam(3).Value = 0
        Else
            SqlParam(1).Value = 0
            SqlParam(2).Value = 0
            SqlParam(3).Value = 1
        End If

        Dim Tb As DataTable
        obj.CHONBANG = 5
        If radNgheo.Checked = True Then
            obj.NGHEO = True
            obj.CANNGHEO = False
        ElseIf radCanNgheo.Checked = True Then
            obj.CANNGHEO = True
            obj.NGHEO = False
        Else
            obj.NGHEO = False
            obj.CANNGHEO = False
        End If
        Tb = Me.b.LoadDS(obj)
        If Tb.Rows.Count > 0 Then
            Me.txtTongDVN_CN.Text = Tb.Rows(0).Item("TONGSO").ToString
            Me.txtNgheo.Text = Tb.Rows(0).Item("NGHEO").ToString
            Me.txtCanNgheo.Text = Tb.Rows(0).Item("CANNGHEO").ToString
            Me.txtKhmer.Text = Tb.Rows(0).Item("KHOME").ToString
        End If
        Me.dgrBC.DataSource = Me.b.getTableProcedure_CoThamSo("LOADDS_HOANCANH_DOANVIEN", SqlParam)
    End Sub

    Public Sub LoadDSQuyTLV()
        Me.b = New clsBChamLoDoanVien
        Dim nam As String
        nam = CDate(Me.dtpTLV.Value).Year.ToString
        obj.THANG = nam
        Dim SqlParam As SqlParameter() = {New SqlParameter("@NAM", SqlDbType.Text)}
        SqlParam(0).Value = obj.THANG
        Me.dgrBC.DataSource = Me.b.getTableProcedure_CoThamSo("LOADDS_QUYTLV_DOANVIEN", SqlParam)
    End Sub

    Public Sub LoadDSBinhBau()
        Me.b = New clsBChamLoDoanVien
        Dim nam As String
        nam = CDate(Me.dtpBB.Value).Year.ToString
        obj.THANG = nam
        Dim SqlParam As SqlParameter() = {New SqlParameter("@NAM", SqlDbType.Text)}
        SqlParam(0).Value = obj.THANG
        Me.dgrBC.DataSource = Me.b.getTableProcedure_CoThamSo("LOADDS_BINHBAU_DOANVIEN", SqlParam)
    End Sub

    Public Sub LayDL()
        Me.b = New clsBChamLoDoanVien
        Me.dgrBC.DataSource = Me.b.getTableProcedure("LAYDL_QUYTLV_DOANVIEN")
        If Me.dgrBC.Rows.Count <= 0 Then
            MessageBox.Show("Không Có Dữ Liệu", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        Else
            LoadGridView_TLV()
        End If
    End Sub

    Private Sub LoadGridView_TH()
        Dim i As Integer
        For i = 0 To dgrBC.DisplayLayout.Bands(0).Columns.Count - 1
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).CellActivation = Activation.NoEdit
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).CellAppearance.TextVAlign = Infragistics.Win.VAlign.Middle
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).Header.Appearance.TextHAlign = HAlign.Center
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).Header.Appearance.TextVAlign = VAlign.Middle
        Next
        
        Me.dgrBC.DisplayLayout.Bands(0).Override.CellClickAction = CellClickAction.RowSelect
        Me.dgrBC.DisplayLayout.Override.AllowColSwapping = AllowColSwapping.NotAllowed
        Me.dgrBC.DisplayLayout.Override.AllowColMoving = AllowColMoving.NotAllowed
        Me.dgrBC.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)

        Me.dgrBC.DisplayLayout.Override.HeaderClickAction = HeaderClickAction.Select
        Me.dgrBC.DisplayLayout.Bands(0).Columns("STT").Header.Caption = "STT"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_TEN_TTCD").Header.Caption = "Họ và tên TTCĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_MA_TTCD").Header.Caption = "Số thẻ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_DV_TTCD").Header.Caption = "Đơn vị"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ten").Header.Caption = "Họ và tên ĐV"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_MANV").Header.Caption = "Số thẻ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("DV_MA").Header.Caption = "Đơn vị"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_THANGNAM").Header.Caption = "Ngày"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("SOTAIKHOAN").Header.Caption = "Số Tài Khoản"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_TIENKH").Header.Caption = "Kết Hôn"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_TIENTS_L1").Header.Caption = "Thai Sản Lần 1"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_TIENTS_L2").Header.Caption = "Thai Sản Lần 2"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_TIENB_BHXH").Header.Caption = "BHXH"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_TIENB_SAYTHAI").Header.Caption = "Sẩy Thai"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_TIENB_NAMVIEN").Header.Caption = "Nằm Viện"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_TIENB_PHAUTHUAT").Header.Caption = "Phẩu Thuật"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_TIENKHHGD").Header.Caption = "Kế Hoạch Hóa GĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_TIENDAMTANG").Header.Caption = "Đám Tang"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_TIENKHOKHAN").Header.Caption = "Khó Khăn"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("TONGCONG").Header.Caption = "Tổng Cộng"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_KYNHAN").Header.Caption = "Ký Nhận"

        Dim band As UltraGridBand = Me.dgrBC.DisplayLayout.Bands.Item(0)
        band.Layout.Override.CellAppearance.BorderColor = Color.Black
        band.Layout.Override.RowAppearance.BorderColor = Color.Black
        band.Layout.Override.FilterUIType = FilterUIType.FilterRow
        band.Layout.Override.FilterEvaluationTrigger = FilterEvaluationTrigger.OnCellValueChange
        band.Layout.Override.FilterOperatorLocation = FilterOperatorLocation.WithOperand
        band.Layout.Override.FilterOperatorDefaultValue = FilterOperatorDefaultValue.StartsWith
        band.Layout.Override.FilterClearButtonLocation = FilterClearButtonLocation.RowAndCell
        band.Layout.Override.FilterRowAppearance.BackColor = Color.LightYellow
        band.Layout.Override.FilterRowPrompt = "Nhấn chuột vào đây để lọc dữ liệu..."
        band.Layout.Override.FilterRowPromptAppearance.BackColorAlpha = Alpha.Opaque
        band.Layout.Override.SpecialRowSeparator = SpecialRowSeparator.FilterRow
        band.Layout.Override.SpecialRowSeparatorAppearance.BackColor = Color.FromArgb(233, 242, 199)
        band.Layout.Override.RowSizing = RowSizing.AutoFree
        band.Layout.Override.CellMultiLine = DefaultableBoolean.True
        'band.ColHeaderLines = 2

        Dim columnToSummarize As UltraGridColumn = band.Layout.Bands(0).Columns(3)
        band.Layout.Bands(0).Summaries.Clear()
        Dim summary As SummarySettings = band.Layout.Bands(0).Summaries.Add(SummaryType.Count, columnToSummarize)
        summary.Appearance.TextHAlign = HAlign.Center
        band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        band.SummaryFooterCaption = "Tổng Cộng"


        Dim columnToSummarize1 As UltraGridColumn = band.Layout.Bands(0).Columns("CD_TIENKH")
        Dim summary1 As SummarySettings = band.Layout.Bands(0).Summaries.Add(SummaryType.Sum, columnToSummarize1)
        summary1.Appearance.TextHAlign = HAlign.Center
        summary1.DisplayFormat = "{0}"

        Dim columnToSummarize2 As UltraGridColumn = band.Layout.Bands(0).Columns("CD_TIENTS_L1")
        Dim summary2 As SummarySettings = band.Layout.Bands(0).Summaries.Add(SummaryType.Sum, columnToSummarize2)
        summary2.Appearance.TextHAlign = HAlign.Center
        summary2.DisplayFormat = "{0}"

        Dim columnToSummarize3 As UltraGridColumn = band.Layout.Bands(0).Columns("CD_TIENTS_L2")
        Dim summary3 As SummarySettings = band.Layout.Bands(0).Summaries.Add(SummaryType.Sum, columnToSummarize3)
        summary3.Appearance.TextHAlign = HAlign.Center
        summary3.DisplayFormat = "{0}"

        Dim columnToSummarize4 As UltraGridColumn = band.Layout.Bands(0).Columns("CD_TIENB_BHXH")
        Dim summary4 As SummarySettings = band.Layout.Bands(0).Summaries.Add(SummaryType.Sum, columnToSummarize4)
        summary4.Appearance.TextHAlign = HAlign.Center
        summary4.DisplayFormat = "{0}"

        Dim columnToSummarize5 As UltraGridColumn = band.Layout.Bands(0).Columns("CD_TIENB_SAYTHAI")
        Dim summary5 As SummarySettings = band.Layout.Bands(0).Summaries.Add(SummaryType.Sum, columnToSummarize5)
        summary5.Appearance.TextHAlign = HAlign.Center
        summary5.DisplayFormat = "{0}"

        Dim columnToSummarize6 As UltraGridColumn = band.Layout.Bands(0).Columns("CD_TIENB_NAMVIEN")
        Dim summary6 As SummarySettings = band.Layout.Bands(0).Summaries.Add(SummaryType.Sum, columnToSummarize6)
        summary6.Appearance.TextHAlign = HAlign.Center
        summary6.DisplayFormat = "{0}"

        Dim columnToSummarize7 As UltraGridColumn = band.Layout.Bands(0).Columns("CD_TIENB_PHAUTHUAT")
        Dim summary7 As SummarySettings = band.Layout.Bands(0).Summaries.Add(SummaryType.Sum, columnToSummarize7)
        summary7.Appearance.TextHAlign = HAlign.Center
        summary7.DisplayFormat = "{0}"

        Dim columnToSummarize8 As UltraGridColumn = band.Layout.Bands(0).Columns("CD_TIENKHHGD")
        Dim summary8 As SummarySettings = band.Layout.Bands(0).Summaries.Add(SummaryType.Sum, columnToSummarize8)
        summary8.Appearance.TextHAlign = HAlign.Center
        summary8.DisplayFormat = "{0}"

        Dim columnToSummarize9 As UltraGridColumn = band.Layout.Bands(0).Columns("CD_TIENDAMTANG")
        Dim summary9 As SummarySettings = band.Layout.Bands(0).Summaries.Add(SummaryType.Sum, columnToSummarize9)
        summary9.Appearance.TextHAlign = HAlign.Center
        summary9.DisplayFormat = "{0}"

        Dim columnToSummarize10 As UltraGridColumn = band.Layout.Bands(0).Columns("CD_TIENKHOKHAN")
        Dim summary10 As SummarySettings = band.Layout.Bands(0).Summaries.Add(SummaryType.Sum, columnToSummarize10)
        summary10.Appearance.TextHAlign = HAlign.Center
        summary10.DisplayFormat = "{0}"

        Dim columnToSummarize11 As UltraGridColumn = band.Layout.Bands(0).Columns("TONGCONG")
        Dim summary11 As SummarySettings = band.Layout.Bands(0).Summaries.Add(SummaryType.Sum, columnToSummarize11)
        summary11.Appearance.TextHAlign = HAlign.Center
        summary11.DisplayFormat = "{0}"

        band = Nothing
    End Sub

    Private Sub LoadGridView_HC()
        Dim i As Integer
        For i = 0 To dgrBC.DisplayLayout.Bands(0).Columns.Count - 1
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).CellActivation = Activation.NoEdit
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).CellAppearance.TextVAlign = Infragistics.Win.VAlign.Middle
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).Header.Appearance.TextHAlign = HAlign.Center
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).Header.Appearance.TextVAlign = VAlign.Middle
        Next
        Me.dgrBC.DisplayLayout.Bands(0).Override.CellClickAction = CellClickAction.RowSelect
        Me.dgrBC.DisplayLayout.Override.AllowColSwapping = AllowColSwapping.NotAllowed
        Me.dgrBC.DisplayLayout.Override.AllowColMoving = AllowColMoving.NotAllowed
        Me.dgrBC.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)

        Me.dgrBC.DisplayLayout.Override.HeaderClickAction = HeaderClickAction.Select
        Me.dgrBC.DisplayLayout.Bands(0).Columns("STT").Header.Caption = "編號" & ChrW(10) & "STT"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ten").Header.Caption = "姓名" & ChrW(10) & "Họ và tên"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("DV_MA").Header.Caption = "单位" & ChrW(10) & "Đơn vị"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ma").Header.Caption = "工号" & ChrW(10) & "Số thẻ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_SOQD").Header.Caption = "決定號" & ChrW(10) & "Số QĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("DT_Ten").Header.Caption = "民族" & ChrW(10) & "Dân tộc"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("Nam").Header.Caption = "男" & ChrW(10) & "Nam"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("Nữ").Header.Caption = "女" & ChrW(10) & "Nữ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ngaysinh").Header.Caption = "生日" & ChrW(10) & "Ngày sinh"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CVU_Ten").Header.Caption = "公司职务" & ChrW(10) & "Chức vụ Cty"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_CHUCVUDOAN").Header.Caption = "工团职务" & ChrW(10) & "Chức vụ CĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ngayvao").Header.Caption = "进厂日" & ChrW(10) & "Ngày vào Cty"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_NGAYKHD").Header.Caption = "签合同日" & ChrW(10) & "Ngày ký HĐLĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_NGAYVAODOAN").Header.Caption = "加入團員日" & ChrW(10) & "Ngày vào CĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NGHEO").Header.Caption = "穷" & ChrW(10) & "Nghèo"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CANNGHEO").Header.Caption = "穷近" & ChrW(10) & "Cận Nghèo"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_THANGNAM").Header.Caption = "年" & ChrW(10) & "Năm"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_Ngayphat").Header.Caption = "" & ChrW(10) & "Ngày phát quà"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_Ghichu").Header.Caption = "" & ChrW(10) & "Ghi chú"

        Dim band As UltraGridBand = Me.dgrBC.DisplayLayout.Bands.Item(0)
        band.Layout.Override.FilterUIType = FilterUIType.FilterRow
        band.Layout.Override.FilterEvaluationTrigger = FilterEvaluationTrigger.OnCellValueChange
        band.Layout.Override.FilterOperatorLocation = FilterOperatorLocation.WithOperand
        band.Layout.Override.FilterOperatorDefaultValue = FilterOperatorDefaultValue.StartsWith
        band.Layout.Override.FilterClearButtonLocation = FilterClearButtonLocation.RowAndCell
        band.Layout.Override.FilterRowAppearance.BackColor = Color.LightYellow
        band.Layout.Override.FilterRowPrompt = "Nhấn chuột vào đây để lọc dữ liệu..."
        band.Layout.Override.FilterRowPromptAppearance.BackColorAlpha = Alpha.Opaque
        band.Layout.Override.SpecialRowSeparator = SpecialRowSeparator.FilterRow
        band.Layout.Override.SpecialRowSeparatorAppearance.BackColor = Color.FromArgb(233, 242, 199)
        band.Layout.Override.RowSizing = RowSizing.AutoFree
        band.Layout.Override.CellMultiLine = DefaultableBoolean.True
        band.ColHeaderLines = 2

        Dim columnToSummarize As UltraGridColumn = band.Layout.Bands(0).Columns(3)
        band.Layout.Bands(0).Summaries.Clear()
        Dim summary As SummarySettings = band.Layout.Bands(0).Summaries.Add("Count", SummaryType.Count, columnToSummarize)
        summary.Appearance.TextHAlign = HAlign.Right
        band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        band.SummaryFooterCaption = "Tổng số: "
        band = Nothing
    End Sub

    Private Sub LoadGridView_TLV()
        Dim i As Integer
        For i = 0 To dgrBC.DisplayLayout.Bands(0).Columns.Count - 1
            If i <> 1 Then
                Me.dgrBC.DisplayLayout.Bands(0).Columns(i).CellActivation = Activation.NoEdit
            End If
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).CellAppearance.TextVAlign = Infragistics.Win.VAlign.Middle
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).Header.Appearance.TextHAlign = HAlign.Center
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).Header.Appearance.TextVAlign = VAlign.Middle
        Next

        Me.dgrBC.DisplayLayout.Bands(0).Override.CellClickAction = CellClickAction.Edit

        Me.dgrBC.DisplayLayout.Override.AllowColSwapping = AllowColSwapping.NotAllowed
        Me.dgrBC.DisplayLayout.Override.AllowColMoving = AllowColMoving.NotAllowed
        'Me.dgrBC.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
        Me.dgrBC.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.None)

        Me.dgrBC.DisplayLayout.Override.HeaderClickAction = HeaderClickAction.Select
        Me.dgrBC.DisplayLayout.Bands(0).Columns("STT").Header.Caption = "編號" & ChrW(10) & "STT"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("STT").Width = 50
        Me.dgrBC.DisplayLayout.Bands(0).Columns("1").Header.Caption = ""
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ten").Header.Caption = "姓名" & ChrW(10) & "Họ và tên"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ten").Width = 150
        Me.dgrBC.DisplayLayout.Bands(0).Columns("DV_MA").Header.Caption = "单位" & ChrW(10) & "Đơn vị"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("DV_MA").Width = 80
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ma").Header.Caption = "工号" & ChrW(10) & "Số thẻ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_SOQD").Header.Caption = "決定號" & ChrW(10) & "Số QĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("DT_Ten").Header.Caption = "民族" & ChrW(10) & "Dân tộc"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("Nam").Header.Caption = "男" & ChrW(10) & "Nam"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("Nữ").Header.Caption = "女" & ChrW(10) & "Nữ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ngaysinh").Header.Caption = "生日" & ChrW(10) & "Ngày sinh"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CVU_Ten").Header.Caption = "公司职务" & ChrW(10) & "Chức vụ Cty"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_CHUCVUDOAN").Header.Caption = "工团职务" & ChrW(10) & "Chức vụ CĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ngayvao").Header.Caption = "进厂日" & ChrW(10) & "Ngày vào Cty"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_NGAYKHD").Header.Caption = "签合同日" & ChrW(10) & "Ngày ký HĐLĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_NGAYVAODOAN").Header.Caption = "加入團員日" & ChrW(10) & "Ngày vào CĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_SOTIEN").Header.Caption = "款项分派" & ChrW(10) & "Số Tiền Đóng Góp"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_THANGNAM").Header.Caption = "年" & ChrW(10) & "Năm"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_GHICHU").Header.Caption = "备注" & ChrW(10) & "Ghi Chú"

        Dim band As UltraGridBand = Me.dgrBC.DisplayLayout.Bands.Item(0)
        band.Layout.Override.FilterUIType = FilterUIType.FilterRow
        band.Layout.Override.FilterEvaluationTrigger = FilterEvaluationTrigger.OnCellValueChange
        band.Layout.Override.FilterOperatorLocation = FilterOperatorLocation.WithOperand
        band.Layout.Override.FilterOperatorDefaultValue = FilterOperatorDefaultValue.StartsWith
        band.Layout.Override.FilterClearButtonLocation = FilterClearButtonLocation.RowAndCell
        band.Layout.Override.FilterRowAppearance.BackColor = Color.LightYellow
        band.Layout.Override.FilterRowPrompt = "Nhấn chuột vào đây để lọc dữ liệu..."
        band.Layout.Override.FilterRowPromptAppearance.BackColorAlpha = Alpha.Opaque
        band.Layout.Override.SpecialRowSeparator = SpecialRowSeparator.FilterRow
        band.Layout.Override.SpecialRowSeparatorAppearance.BackColor = Color.FromArgb(233, 242, 199)
        band.Layout.Override.RowSizing = RowSizing.AutoFree
        band.Layout.Override.CellMultiLine = DefaultableBoolean.True
        band.ColHeaderLines = 2

        Dim columnToSummarize As UltraGridColumn = band.Layout.Bands(0).Columns(3)
        band.Layout.Bands(0).Summaries.Clear()
        Dim summary As SummarySettings = band.Layout.Bands(0).Summaries.Add("Count", SummaryType.Count, columnToSummarize)
        summary.Appearance.TextHAlign = HAlign.Right
        band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        band.SummaryFooterCaption = "Tổng số: "
        band = Nothing
    End Sub

    Private Sub LoadGridView_BB()
        Dim i As Integer
        For i = 0 To dgrBC.DisplayLayout.Bands(0).Columns.Count - 1
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).CellActivation = Activation.NoEdit
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).CellAppearance.TextVAlign = Infragistics.Win.VAlign.Middle
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).Header.Appearance.TextHAlign = HAlign.Center
            Me.dgrBC.DisplayLayout.Bands(0).Columns(i).Header.Appearance.TextVAlign = VAlign.Middle
        Next
        Me.dgrBC.DisplayLayout.Bands(0).Override.CellClickAction = CellClickAction.RowSelect
        Me.dgrBC.DisplayLayout.Override.AllowColSwapping = AllowColSwapping.NotAllowed
        Me.dgrBC.DisplayLayout.Override.AllowColMoving = AllowColMoving.NotAllowed
        'Me.dgrBC.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
        Me.dgrBC.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.None)

        Me.dgrBC.DisplayLayout.Override.HeaderClickAction = HeaderClickAction.Select
        Me.dgrBC.DisplayLayout.Bands(0).Columns("STT").Header.Caption = "編號" & ChrW(10) & "STT"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ten").Header.Caption = "姓名" & ChrW(10) & "Họ và tên"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("DV_MA").Header.Caption = "单位" & ChrW(10) & "Đơn vị"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ma").Header.Caption = "工号" & ChrW(10) & "Số thẻ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_SOQD").Header.Caption = "決定號" & ChrW(10) & "Số QĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("DT_Ten").Header.Caption = "民族" & ChrW(10) & "Dân tộc"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("Nam").Header.Caption = "男" & ChrW(10) & "Nam"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("Nữ").Header.Caption = "女" & ChrW(10) & "Nữ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ngaysinh").Header.Caption = "生日" & ChrW(10) & "Ngày sinh"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CVU_Ten").Header.Caption = "公司职务" & ChrW(10) & "Chức vụ Cty"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_CHUCVUDOAN").Header.Caption = "工团职务" & ChrW(10) & "Chức vụ CĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ngayvao").Header.Caption = "进厂日" & ChrW(10) & "Ngày vào Cty"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_NGAYKHD").Header.Caption = "签合同日" & ChrW(10) & "Ngày ký HĐLĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_NGAYVAODOAN").Header.Caption = "加入團員日" & ChrW(10) & "Ngày vào CĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("T1").Header.Caption = "T1"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("T2").Header.Caption = "T2"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("T3").Header.Caption = "T3"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("T4").Header.Caption = "T4"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("T5").Header.Caption = "T5"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("T6").Header.Caption = "T6"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("T7").Header.Caption = "T7"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("T8").Header.Caption = "T8"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("T9").Header.Caption = "T9"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("T10").Header.Caption = "T10"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("T11").Header.Caption = "T11"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("T12").Header.Caption = "T12"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("TCA").Header.Caption = "TC A"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("TCB").Header.Caption = "TC B"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("TCC").Header.Caption = "TC C"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("TCD").Header.Caption = "TC D"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("TCOX").Header.Caption = "TC OX"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("SOTHANGHS").Header.Caption = "月产假数" & ChrW(10) & "SỐ TH HS"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("SONGAYHS").Header.Caption = "日产假数" & ChrW(10) & "SỐ NGÀY HS"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("SOGIOHS").Header.Caption = "小时产假数" & ChrW(10) & "SỐ GIỜ HS"

        Dim band As UltraGridBand = Me.dgrBC.DisplayLayout.Bands.Item(0)
        band.Layout.Override.FilterUIType = FilterUIType.FilterRow
        band.Layout.Override.FilterEvaluationTrigger = FilterEvaluationTrigger.OnCellValueChange
        band.Layout.Override.FilterOperatorLocation = FilterOperatorLocation.WithOperand
        band.Layout.Override.FilterOperatorDefaultValue = FilterOperatorDefaultValue.StartsWith
        band.Layout.Override.FilterClearButtonLocation = FilterClearButtonLocation.RowAndCell
        band.Layout.Override.FilterRowAppearance.BackColor = Color.LightYellow
        band.Layout.Override.FilterRowPrompt = "Nhấn chuột vào đây để lọc dữ liệu..."
        band.Layout.Override.FilterRowPromptAppearance.BackColorAlpha = Alpha.Opaque
        band.Layout.Override.SpecialRowSeparator = SpecialRowSeparator.FilterRow
        band.Layout.Override.SpecialRowSeparatorAppearance.BackColor = Color.FromArgb(233, 242, 199)
        band.Layout.Override.RowSizing = RowSizing.AutoFree
        band.Layout.Override.CellMultiLine = DefaultableBoolean.True
        band.ColHeaderLines = 2

        Dim columnToSummarize As UltraGridColumn = band.Layout.Bands(0).Columns(3)
        band.Layout.Bands(0).Summaries.Clear()
        Dim summary As SummarySettings = band.Layout.Bands(0).Summaries.Add("Count", SummaryType.Count, columnToSummarize)
        summary.Appearance.TextHAlign = HAlign.Right
        band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        band.SummaryFooterCaption = "Tổng số: "
        band = Nothing
    End Sub

    Private Sub XuatExcel_TH()
        Dim myWorkbook As New Infragistics.Documents.Excel.Workbook
        Dim myWorksheet As Infragistics.Documents.Excel.Worksheet
        Me.SaveFileDialog1.Filter() = "Excell Files(*.xls)|*.xls|All Files(*.*)|*.*"
        Dim tungay, denngay As String
        tungay = Me.dtpThamHoi_TN.Value.Day.ToString + "/" + Me.dtpThamHoi_TN.Value.Month.ToString + "/" + Me.dtpThamHoi_TN.Value.Year.ToString
        denngay = Me.dtpThamHoi_DN.Value.Day.ToString + "/" + Me.dtpThamHoi_DN.Value.Month.ToString + "/" + Me.dtpThamHoi_DN.Value.Year.ToString
        Try
            myWorksheet = myWorkbook.Worksheets.Add("THĐV")
            Dim sheet As Infragistics.Documents.Excel.Worksheet = myWorkbook.Worksheets("THĐV")
            myWorksheet.Rows(0).Cells(1).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(0).Cells(1).CellFormat.Alignment = HorizontalCellAlignment.CenterAcrossSelection
            myWorksheet.Rows(0).Cells(1).CellFormat.ShrinkToFit = ExcelDefaultableBoolean.True
            myWorksheet.Rows(0).Cells(1).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(0).Cells(1).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(0).Cells(1).CellFormat.Font.Height = 300
            myWorksheet.Rows(0).Height = 1200
            myWorksheet.Rows(0).Cells(1).Value = "DANH SÁCH CHI TIỀN THĂM HỎI ĐOÀN VIÊN " & Chr(10) & " TỪ NGÀY  " & tungay & " ĐẾN NGÀY  " & denngay

            myWorksheet.Rows(3).Cells(0).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(3).Cells(0).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(0).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(0).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(3).Cells(0).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(3).Cells(0).CellFormat.Font.Height = 200
            myWorksheet.Rows(3).Height = 500
            myWorksheet.Rows(3).Cells(0).Value = "STT"
            myWorksheet.Rows(3).Cells(0).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(0).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(0).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(0).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(0).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(0).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(0).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(0).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(0).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(0).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(0).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(0).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(1).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(3).Cells(1).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(1).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(1).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(3).Cells(1).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(3).Cells(1).CellFormat.Font.Height = 200
            myWorksheet.Rows(3).Height = 500
            myWorksheet.Rows(3).Cells(1).Value = "Họ tên" & Chr(10) & "TTCĐ"
            myWorksheet.Rows(3).Cells(1).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(1).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(1).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(1).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(1).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(1).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(1).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(1).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(1).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(1).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(1).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(1).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(2).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(3).Cells(2).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(2).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(2).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(3).Cells(2).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(3).Cells(2).CellFormat.Font.Height = 200
            myWorksheet.Rows(3).Height = 500
            myWorksheet.Rows(3).Cells(2).Value = "Số thẻ"
            myWorksheet.Rows(3).Cells(2).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(2).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(2).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(2).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(2).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(2).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(2).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(2).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(2).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(2).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(2).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(2).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(3).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(3).Cells(3).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(3).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(3).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(3).Cells(3).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(3).Cells(3).CellFormat.Font.Height = 200
            myWorksheet.Rows(3).Height = 500
            myWorksheet.Rows(3).Cells(3).Value = "Đơn Vị"
            myWorksheet.Rows(3).Cells(3).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(3).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(3).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(3).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(3).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(3).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(3).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(3).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(3).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(3).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(3).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(3).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(4).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(3).Cells(4).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(4).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(4).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(3).Cells(4).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(3).Cells(4).CellFormat.Font.Height = 200
            myWorksheet.Rows(3).Height = 500
            myWorksheet.Rows(3).Cells(4).Value = "Họ tên" & Chr(10) & "ĐV được thăm hỏi"
            myWorksheet.Rows(3).Cells(4).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(4).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(4).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(4).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(4).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(4).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(4).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(4).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(4).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(4).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(4).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(4).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(5).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(3).Cells(5).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(5).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(5).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(3).Cells(5).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(3).Cells(5).CellFormat.Font.Height = 200
            myWorksheet.Rows(3).Height = 500
            myWorksheet.Rows(3).Cells(5).Value = "Số thẻ"
            myWorksheet.Rows(3).Cells(5).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(5).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(5).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(5).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(5).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(5).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(5).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(5).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(5).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(5).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(5).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(5).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(6).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(3).Cells(6).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(6).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(6).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(3).Cells(6).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(3).Cells(6).CellFormat.Font.Height = 200
            myWorksheet.Rows(3).Height = 500
            myWorksheet.Rows(3).Cells(6).Value = "Đơn vị"
            myWorksheet.Rows(3).Cells(6).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(6).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(6).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(6).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(6).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(6).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(6).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(6).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(6).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(6).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(6).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(6).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(7).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(3).Cells(7).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(7).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(7).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(3).Cells(7).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(3).Cells(7).CellFormat.Font.Height = 200
            myWorksheet.Rows(3).Height = 500
            myWorksheet.Rows(3).Cells(7).Value = "Ngày"
            myWorksheet.Rows(3).Cells(7).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(7).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(7).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(7).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(7).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(7).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(7).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(7).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(7).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(7).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(7).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(7).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(8).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(3).Cells(8).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(8).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(8).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(3).Cells(8).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(3).Cells(8).CellFormat.Font.Height = 200
            myWorksheet.Rows(3).Height = 500
            myWorksheet.Rows(3).Cells(8).Value = "Tài Khoản"
            myWorksheet.Rows(3).Cells(8).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(8).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(8).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(8).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(8).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(8).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(8).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(8).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(8).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(8).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(8).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(8).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(9).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(3).Cells(9).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(9).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(9).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(3).Cells(9).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(3).Cells(9).CellFormat.Font.Height = 200
            myWorksheet.Rows(3).Height = 500
            myWorksheet.Rows(3).Cells(9).Value = "Chi tiền các mục thăm hỏi"
            myWorksheet.Rows(3).Cells(9).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(9).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(9).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(9).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(2).Cells(9).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(2).Cells(10).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(2).Cells(11).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(2).Cells(12).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(2).Cells(13).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(2).Cells(14).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(2).Cells(15).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(2).Cells(16).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(2).Cells(17).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(2).Cells(18).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(9).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(9).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(9).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(9).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(9).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(9).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(9).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(9).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(10).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(10).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(10).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(10).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(11).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(11).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(11).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(11).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(12).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(12).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(12).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(12).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(13).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(13).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(13).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(13).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(14).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(14).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(14).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(14).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(14).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(14).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(14).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(14).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(15).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(15).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(15).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(15).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(16).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(16).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(16).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(16).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(17).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(17).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(17).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(17).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(19).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(3).Cells(19).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(19).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(19).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(3).Cells(19).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(3).Cells(19).CellFormat.Font.Height = 200
            myWorksheet.Rows(3).Height = 500
            myWorksheet.Rows(3).Cells(19).Value = "Tổng cộng"
            myWorksheet.Rows(3).Cells(19).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(19).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(19).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(19).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(19).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(19).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(19).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(19).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(19).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(19).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(19).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(19).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(3).Cells(20).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(3).Cells(20).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(20).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(3).Cells(20).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(3).Cells(20).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(3).Cells(20).CellFormat.Font.Height = 200
            myWorksheet.Rows(3).Height = 500
            myWorksheet.Rows(3).Cells(20).Value = "Ký Nhận"
            myWorksheet.Rows(3).Cells(20).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(20).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(20).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(3).Cells(20).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(20).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(20).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(20).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(20).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(20).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(20).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(20).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(20).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(9).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(4).Cells(9).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(4).Cells(9).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(4).Cells(9).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(4).Cells(9).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(4).Cells(9).CellFormat.Font.Height = 200
            myWorksheet.Rows(4).Height = 500
            myWorksheet.Rows(4).Cells(9).Value = "Kết hôn"
            myWorksheet.Rows(4).Cells(9).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(9).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(9).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(9).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(10).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(4).Cells(10).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(4).Cells(10).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(4).Cells(10).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(4).Cells(10).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(4).Cells(10).CellFormat.Font.Height = 200
            myWorksheet.Rows(4).Height = 500
            myWorksheet.Rows(4).Cells(10).Value = "Thai sản"
            myWorksheet.Rows(4).Cells(10).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(10).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(10).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(10).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(11).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(4).Cells(11).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(4).Cells(11).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(4).Cells(11).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(4).Cells(11).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(4).Cells(11).CellFormat.Font.Height = 200
            myWorksheet.Rows(4).Height = 500
            myWorksheet.Rows(4).Cells(11).Value = ""
            myWorksheet.Rows(4).Cells(11).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(11).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(11).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(11).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(12).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(4).Cells(12).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(4).Cells(12).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(4).Cells(12).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(4).Cells(12).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(4).Cells(12).CellFormat.Font.Height = 200
            myWorksheet.Rows(4).Height = 500
            myWorksheet.Rows(4).Cells(12).Value = "Bệnh"
            myWorksheet.Rows(4).Cells(12).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(12).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(12).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(12).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(16).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(4).Cells(16).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(4).Cells(16).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(4).Cells(16).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(4).Cells(16).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(4).Cells(16).CellFormat.Font.Height = 200
            myWorksheet.Rows(4).Height = 500
            myWorksheet.Rows(4).Cells(16).Value = "Kế hoạch hóa GĐ"
            myWorksheet.Rows(4).Cells(16).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(16).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(16).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(16).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(16).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(16).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(16).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(16).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(17).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(4).Cells(17).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(4).Cells(17).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(4).Cells(17).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(4).Cells(17).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(4).Cells(17).CellFormat.Font.Height = 200
            myWorksheet.Rows(4).Height = 500
            myWorksheet.Rows(4).Cells(17).Value = "Đám tang"
            myWorksheet.Rows(4).Cells(17).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(17).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(17).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(17).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(17).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(17).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(17).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(17).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(4).Cells(18).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(4).Cells(18).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(4).Cells(18).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(4).Cells(18).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(4).Cells(18).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(4).Cells(18).CellFormat.Font.Height = 200
            myWorksheet.Rows(4).Height = 500
            myWorksheet.Rows(4).Cells(18).Value = "Khó khăn"
            myWorksheet.Rows(4).Cells(18).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(18).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(18).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(4).Cells(18).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(18).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(18).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(18).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(18).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(10).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(5).Cells(10).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(5).Cells(10).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(5).Cells(10).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(5).Cells(10).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(5).Cells(10).CellFormat.Font.Height = 200
            myWorksheet.Rows(5).Height = 500
            myWorksheet.Rows(5).Cells(10).Value = "Lần 1"
            myWorksheet.Rows(5).Cells(10).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(10).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(10).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(10).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(11).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(5).Cells(11).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(5).Cells(11).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(5).Cells(11).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(5).Cells(11).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(5).Cells(11).CellFormat.Font.Height = 200
            myWorksheet.Rows(5).Height = 500
            myWorksheet.Rows(5).Cells(11).Value = "Lần 2"
            myWorksheet.Rows(5).Cells(11).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(11).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(11).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(11).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(12).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(5).Cells(12).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(5).Cells(12).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(5).Cells(12).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(5).Cells(12).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(5).Cells(12).CellFormat.Font.Height = 200
            myWorksheet.Rows(5).Height = 500
            myWorksheet.Rows(5).Cells(12).Value = "BHXH"
            myWorksheet.Rows(5).Cells(12).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(12).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(12).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(12).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(13).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(5).Cells(13).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(5).Cells(13).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(5).Cells(13).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(5).Cells(13).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(5).Cells(13).CellFormat.Font.Height = 200
            myWorksheet.Rows(5).Height = 500
            myWorksheet.Rows(5).Cells(13).Value = "Dọa-Sẩy thai"
            myWorksheet.Rows(5).Cells(13).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(13).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(13).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(13).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(14).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(5).Cells(14).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(5).Cells(14).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(5).Cells(14).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(5).Cells(14).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(5).Cells(14).CellFormat.Font.Height = 200
            myWorksheet.Rows(5).Height = 500
            myWorksheet.Rows(5).Cells(14).Value = "Nằm viện"
            myWorksheet.Rows(5).Cells(14).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(14).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(14).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(14).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin

            myWorksheet.Rows(5).Cells(15).CellFormat.Font.Name = "Arial"
            myWorksheet.Rows(5).Cells(15).CellFormat.Font.Bold = ExcelDefaultableBoolean.True
            myWorksheet.Rows(5).Cells(15).CellFormat.WrapText = ExcelDefaultableBoolean.True
            myWorksheet.Rows(5).Cells(15).CellFormat.VerticalAlignment = VerticalCellAlignment.Center
            myWorksheet.Rows(5).Cells(15).CellFormat.Alignment = HorizontalCellAlignment.Center
            myWorksheet.Rows(5).Cells(15).CellFormat.Font.Height = 200
            myWorksheet.Rows(5).Height = 500
            myWorksheet.Rows(5).Cells(15).Value = "Phẩu thuật"
            myWorksheet.Rows(5).Cells(15).CellFormat.LeftBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(15).CellFormat.RightBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(15).CellFormat.BottomBorderStyle = CellBorderLineStyle.Thin
            myWorksheet.Rows(5).Cells(15).CellFormat.TopBorderStyle = CellBorderLineStyle.Thin
            

            sheet.MergedCellsRegions.Add(0, 1, 0, dgrBC.DisplayLayout.Bands(0).Columns.Count - 1)
            sheet.MergedCellsRegions.Add(3, 0, 5, 0)
            sheet.MergedCellsRegions.Add(3, 1, 5, 1)
            sheet.MergedCellsRegions.Add(3, 2, 5, 2)
            sheet.MergedCellsRegions.Add(3, 3, 5, 3)
            sheet.MergedCellsRegions.Add(3, 4, 5, 4)
            sheet.MergedCellsRegions.Add(3, 5, 5, 5)
            sheet.MergedCellsRegions.Add(3, 6, 5, 6)
            sheet.MergedCellsRegions.Add(3, 7, 5, 7)
            sheet.MergedCellsRegions.Add(3, 8, 5, 8)
            sheet.MergedCellsRegions.Add(3, 9, 3, 18)
            sheet.MergedCellsRegions.Add(3, 19, 5, 19)
            sheet.MergedCellsRegions.Add(3, 20, 5, 20)
            sheet.MergedCellsRegions.Add(4, 9, 5, 9)
            sheet.MergedCellsRegions.Add(4, 10, 4, 11)
            sheet.MergedCellsRegions.Add(4, 12, 4, 15)
            sheet.MergedCellsRegions.Add(4, 16, 5, 16)
            sheet.MergedCellsRegions.Add(4, 17, 5, 17)
            sheet.MergedCellsRegions.Add(4, 18, 5, 18)
            sheet.MergedCellsRegions.Add(5, 10, 5, 10)
            sheet.MergedCellsRegions.Add(5, 11, 5, 11)
            sheet.MergedCellsRegions.Add(5, 12, 5, 12)
            sheet.MergedCellsRegions.Add(5, 13, 5, 13)
            sheet.MergedCellsRegions.Add(5, 14, 5, 14)
            sheet.MergedCellsRegions.Add(5, 15, 5, 15)

            Me.UltraGridExcelExporter1.Export(Me.dgrBC, myWorksheet, 5, 0)
            BIFF8Writer.WriteWorkbookToFile(myWorkbook, Me.SaveFileDialog1.FileName)
            MessageBox.Show("Đã xuất file excel xong.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Xuất excel lỗi", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub HienDuLieu_TH()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If ((Not activeRow Is Nothing) AndAlso (activeRow.Index <> -1)) Then
            Me.txtMaNV_TH.Text = activeRow.Cells.Item("CD_MANV").Value.ToString
            Me.txtTenNV_TH.Text = activeRow.Cells.Item("NV_Ten").Value.ToString
            Me.txtDV_TH.Text = activeRow.Cells.Item("DV_MA").Value.ToString
            Me.txtMaTTCD.Text = activeRow.Cells.Item("CD_MA_TTCD").Value.ToString
            Me.txtTenTTCD.Text = activeRow.Cells.Item("CD_TEN_TTCD").Value.ToString
            Me.txtDVTTCD.Text = activeRow.Cells.Item("CD_DV_TTCD").Value.ToString
        End If
    End Sub

    Public Sub HienDuLieu_HC()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If ((Not activeRow Is Nothing) AndAlso (activeRow.Index <> -1)) Then
            Me.txtMaNV_HC.Text = activeRow.Cells.Item("NV_Ma").Value.ToString
            Me.txtTenNV_HC.Text = activeRow.Cells.Item("NV_Ten").Value.ToString
            Me.txtDV_HC.Text = activeRow.Cells.Item("DV_MA").Value.ToString
            Dim Tb As DataTable
            obj.CHONBANG = 5
            If radNgheo.Checked = True Then
                obj.NGHEO = True
            ElseIf radCanNgheo.Checked = True Then
                obj.CANNGHEO = True
            Else
            End If
            Tb = Me.b.LoadDS(obj)
            If Tb.Rows.Count > 0 Then
                Me.txtTongDVN_CN.Text = Tb.Rows(0).Item("TONGSO").ToString
                Me.txtNgheo.Text = Tb.Rows(0).Item("NGHEO").ToString
                Me.txtCanNgheo.Text = Tb.Rows(0).Item("CANNGHEO").ToString
                Me.txtKhmer.Text = Tb.Rows(0).Item("KHOME").ToString
            End If
        End If
    End Sub

    Public Sub HienDuLieu_TLV()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If ((Not activeRow Is Nothing) AndAlso (activeRow.Index <> -1)) Then
            Me.txtMaNV_TLV.Text = activeRow.Cells.Item("NV_Ma").Value.ToString
            Me.txtTenNV_TLV.Text = activeRow.Cells.Item("NV_Ten").Value.ToString
            Me.txtDV_TLV.Text = activeRow.Cells.Item("DV_MA").Value.ToString
            Me.txtSoTien_TLV.Text = activeRow.Cells.Item("CD_SOTIEN").Value.ToString
            Me.txtGhiChu.Text = activeRow.Cells.Item("CD_GHICHU").Value.ToString
            Dim Tb As DataTable
            obj.CHONBANG = 4
            Tb = Me.b.LoadDS(obj)
            If Tb.Rows.Count > 0 Then
                Me.txtTongSoDV.Text = Tb.Rows(0).Item("TONGSO").ToString
                Me.txtTongSoTien.Text = Tb.Rows(0).Item("TONGTIEN").ToString
            End If
        End If
    End Sub

    Public Sub XoaDuLieu_TH()
        Me.txtMaNV_TH.Text = ""
        Me.txtTenNV_TH.Text = ""
        Me.txtDV_TH.Text = ""
        Me.txtMaTTCD.Text = ""
        Me.txtTenTTCD.Text = ""
        Me.txtDVTTCD.Text = ""
    End Sub

    Public Sub XoaDuLieu_HC()
        Me.txtMaNV_HC.Text = ""
        Me.txtTenNV_HC.Text = ""
        Me.txtDV_HC.Text = ""
        Me.txtTongDVN_CN.Text = ""
        Me.txtNgheo.Text = ""
        Me.txtCanNgheo.Text = ""
        Me.txtKhmer.Text = ""
    End Sub

    Public Sub XoaDuLieu_TLV()
        Me.txtMaNV_TLV.Text = ""
        Me.txtTenNV_TLV.Text = ""
        Me.txtDV_TLV.Text = ""
        Me.txtSoTien_TLV.Text = ""
        Me.txtGhiChu.Text = ""
        Me.txtTongSoDV.Text = ""
        Me.txtTongSoTien.Text = ""
    End Sub

    Private Sub dgrBC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dgrBC.Click
        Select Case UltraTabControl1.SelectedTab.Index
            Case 0
                HienDuLieu_TH()
            Case 1
                HienDuLieu_HC()
            Case 2
                HienDuLieu_TLV()
        End Select
    End Sub

    Private Sub dgrBC_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dgrBC.DoubleClick
        Select Case UltraTabControl1.SelectedTab.Index
            Case 0
                XoaDuLieu_TH()
            Case 1
                XoaDuLieu_HC()
            Case 2
                XoaDuLieu_TLV()
        End Select
    End Sub

    Private Sub UltraTabControl1_SelectedTabChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinTabControl.SelectedTabChangedEventArgs) Handles UltraTabControl1.SelectedTabChanged
        Select Case UltraTabControl1.SelectedTab.Index
            Case 0
                XoaDuLieu_TH()
                Me.dgrBC.DataSource = Nothing
                btnLuu.Visible = True
                Me.btnLayDL.Visible = False
                Me.btnNhom.Visible = False
                Me.btnToanBo.Visible = False
                Me.dtpThamHoi_TN.Value = Date.Now
            Case 1
                XoaDuLieu_HC()
                Me.dgrBC.DataSource = Nothing
                btnLuu.Visible = True
                Me.btnLayDL.Visible = False
                Me.btnNhom.Visible = False
                Me.btnToanBo.Visible = False
                Me.dtpHoanCanh.Value = Date.Now
            Case 2
                XoaDuLieu_TLV()
                Me.dgrBC.DataSource = Nothing
                btnLuu.Visible = True
                Me.btnLayDL.Visible = True
                Me.btnNhom.Visible = True
                Me.btnToanBo.Visible = True
                Me.dtpTLV.Value = Date.Now
            Case 3
                Me.dgrBC.DataSource = Nothing
                btnLuu.Visible = False
                Me.btnLayDL.Visible = False
                Me.btnNhom.Visible = False
                Me.btnToanBo.Visible = False
                Me.dtpBB.Value = Date.Now
        End Select
    End Sub

    Private Sub txtSoTien_TH_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Convert.ToInt32(e.KeyChar) <> 8 And Convert.ToInt32(e.KeyChar) <> 46 Then
            If Not Information.IsNumeric(e.KeyChar) Then
                e.KeyChar = ""
                MessageBox.Show("Vui Lòng Không Nhập Ký Tự!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
        End If
    End Sub

    Private Sub txtSoTien_TLV_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSoTien_TLV.KeyPress
        If Convert.ToInt32(e.KeyChar) <> 8 And Convert.ToInt32(e.KeyChar) <> 46 Then
            If Not Information.IsNumeric(e.KeyChar) Then
                e.KeyChar = ""
                MessageBox.Show("Vui Lòng Không Nhập Ký Tự!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
        End If
    End Sub


    Private Sub txtMaTTCD_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtMaTTCD.KeyUp
        If txtMaTTCD.TextLength > 6 Then
            MessageBox.Show("Vui Lòng Nhập Mã Nhân Viên Gồm 6 Ký Tự", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtMaTTCD.Text = ""
        End If
        If txtMaTTCD.TextLength = 6 Then
            Dim Table As DataTable
            obj.MANV = Me.txtMaTTCD.Text
            Me.b = New clsBChamLoDoanVien
            Dim SqlParam As SqlParameter() = {New SqlParameter("@NV_MA", SqlDbType.Text)}
            SqlParam(0).Value = obj.MANV
            Table = Me.b.getTableProcedure_CoThamSo("SP_LOAD_DOANVIEN_THEOMA", SqlParam)
            If Not Table Is Nothing Then
                If Table.Rows.Count > 0 Then
                    If Table.Rows(0).Item("CD_CHUCVUDOAN").ToString = "Tổ Trưởng" Then
                        Me.txtMaTTCD.Text = Table.Rows(0).Item("NV_Ma").ToString
                        Me.txtTenTTCD.Text = Table.Rows(0).Item("NV_Ten").ToString
                        Me.txtDVTTCD.Text = Table.Rows(0).Item("DV_MA").ToString

                    Else
                        MessageBox.Show("Số Thẻ Hiện Không Phải Tổ Trưởng CĐ", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                Else
                    MessageBox.Show("Không Tìm Thấy Số Thẻ", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    XoaDuLieu_TH()
                    Exit Sub
                End If
            End If
        End If
        If txtMaTTCD.TextLength = 0 Then
            XoaDuLieu_TH()
            LoadDSThamHoi()
            LoadGridView_TH()
        End If
    End Sub

    Private Sub txtMaNV_TH_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtMaNV_TH.KeyUp
        If txtMaNV_TH.TextLength > 6 Then
            MessageBox.Show("Vui Lòng Nhập Mã Nhân Viên Gồm 6 Ký Tự", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtMaNV_TH.Text = ""
        End If
        If txtMaNV_TH.TextLength = 6 Then
            Dim Table As DataTable
            obj.MANV = Me.txtMaNV_TH.Text
            Me.b = New clsBChamLoDoanVien
            Dim SqlParam As SqlParameter() = {New SqlParameter("@NV_MA", SqlDbType.Text)}
            SqlParam(0).Value = obj.MANV
            Table = Me.b.getTableProcedure_CoThamSo("SP_LOAD_DOANVIEN_THEOMA", SqlParam)
            If Not Table Is Nothing Then
                If Table.Rows.Count > 0 Then
                    Me.txtMaNV_TH.Text = Table.Rows(0).Item("NV_Ma").ToString
                    Me.txtTenNV_TH.Text = Table.Rows(0).Item("NV_Ten").ToString
                    Me.txtDV_TH.Text = Table.Rows(0).Item("DV_MA").ToString
                Else
                    MessageBox.Show("Không Tìm Thấy Số Thẻ", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    XoaDuLieu_TH()
                    Exit Sub
                End If
            End If
        End If
        If txtMaNV_TH.TextLength = 0 Then
            XoaDuLieu_TH()
            LoadDSThamHoi()
            LoadGridView_TH()
        End If
    End Sub

    Private Sub txtMaNV_HC_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtMaNV_HC.KeyUp
        If txtMaNV_HC.TextLength > 6 Then
            MessageBox.Show("Vui Lòng Nhập Mã Nhân Viên Gồm 6 Ký Tự", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtMaNV_HC.Text = ""
        End If
        If txtMaNV_HC.TextLength = 6 Then
            Dim Table As DataTable
            obj.MANV = Me.txtMaNV_HC.Text
            Me.b = New clsBChamLoDoanVien
            Dim SqlParam As SqlParameter() = {New SqlParameter("@NV_MA", SqlDbType.Text)}
            SqlParam(0).Value = obj.MANV
            Table = Me.b.getTableProcedure_CoThamSo("SP_LOAD_DOANVIEN_THEOMA", SqlParam)
            If Not Table Is Nothing Then
                If Table.Rows.Count > 0 Then
                    Me.txtMaNV_HC.Text = Table.Rows(0).Item("NV_Ma").ToString
                    Me.txtTenNV_HC.Text = Table.Rows(0).Item("NV_Ten").ToString
                    Me.txtDV_HC.Text = Table.Rows(0).Item("DV_MA").ToString
                Else
                    MessageBox.Show("Không Tìm Thấy Số Thẻ", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    XoaDuLieu_HC()
                    Exit Sub
                End If
            End If
        End If
        If txtMaNV_HC.TextLength = 0 Then
            XoaDuLieu_HC()
            LoadDSHoanCanh()
            LoadGridView_HC()
        End If
    End Sub

    Private Sub txtMaNV_TLV_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtMaNV_TLV.KeyUp
        If txtMaNV_TLV.TextLength > 6 Then
            MessageBox.Show("Vui Lòng Nhập Mã Nhân Viên Gồm 6 Ký Tự", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtMaNV_TLV.Text = ""
        End If
        If txtMaNV_TLV.TextLength = 6 Then
            Dim Table As DataTable
            obj.MANV = Me.txtMaNV_TLV.Text
            Me.b = New clsBChamLoDoanVien
            Dim SqlParam As SqlParameter() = {New SqlParameter("@NV_MA", SqlDbType.Text)}
            SqlParam(0).Value = obj.MANV
            Table = Me.b.getTableProcedure_CoThamSo("SP_LOAD_DOANVIEN_THEOMA", SqlParam)
            If Not Table Is Nothing Then
                If Table.Rows.Count > 0 Then
                    Me.txtMaNV_TLV.Text = Table.Rows(0).Item("NV_Ma").ToString
                    Me.txtTenNV_TLV.Text = Table.Rows(0).Item("NV_Ten").ToString
                    Me.txtDV_TLV.Text = Table.Rows(0).Item("DV_MA").ToString
                Else
                    MessageBox.Show("Không Tìm Thấy Số Thẻ", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    XoaDuLieu_TLV()
                    Exit Sub
                End If
            End If
        End If
        If txtMaNV_TLV.TextLength = 0 Then
            XoaDuLieu_TLV()
            LoadDSQuyTLV()
            LoadGridView_TLV()
        End If
    End Sub

    Private Sub btnLayDL_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLayDL.Activate
        Me.dgrBC.DataSource = Nothing
        LayDL()
        btnNhom.Enabled = True
        btnToanBo.Enabled = True
    End Sub

    Private Sub btnNhom_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNhom.Activate
        Me.dgrBC.UpdateData()
        Dim frm As New frmTienTLV
        frm.ShowDialog()
        If frm.flag = True Then
            Dim i As Integer = 0
            While i <= Me.dgrBC.Rows.Count - 1
                If Me.dgrBC.Rows(i).Cells(1).Value = True Then
                    obj.CHONBANG = 3
                    obj.MANV = Me.dgrBC.Rows(i).Cells("NV_Ma").Value.ToString
                    obj.THANG = CDate(Me.dtpTLV.Value).Year.ToString
                    obj.SOTIEN = frm.TienTVL
                    obj.GHICHU = Me.txtGhiChu.Text
                    Me.b = New clsBChamLoDoanVien
                    Table = Me.b.LoadDS(obj)
                    If Table.Rows.Count > 0 Then
                        Me.b.UpdateInfo(obj)
                    Else
                        Me.b.InsertInfo(obj)
                    End If
                End If
                i = i + 1
            End While
            MessageBox.Show("Lưu Thành Công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            XoaDuLieu_TLV()
            LayDL()
            LoadGridView_TLV()
        End If
    End Sub

    Private Sub btnToanBo_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToanBo.Activate
        Me.dgrBC.UpdateData()
        Dim frm As New frmTienTLV
        frm.ShowDialog()
        If frm.flag = True Then
            Dim i As Integer = 0
            While i <= Me.dgrBC.Rows.Count - 1
                obj.CHONBANG = 3
                obj.MANV = Me.dgrBC.Rows(i).Cells("NV_Ma").Value.ToString
                obj.THANG = CDate(Me.dtpTLV.Value).Year.ToString
                obj.SOTIEN = frm.TienTVL
                obj.GHICHU = Me.txtGhiChu.Text
                Me.b = New clsBChamLoDoanVien
                Table = Me.b.LoadDS(obj)
                If Table.Rows.Count > 0 Then
                    Me.b.UpdateInfo(obj)
                Else
                    Me.b.InsertInfo(obj)
                End If
                i = i + 1
            End While
            MessageBox.Show("Lưu Thành Công", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            XoaDuLieu_TLV()
            LayDL()
            LoadGridView_TLV()
        End If
    End Sub

    Private Sub ToolBar1_ButtonClick(ByVal sender As System.Object, ByVal e As TD.SandBar.ToolBarItemEventArgs) Handles ToolBar1.ButtonClick

    End Sub


    Private Sub frmChamLoDoanVien_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        txtgc.Enabled = True

    End Sub

    Private Sub btxoa_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btxoa.Activate
        obj.MANV = txtMaNV_HC.Text.Trim
        Dim listpard As New ArrayList(1)
        listpard.Add(New SqlParameter("@MANV", obj.MANV))
        If (MessageBox.Show(("Bạn có muốn xoá dữ liệu của nhân viên có số thẻ " & obj.MANV & " trong năm " & CDate(Me.dtpTLV.Value).Year.ToString & " ?"), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.No) Then
            If Me.b.GoiThuTuc("SP_CD_HOANCACHDOANVIEN_D", listpard) Then
                MessageBox.Show("Thao tác xoá thành công !")
                listpard.Clear()
            End If
            LoadDSHoanCanh()
            LoadGridView_HC()
        End If
    End Sub
End Class