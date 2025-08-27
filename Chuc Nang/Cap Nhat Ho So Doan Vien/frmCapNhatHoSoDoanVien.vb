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
Public Class frmCapNhatHoSoDoanVien
    Friend WithEvents d As clsDCapNhatHoSoDoanVien  ' Nested Types
    Friend WithEvents b As clsBCapNhatHoSoDoanVien
    Public Delegate Sub _errorRaiseEventHandler(ByVal messege As String)
    Dim obj As New objCapNhatHoSoDoanVien
    Public check As Boolean

    Private Sub frmCapNhatHoSoDoanVien_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        methodLoad()
    End Sub

    Public Sub methodLoad()
        Me.dtpNgayVaoDang.Value = Nothing
        Me.dtpNgayBoNhiemCD.Value = Nothing
        Me.b = New clsBCapNhatHoSoDoanVien
        Me.dgrBC.DataSource = Me.b.getTableProcedure("SP_LOADDS_DOANVIEN")
        LoadGridView()

        Dim Table As DataTable
        obj.CHONBANG = 2
        Table = Me.b.LoadDS(obj)
        If Not Table Is Nothing Then
            If Table.Rows.Count > 0 Then
                Me.txtTongSo.Text = Me.dgrBC.Rows.Count
                Me.txtNam.Text = Table.Rows(0).Item("NAM").ToString
                Me.txtNu.Text = Table.Rows(0).Item("NU").ToString
            End If
        End If
        check = True
    End Sub

    Private Sub btnXem_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnXem.Activate
        If CDate(Me.dtpTuNgay.Value.ToString) > CDate(Me.dtpDenNgay.Value.ToString) Then
            MessageBox.Show("Ngày Bắt Đầu Phải Bé Hơn Ngày Kết Thúc!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        Else
            Dim TuNgay, DenNgay As String
            TuNgay = CDate(Me.dtpTuNgay.Value).Year.ToString + "-" + CDate(Me.dtpTuNgay.Value).Month.ToString + "-" + CDate(Me.dtpTuNgay.Value).Day.ToString
            DenNgay = CDate(Me.dtpDenNgay.Value).Year.ToString + "-" + CDate(Me.dtpDenNgay.Value).Month.ToString + "-" + CDate(Me.dtpDenNgay.Value).Day.ToString
            Dim SqlParam As SqlParameter() = {New SqlParameter("@TUNGAY", SqlDbType.Text), _
                                              New SqlParameter("@DENNGAY", SqlDbType.Text)}
            SqlParam(0).Value = TuNgay
            SqlParam(1).Value = DenNgay
            Me.b = New clsBCapNhatHoSoDoanVien
            Me.dgrBC.DataSource = Me.b.getTableProcedure_CoThamSo("SP_LOADDS_DOANVIEN_THEONGAY", SqlParam)
            If Me.dgrBC.Rows.Count = 0 Then
                MessageBox.Show("Ngày Hiện Tại Không Có Dữ Liệu!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                XoaDuLieu()
            Else
                Dim Table As DataTable
                obj.CHONBANG = 3
                obj.TUNGAY = TuNgay
                obj.DENNGAY = DenNgay
                Table = Me.b.LoadDS(obj)
                If Not Table Is Nothing Then
                    If Table.Rows.Count > 0 Then
                        Me.txtTongSo.Text = Me.dgrBC.Rows.Count
                        Me.txtNam.Text = Table.Rows(0).Item("NAM").ToString
                        Me.txtNu.Text = Table.Rows(0).Item("NU").ToString
                    End If
                End If
                LoadGridView()
            End If
        End If
        check = False
    End Sub

    Private Sub txtMaNV_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtMaNV.KeyUp
        If txtMaNV.TextLength > 6 Then
            MessageBox.Show("Vui Lòng Nhập Mã Nhân Viên Gồm 6 Ký Tự", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtMaNV.Text = ""
        End If
        If txtMaNV.TextLength = 6 Then
            obj.MANV = Me.txtMaNV.Text
            Me.b = New clsBCapNhatHoSoDoanVien
            Dim SqlParam As SqlParameter() = {New SqlParameter("@NV_MA", SqlDbType.Text)}
            SqlParam(0).Value = obj.MANV
            Me.dgrBC.DataSource = Me.b.getTableProcedure_CoThamSo("SP_LOAD_DOANVIEN_THEOMA", SqlParam)
            Dim dgrBC As Object = Me.dgrBC
            If Me.dgrBC.Rows.Count <= 0 Then
                MessageBox.Show("Không Tìm Thấy Số Thẻ", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            Else
                HienDuLieu()
                LoadGridView()
            End If
        End If
        If txtMaNV.TextLength = 0 Then
            methodLoad()
        End If
    End Sub

    Private Sub btnCapNhat_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCapNhat.Activate
        Dim Table As DataTable
        If Me.txtMaNV.Text = "" Then
            MessageBox.Show("Yêu Cầu Nhập Mã Nhân Viên!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            obj.MANV = Me.txtMaNV.Text
            obj.SOQD = Me.txtSoQD.Text
            If Me.dtpNgayBoNhiemCD.Text = Nothing Then
                obj.NGAYBONHIEM = "NULL"
            Else
                Dim ngaybonhiem As Date
                ngaybonhiem = Me.dtpNgayBoNhiemCD.Text
                obj.NGAYBONHIEM = ngaybonhiem.Year.ToString + "-" + ngaybonhiem.Month.ToString + "-" + ngaybonhiem.Day.ToString
            End If
            obj.CHINHTRI = Me.txtChinhTri.Text
            obj.CHUYENDEN = Me.txtChuyenDen.Text
            obj.CHUYENDI = Me.txtChuyenDi.Text
            obj.CHUCVUCD = Me.txtChucVuCD.Text
            obj.THEDOAN = Me.txtTheDoan.Text
            If Me.dtpNgayVaoCD.Text = Nothing Then
                obj.NGAYVAOCD = "NULL"
            Else
                Dim ngayvaocd As Date
                ngayvaocd = Me.dtpNgayVaoCD.Text
                obj.NGAYVAOCD = ngayvaocd.Year.ToString + "-" + ngayvaocd.Month.ToString + "-" + ngayvaocd.Day.ToString
            End If
            obj.NOIVAODOAN = Me.txtNoiVaoDoan.Text
            obj.CHUCVUDANG = Me.txtChucVuDang.Text
            obj.THEDANG = Me.txtTheDang.Text
            If Me.dtpNgayVaoDang.Text = Nothing Then
                obj.NGAYVAODANG = "NULL"
            Else
                Dim ngayvaodang As Date
                ngayvaodang = Me.dtpNgayVaoDang.Text
                obj.NGAYVAODANG = ngayvaodang.Year.ToString + "-" + ngayvaodang.Month.ToString + "-" + ngayvaodang.Day.ToString
            End If
            obj.NOIVAODANG = Me.txtNoiVaoDang.Text
            obj.GHICHU = Me.txtGhiChu.Text
            obj.CHONBANG = 1
            Table = Me.b.LoadDS(obj)
            If Table.Rows.Count = 0 Then
                MessageBox.Show("Không Tìm Thấy Thông Tin Đoàn Viên", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            Else
                Me.b.UpdateInfo(obj)
                methodLoad()
                MessageBox.Show("Cập Nhật Thành Công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If      
    End Sub

    Private Sub dgrBC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dgrBC.Click
        HienDuLieu()
        Dim pic As Bitmap
        On Error GoTo Loi
        If Me.chkXemHinh.Checked = True Then
            'Me.picHinhNV.Image = pic.FromFile("\\" & clsTools.Decrypt1(ConfigurationSettings.AppSettings.Item("Server")) & "\HinhNV\" & Trim(Me.txtMaNV.Text) + ".JPG")
            Me.picHinhNV.Image = pic.FromFile("\\" & "192.168.40.246" & "\HinhNV\" & Trim(Me.txtMaNV.Text) + ".JPG")
        Else
            Me.picHinhNV.Image = Nothing
        End If
        Exit Sub
Loi:
        Me.picHinhNV.Image = Nothing
        'LoadGridView()
    End Sub

    Private Sub dgrBC_FilterCellValueChanged(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.FilterCellValueChangedEventArgs) Handles dgrBC.FilterCellValueChanged
        If Me.dgrBC.DisplayLayout.Bands.Item(0).ColumnFilters("NV_THOIVIEC").FilterConditions.Count > 0 Then
            'MessageBox.Show(e.FilterCell.Value.ToString)
            Dim tb As DataTable
            If check = True Then
                Try
                    obj.FLAG = e.FilterCell.Value.ToString
                    obj.CHONBANG = 4
                    tb = Me.b.LoadDS(obj)
                    Me.txtTongSo.Text = tb.Rows(0).Item("TONGSO").ToString
                    Me.txtNam.Text = tb.Rows(0).Item("NAM").ToString
                    Me.txtNu.Text = tb.Rows(0).Item("NU").ToString
                    tb.Clear()
                Catch ex As Exception
                    obj.CHONBANG = 2
                    tb = Me.b.LoadDS(obj)
                    Me.txtTongSo.Text = Me.dgrBC.Rows.Count
                    Me.txtNam.Text = tb.Rows(0).Item("NAM").ToString
                    Me.txtNu.Text = tb.Rows(0).Item("NU").ToString
                    tb.Clear()
                End Try
            End If
            If check = False Then
                Try
                    obj.FLAG = e.FilterCell.Value.ToString
                    obj.CHONBANG = 5
                    tb = Me.b.LoadDS(obj)
                    Me.txtTongSo.Text = tb.Rows(0).Item("TONGSO").ToString
                    Me.txtNam.Text = tb.Rows(0).Item("NAM").ToString
                    Me.txtNu.Text = tb.Rows(0).Item("NU").ToString
                    tb.Clear()
                Catch ex As Exception
                    obj.CHONBANG = 3
                    tb = Me.b.LoadDS(obj)
                    Me.txtTongSo.Text = Me.dgrBC.Rows.Count
                    Me.txtNam.Text = tb.Rows(0).Item("NAM").ToString
                    Me.txtNu.Text = tb.Rows(0).Item("NU").ToString
                    tb.Clear()
                End Try
            End If
        End If
    End Sub

    Private Sub dgrBC_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dgrBC.DoubleClick
        XoaDuLieu()
        methodLoad()
    End Sub

    Private Sub btnExcel_Activate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExcel.Activate
        If Me.dgrBC.Rows.Count = 0 Then
            MessageBox.Show("Chưa có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            Me.SaveFileDialog1.Filter() = "Excell Files(*.xls)|*.xls|All Files(*.*)|*.*"
            If Me.SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
                Me.UltraGridExcelExporter1.Export(Me.dgrBC, Me.SaveFileDialog1.FileName)
                'Process.Start(Me.SaveFileDialog1.FileName)
                MessageBox.Show("Đã xuất excel xong.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
    End Sub

    Public Sub XoaDuLieu()
        Me.txtMaNV.Text = ""
        Me.txtTenNV.Text = ""
        Me.txtDV.Text = ""
        Me.dtpNgayKyHD.Text = ""
        Me.dtpNgayVaoCD.Text = ""
        Me.txtNoiVaoDoan.Text = ""
        Me.txtTheDoan.Text = ""
        Me.txtChucVuCD.Text = ""
        Me.dtpNgayBoNhiemCD.Text = ""
        Me.dtpNgayVaoDang.Text = ""
        Me.txtNoiVaoDang.Text = ""
        Me.txtChucVuDang.Text = ""
        Me.txtTheDang.Text = ""
        Me.txtGhiChu.Text = ""
        Me.txtSoQD.Text = ""
        Me.txtChinhTri.Text = ""
        Me.txtChuyenDen.Text = ""
        Me.txtChuyenDi.Text = ""
        Me.txtTongSo.Text = ""
        Me.txtNam.Text = ""
        Me.txtNu.Text = ""
        Me.txtMaNV.Enabled = True
        Me.txtMaNV.Focus()
    End Sub

    Public Sub HienDuLieu()
        Dim activeRow As UltraGridRow = Me.dgrBC.ActiveRow
        If ((Not activeRow Is Nothing) AndAlso (activeRow.Index <> -1)) Then
            Me.txtMaNV.Text = activeRow.Cells.Item("NV_Ma").Value.ToString
            Me.txtTenNV.Text = activeRow.Cells.Item("NV_Ten").Value.ToString
            Me.txtDV.Text = activeRow.Cells.Item("DV_MA").Value.ToString
            Me.dtpNgayKyHD.Text = activeRow.Cells.Item("NV_NGAYKHD").Value.ToString
            Me.dtpNgayVaoCD.Text = activeRow.Cells.Item("CD_NGAYVAODOAN").Value.ToString
            Me.txtNoiVaoDoan.Text = activeRow.Cells.Item("CD_NOIVAODOAN").Value.ToString
            Me.txtTheDoan.Text = activeRow.Cells.Item("CD_THEDOAN").Value.ToString
            Me.txtChucVuCD.Text = activeRow.Cells.Item("CD_CHUCVUDOAN").Value.ToString
            Me.dtpNgayBoNhiemCD.Text = activeRow.Cells.Item("CD_NGAYBONHIEM").Value.ToString
            Me.dtpNgayVaoDang.Text = activeRow.Cells.Item("CD_NGAYVAODANG").Value.ToString
            Me.txtNoiVaoDang.Text = activeRow.Cells.Item("CD_NOIVAODANG").Value.ToString
            Me.txtChucVuDang.Text = activeRow.Cells.Item("CD_CHUCVUDANG").Value.ToString
            Me.txtTheDang.Text = activeRow.Cells.Item("CD_THEDANG").Value.ToString
            Me.txtGhiChu.Text = activeRow.Cells.Item("CD_GHICHU").Value.ToString
            Me.txtSoQD.Text = activeRow.Cells.Item("CD_SOQD").Value.ToString
            Me.txtChinhTri.Text = activeRow.Cells.Item("CD_CHINHTRI").Value.ToString
            Me.txtChuyenDen.Text = activeRow.Cells.Item("CD_CHUYENDEN").Value.ToString
            Me.txtChuyenDi.Text = activeRow.Cells.Item("CD_CHUYENDI").Value.ToString
            Me.txtMaNV.Enabled = False
            Me.dtpNgayVaoCD.Enabled = True


        End If
    End Sub

    Private Sub LoadGridView()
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
        Me.dgrBC.DisplayLayout.Bands(0).Columns("STT").Width = 50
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
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_DiaChi").Header.Caption = "府上" & ChrW(10) & "Địa Chỉ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_CMND").Header.Caption = "户照号" & ChrW(10) & "CMND"
        'Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_CCCD").Header.Caption = "户照号" & ChrW(10) & "CCCD"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("SOTAIKHOAN").Header.Caption = "賬戶号" & ChrW(10) & "Số tài khoản"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_DTDiDong").Header.Caption = "电话号" & ChrW(10) & "Số điện thoại"
        'Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_CHUCVUDANG").Header.Caption = "党员" & ChrW(10) & "Đảng"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CVU_Ten").Header.Caption = "公司职务" & ChrW(10) & "Chức vụ Cty"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_CHUCVUDOAN").Header.Caption = "工团职务" & ChrW(10) & "Chức vụ CĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_NGAYBONHIEM").Header.Caption = "工團任用日" & ChrW(10) & "Ngày bổ nhiệm CĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("HV_MA").Header.Caption = "学问" & ChrW(10) & "Học vấn"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CM_Ten").Header.Caption = "专门" & ChrW(10) & "Chuyên môn"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_CHINHTRI").Header.Caption = "政治" & ChrW(10) & "Chính trị"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_Ngayvao").Header.Caption = "进厂日" & ChrW(10) & "Ngày vào Cty"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_NGAYKHD").Header.Caption = "签合同日" & ChrW(10) & "Ngày ký HĐLĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("L_Ma").Header.Caption = "签合同类" & ChrW(10) & "Loại HĐLĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_NGAYVAODOAN").Header.Caption = "加入團員日" & ChrW(10) & "Ngày vào CĐ"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_CHUYENDEN").Header.Caption = "团员转来" & ChrW(10) & "Chuyển đến"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_CHUYENDI").Header.Caption = "团员专去" & ChrW(10) & "Chuyển đi"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_THOIVIEC").Header.Caption = "已离职" & ChrW(10) & "Đã nghỉ việc"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_NgayTV").Header.Caption = "离职日" & ChrW(10) & "Ngày nghỉ việc"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("NV_LYDOTV").Header.Caption = "离职原因" & ChrW(10) & "Lý do NV"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_THEDOAN").Header.Caption = "团票" & ChrW(10) & "Thẻ đoàn"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_THEDANG").Header.Caption = "党票" & ChrW(10) & "Thẻ đảng"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_NGAYVAODANG").Header.Caption = "加入党员日" & ChrW(10) & "Ngày vào đảng"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_GHICHU").Header.Caption = "备注" & ChrW(10) & "Ghi chú"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_NOIVAODOAN").Header.Caption = "Nơi vào đoàn"
        Me.dgrBC.DisplayLayout.Bands(0).Columns("CD_NOIVAODANG").Header.Caption = "Nơi vào đảng"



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

        Dim columnToSummarize As UltraGridColumn = band.Layout.Bands(0).Columns(1)
        band.Layout.Bands(0).Summaries.Clear()
        Dim summary As SummarySettings = band.Layout.Bands(0).Summaries.Add("Count", SummaryType.Count, columnToSummarize)
        summary.Appearance.TextHAlign = HAlign.Right
        band.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        band.SummaryFooterCaption = "Tổng số: "
        band = Nothing
    End Sub

End Class